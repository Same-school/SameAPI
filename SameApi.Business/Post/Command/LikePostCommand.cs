using MediatR;
using SameApi.Db.UnitOfWork;
using System.Net.WebSockets;
using System.Text.Json.Serialization;

namespace SameApi.Business.Post.Command
{
    public class LikePostCommand : IRequest
    {
        [JsonIgnore]
        public string? Uid { get; set; }

        public string PostId { get; set; }
    }
    public class LikePostCommandHandler : IRequestHandler<LikePostCommand>
    {
        private readonly IApiSameUnitOfWork _uow;

        public LikePostCommandHandler(IApiSameUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task Handle(LikePostCommand request, CancellationToken cancellationToken)
        {
             await _uow.LikeRepository.LikeAsync(request.Uid, request.PostId);
        }
    }
}
