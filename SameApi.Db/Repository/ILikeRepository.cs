using SameApi.Data.Repository;
using SameApi.Db.DbContexts;
using SameApi.Model;

namespace SameApi.Db.Repository
{
    public interface ILikeRepository : IBaseRepository<IApiSameDbContext, LikeDao>
    {
        Task LikeAsync(string userId, string postId);
        Task UnlikeAsync(string userId, string postId);
        Task<HashSet<string>> GetLikedAsync(string userId, IEnumerable<string> postIds, CancellationToken ct);
    }
}