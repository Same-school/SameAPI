using Google.Cloud.Firestore;
using SameApi.Data.Repository;
using SameApi.Db.DbContexts;
using SameApi.Model;

namespace SameApi.Db.Repository.Implementation
{
    public class LikeRepository(IApiSameDbContext context) : BaseRepository<IApiSameDbContext, LikeDao>(context), ILikeRepository
    {
        protected override string CollectionName => "likes";

        public async Task LikeAsync(string userId, string postId)
        {
            var db = Collection.Database;
            var likeRef = Collection.Document($"{userId}_{postId}");
            var postRef = db.Collection("posts").Document(postId);

            await db.RunTransactionAsync(async tx =>
            {
                var likeSnap = await tx.GetSnapshotAsync(likeRef);
                var postSnap = await tx.GetSnapshotAsync(postRef);

                if (likeSnap.Exists) 
                    return;

                if (!postSnap.Exists || postSnap.GetValue<bool>("isDeleted"))
                    throw new Exception("Post not found"); 

                tx.Create(likeRef, new Dictionary<string, object>
                {
                    ["userId"] = userId,
                    ["postId"] = postId,
                    ["createdAt"] = Timestamp.GetCurrentTimestamp()
                });
                tx.Update(postRef, new Dictionary<string, object>
                {
                    ["likeCount"] = FieldValue.Increment(1)
                });
            });
        }

        public async Task UnlikeAsync(string userId, string postId)
        {
            var db = Collection.Database;
            var likeRef = Collection.Document($"{userId}_{postId}");
            var postRef = db.Collection("posts").Document(postId);

            await db.RunTransactionAsync(async tx =>
            {
                var likeSnap = await tx.GetSnapshotAsync(likeRef);

                if (!likeSnap.Exists) 
                    return;

                tx.Delete(likeRef);
                tx.Update(postRef, new Dictionary<string, object>
                {
                    ["likeCount"] = FieldValue.Increment(-1)
                });
            });
        }

        public async Task<HashSet<string>> GetLikedAsync(string userId, IEnumerable<string> postIds, CancellationToken ct)
        {
            var db = Collection.Database;
            var refs = postIds.Select(id => db.Collection("likes").Document($"{userId}_{id}")).ToList();
            if (refs.Count == 0) return [];

            var snaps = await db.GetAllSnapshotsAsync(refs, ct);
            return snaps.Where(s => s.Exists).Select(s => s.GetValue<string>("postId")).ToHashSet();
        }
    }
}