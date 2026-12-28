using Google.Cloud.Firestore;
using MediatR;
using SameApi.Db.UnitOfWork;
using SameApi.Dto.Feed;
using SameApi.Model;
using System.Text;

namespace SameApi.Business.Post.Query
{
    public class GetForYouFeedQuery : IRequest<FeedPageDto>
    {
        public string? Cursor;
        public string UserId;
        public int Size = 20;
    }
    public class GetForYouFeedHandler : IRequestHandler<GetForYouFeedQuery, FeedPageDto>
    {
        IApiSameUnitOfWork _apiSameUnitOfWork;

        public GetForYouFeedHandler(IApiSameUnitOfWork apiSameUnitOfWork)
        {
            _apiSameUnitOfWork = apiSameUnitOfWork;
        }

        public async Task<FeedPageDto> Handle(GetForYouFeedQuery request, CancellationToken ct)
        {
            var (asOf, offset) = Decode(request.Cursor);
            var size = Math.Clamp(request.Size, 1, 50);
            var since = Timestamp.FromDateTime(asOf.AddDays(-7));

            var posts = await _apiSameUnitOfWork.PostRepository.GetRecentPostsAsync(since, 500);

            var communities = await _apiSameUnitOfWork.CommunityRepository.GetJoinedByUserAsync(request.UserId);
            
            var joined = communities.Select(c => c.Id).ToHashSet();

            var followed = await _apiSameUnitOfWork.UserRepository.LoadFollowedIdsAsync(request.UserId);

            bool IsJoined(PostDao p) => p.CommunityId != null && joined.Contains(p.CommunityId);

            var ranked = Diversify(posts
                .OrderByDescending(p => Scoring.FeedScore(p.LikesCount, p.CreatedAt.ToDateTime(), asOf, followed.Contains(p.AuthorId), IsJoined(p)))
                .ThenBy(p => p.Id, StringComparer.Ordinal).ToList());

            var page = ranked.Skip(offset).Take(size).ToList();

            var liked = await _apiSameUnitOfWork.LikeRepository.GetLikedAsync(request.UserId, page.Select(p => p.Id), ct);

            var items = page.Select(p => new FeedPostDto(
                p.Id,
                p.AuthorId,
                p.CommunityId,
                p.Title,
                p.Text,
                p.ImageUrl,
                p.LikesCount,
                p.CreatedAt.ToDateTime(),
                liked.Contains(p.Id), IsJoined(p))).ToList();

            var next = offset + page.Count;
            return new FeedPageDto(items, next < ranked.Count ? Encode(asOf, next) : null);
        }

        private static List<PostDao> Diversify(List<PostDao> source)
        {
            var rest = new List<PostDao>(source);
            var result = new List<PostDao>();

            while (rest.Count > 0)
            {
                var i = rest.FindIndex(p => !Repeats(result, p));

                if (i < 0)
                    i = 0;

                result.Add(rest[i]);
                rest.RemoveAt(i);
            }
            return result;
        }

        private static bool Repeats(List<PostDao> r, PostDao p)
        {
            if (r.Count < 2)
                return false;

            var last = r.TakeLast(2).ToList();
            return last.All(x => x.AuthorId == p.AuthorId) || (p.CommunityId != null && last.All(x => x.CommunityId == p.CommunityId));
        }

        private static string Encode(DateTime asOf, int offset) => Convert.ToBase64String(Encoding.UTF8.GetBytes($"{asOf.Ticks}:{offset}"));

        private static (DateTime, int) Decode(string? cursor)
        {
            if (string.IsNullOrEmpty(cursor))
                return (DateTime.UtcNow, 0);

            var parts = Encoding.UTF8.GetString(Convert.FromBase64String(cursor)).Split(':');

            return (new DateTime(long.Parse(parts[0]), DateTimeKind.Utc), int.Parse(parts[1]));
        }
    }
}