using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GreenswampSite.Data;
using GreenswampSite.Models;
using GreenswampSite.Services;

namespace GreenswampSite.Pages
{
    public class FeedModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly IHashtagService _hashtagService;

        public FeedModel(AppDbContext context, IHashtagService hashtagService)
        {
            _context = context;
            _hashtagService = hashtagService;
        }

        public List<PostViewModel> Posts { get; set; } = new();

        public async Task OnGetAsync()
        {
            var posts = await _context.Posts
                .Include(p => p.User)
                .Include(p => p.Event)
                .Include(p => p.Interactions)
                .OrderByDescending(p => p.created_at) //сортируем по дате
                .ToListAsync();

            Posts = posts.Select(p => new PostViewModel
            {
                PostId = p.post_id,
                Content = p.content ?? string.Empty,
                ContentWithLinks = _hashtagService.ContentWithHashtagLinks(p.content ?? string.Empty),
                CreatedAt = p.created_at,
                UserName = p.User?.display_name ?? "Unknown",
                Username = p.User?.username ?? "unknown",
                AvatarUrl = p.User?.avatar_url ?? "https://i.pravatar.cc/100",
                MediaUrl = p.media_url,
                MediaType = p.media_type,
                PostType = p.post_type ?? "text",
                CommentsCount = p.Interactions?.Count(i => i.interaction_type == "comment") ?? 0,
                LikesCount = p.Interactions?.Count(i => i.interaction_type == "like") ?? 0,
                ReribbsCount = p.Interactions?.Count(i => i.interaction_type == "reribb") ?? 0,
                IsEvent = p.Event != null,
                EventTime = p.Event?.event_time,
                EventLocation = p.Event?.location
            }).ToList();
        }
    }

    public class PostViewModel
    {
        public int PostId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string ContentWithLinks { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;
        public string? MediaUrl { get; set; }
        public string? MediaType { get; set; }
        public string PostType { get; set; } = string.Empty;
        public int CommentsCount { get; set; }
        public int LikesCount { get; set; }
        public int ReribbsCount { get; set; }
        public bool IsEvent { get; set; }
        public DateTime? EventTime { get; set; }
        public string? EventLocation { get; set; }

        public string TimeAgo
        {
            get
            {
                var diff = DateTime.Now - CreatedAt;
                if (diff.TotalMinutes < 1) return "just now";
                if (diff.TotalMinutes < 60) return $"{(int)diff.TotalMinutes}min";
                if (diff.TotalHours < 24) return $"{(int)diff.TotalHours}h";
                return $"{diff.Days}d";
            }
        }
    }
}