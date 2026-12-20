using SameApi.Db.DbContexts;
using SameApi.Db.Repository;

namespace SameApi.Db.UnitOfWork
{
    public class SameApiUnitOfWork : IApiSameUnitOfWork
    {
        public IApiSameDbContext Context  { get; }
        public IUserRepository UserRepository { get; }

        public IPostRepository PostRepository { get; }

        public ICommentRepository CommentRepository { get; }
        public ICommunityRepository CommunityRepository { get; }

        public ILikeRepository LikeRepository { get; }

        public SameApiUnitOfWork(
            IApiSameDbContext context,
            IUserRepository userRepository,
            IPostRepository postRepository,
            ICommentRepository commentRepository,
            ICommunityRepository communityRepository,
            ILikeRepository likeRepository)
        {
            Context = context;
            UserRepository = userRepository;
            PostRepository = postRepository;
            CommentRepository = commentRepository;
            CommunityRepository = communityRepository;
            LikeRepository = likeRepository;
        }
    }
}