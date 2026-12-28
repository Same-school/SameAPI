namespace SameApi.Dto.Feed
{
    public record FeedPageDto(List<FeedPostDto> Items, string? NextCursor);
}