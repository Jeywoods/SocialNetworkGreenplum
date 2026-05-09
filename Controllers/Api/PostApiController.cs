using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenswampSite.Data;
using GreenswampSite.Models;
using GreenswampSite.Services;

namespace GreenswampSite.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PostApiController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly UserManager<Auth> _userManager;
    private readonly IHashtagService _hashtagService;

    public PostApiController(AppDbContext context, UserManager<Auth> userManager, IHashtagService hashtagService)
    {
        _context = context;
        _userManager = userManager;
        _hashtagService = hashtagService;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreatePost([FromBody] CreatePostRequest request)
    {
        if (string.IsNullOrEmpty(request.Content) && string.IsNullOrEmpty(request.ImageUrl) && string.IsNullOrEmpty(request.VideoUrl))
        {
            return BadRequest(new { error = "Content, image or video is required" });
        }

        var auth = await _userManager.GetUserAsync(User);
        if (auth == null)
        {
            return Unauthorized(new { error = "User not found" });
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.AuthId == auth.Id);
        if (user == null)
        {
            return Unauthorized(new { error = "User profile not found" });
        }

        // Определяем тип поста (приоритет: если есть видео, то тип video, иначе если есть картинка, то image)
        string postType = "text";
        string? mediaUrl = null;
        string? mediaType = null;

        if (!string.IsNullOrEmpty(request.VideoUrl))
        {
            postType = "video";
            mediaUrl = request.VideoUrl;
            mediaType = "video";
        }
        else if (!string.IsNullOrEmpty(request.ImageUrl))
        {
            postType = "image";
            mediaUrl = request.ImageUrl;
            mediaType = "image";
        }

        var post = new Post
        {
            user_id = user.user_id,
            content = request.Content ?? string.Empty,
            post_type = postType,
            media_url = mediaUrl,
            media_type = mediaType,
            created_at = DateTime.Now
        };

        _context.Posts.Add(post);
        await _context.SaveChangesAsync();

        // Если это Event - создаём событие
        if (request.IsEvent && request.EventData != null)
        {
            var eventItem = new Event
            {
                post_id = post.post_id,
                event_time = request.EventData.EventTime,
                location = request.EventData.Location,
                host_org = request.EventData.HostOrg,
                rsvp_count = 0,
                max_capacity = request.EventData.MaxCapacity
            };
            _context.Events.Add(eventItem);
            await _context.SaveChangesAsync();
        }

        // Обработка хэштегов
        if (!string.IsNullOrEmpty(request.Content))
        {
            var hashtags = _hashtagService.ExtractHashtags(request.Content);
            foreach (var tagName in hashtags)
            {
                var tag = await _context.Tags.FirstOrDefaultAsync(t => t.tag_name == "#" + tagName);
                if (tag == null)
                {
                    tag = new Tag
                    {
                        tag_name = "#" + tagName,
                        created_at = DateTime.Now,
                        usage_count = 0
                    };
                    _context.Tags.Add(tag);
                    await _context.SaveChangesAsync();
                }

                var postTag = new PostTag
                {
                    post_id = post.post_id,
                    tag_id = tag.tag_id
                };
                _context.PostTags.Add(postTag);
                tag.usage_count++;
            }
            await _context.SaveChangesAsync();
        }

        return Ok(new { success = true, postId = post.post_id });
    }
}

public class CreatePostRequest
{
    public string Content { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string? VideoUrl { get; set; }
    public bool IsEvent { get; set; }
    public EventData? EventData { get; set; }
}

public class EventData
{
    public DateTime EventTime { get; set; }
    public string Location { get; set; } = string.Empty;
    public string? HostOrg { get; set; }
    public int? MaxCapacity { get; set; }
}