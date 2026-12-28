using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SameApi.Business.Comment.Command;
using SameApi.Business.Post.Command;
using SameApi.Business.Post.Query;

namespace SameApi.App.Controllers
{
    [ApiController]
    [Route("api/post")]
    [Authorize]
    public class PostController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PostController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreatePostAsync([FromBody] CreatePostCommand command, CancellationToken ct)
        {
            var uid = User.FindFirst("user_id")?.Value;
            if (uid is null) return Unauthorized();

            command.Uid = uid;
            await _mediator.Send(command, ct);
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetFeed(string? cursor, int size = 20)
        {
            var uid = User.FindFirst("user_id")?.Value;
            if (uid is null)
                return Unauthorized();

            var post = await _mediator.Send(new GetForYouFeedQuery { UserId = uid, Cursor = cursor, Size = size});
            return post is null ? NotFound() : Ok(post);
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id, CancellationToken ct)
        {
            var post = await _mediator.Send(new GetPostByIdQuery { Id = id }, ct);
            return post is null ? NotFound() : Ok(post);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(string userId, CancellationToken ct)
        {
            var post = await _mediator.Send(new GetPostByUserIdQuery { UserId = userId }, ct);
            return post is null ? NotFound() : Ok(post);
        }

        [HttpPatch("{postId}/delete")]
        public async Task<IActionResult> DeletePost(string postId, CancellationToken ct)
        {
            var uid = User.FindFirst("user_id")?.Value;
            if (uid is null)
                return Unauthorized();

            await _mediator.Send(new DeletePostCommand { PostId = postId}, ct);
            return Ok();
        }

        [HttpPatch("{postId}/like")]
        public async Task<IActionResult> LikePost(string postId, CancellationToken ct)
        {
            var uid = User.FindFirst("user_id")?.Value;
            if (uid is null)
                return Unauthorized();

            await _mediator.Send(new LikePostCommand { PostId = postId, Uid = uid }, ct);
            return Ok();
        }

        [HttpPatch("{postId}/unlike")]
        public async Task<IActionResult> UnlikePost(string postId, CancellationToken ct)
        {
            var uid = User.FindFirst("user_id")?.Value;
            if (uid is null)
                return Unauthorized();

            await _mediator.Send(new UnlikePostCommand { PostId = postId, Uid = uid }, ct);
            return Ok();
        }
    }
}