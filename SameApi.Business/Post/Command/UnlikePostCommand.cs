using MediatR;
using SameApi.Db.UnitOfWork;
using System.Text.Json.Serialization;

namespace SameApi.Business.Post.Command
{
    public class UnlikePostCommand : IRequest
    {
        [JsonIgnore]
        public string? Uid { get; set; }

        public string PostId { get; set; }
    }
    public class UnlikePostCommandHandler : IRequestHandler<UnlikePostCommand>
    {
        private readonly IApiSameUnitOfWork _uow;

        public UnlikePostCommandHandler(IApiSameUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task Handle(UnlikePostCommand request, CancellationToken cancellationToken)
        {
            await _uow.LikeRepository.UnlikeAsync(request.Uid, request.PostId);
        }
    }
}