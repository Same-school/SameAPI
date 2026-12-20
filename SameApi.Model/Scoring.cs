namespace SameApi.Model
{
    public static class Scoring
    {
        public const double BaseScore = 1;
        private const double Gravity = 1.5;
        private const double FollowedAuthorBoost = 1.5;
        private const double JoinedCommunityBoost = 1.2;

        public static double Popularity(long likes) => BaseScore + Math.Max(0, likes);

        public static double Decay(DateTime createdAtUtc, DateTime nowUtc)
        {
            double ageHours = Math.Max(0, (nowUtc - createdAtUtc).TotalHours);

            return 1 / Math.Pow(ageHours + 2, Gravity);
        }

        public static double Boost(bool isAuthorFollowed, bool isCommunityJoined)
        {
            double boost = 1;

            if (isAuthorFollowed) boost *= FollowedAuthorBoost;
            if (isCommunityJoined) boost *= JoinedCommunityBoost;

            return boost;
        }

        public static double FeedScore(long likes, DateTime createdAtUtc, DateTime nowUtc, bool isAuthorFollowed, bool isCommunityJoined) 
            => Popularity(likes) * Decay(createdAtUtc, nowUtc) * Boost(isAuthorFollowed, isCommunityJoined);
    }
}