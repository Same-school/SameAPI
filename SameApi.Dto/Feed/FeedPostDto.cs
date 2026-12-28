namespace SameApi.Dto.Feed
{
    public record FeedPostDto(
        string Id, 
        string AuthorId, 
        string? CommunityId, 
        string Title,
        string? Text, 
        string? ImageUrl, 
        int LikesCount, 
        DateTime CreatedAt,
        bool IsLikedByMe, 
        bool IsCommunityJoined);
}