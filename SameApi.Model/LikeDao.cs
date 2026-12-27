using Google.Cloud.Firestore;
using SameApi.Data.Model;

namespace SameApi.Model
{
    [FirestoreData]
    public class LikeDao : IModelDao
    {
        [FirestoreDocumentId]
        public string Id { get; set; } = default!;

        [FirestoreProperty]
        public string UserId { get; set; } = string.Empty;

        [FirestoreProperty]
        public string PostId { get; set; } = string.Empty;

        [FirestoreProperty]
        public Timestamp CreatedAt { get; set; }

        public static string BuildId(string userId, string postId) => $"{userId}_{postId}";
    }
}