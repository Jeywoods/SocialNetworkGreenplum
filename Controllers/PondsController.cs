using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenswampSite.Data;
using GreenswampSite.Services;

namespace GreenswampSite.Controllers;

public class PondsController : Controller
{
    private readonly AppDbContext _context;
    private readonly IHashtagService _hashtagService;

    public PondsController(AppDbContext context, IHashtagService hashtagService)
    {
        _context = context;
        _hashtagService = hashtagService;
    }

    public async Task<IActionResult> Index(string tag)
    {
        if (string.IsNullOrEmpty(tag))
            return NotFound();

        // Прямой SQL запрос через LINQ (исправленный)
        var postIds = await _context.PostTags
            .Include(pt => pt.Tag)  // Важно! Загружаем Tag
            .Where(pt => pt.Tag != null && pt.Tag.tag_name == "#" + tag)
            .Select(pt => pt.post_id)
            .ToListAsync();

        var posts = await _context.Posts
        .FromSqlRaw(@"
            SELECT p.* 
            FROM posts p
            JOIN post_tags pt ON p.post_id = pt.post_id
            JOIN tags t ON pt.tag_id = t.tag_id
            WHERE t.tag_name = '#" + tag + @"'
            ORDER BY p.created_at DESC")
        .Include(p => p.User)
        .Include(p => p.Interactions)
        .ToListAsync();

        var viewModels = posts.Select(p => new PostWithInfo
        {
            PostId = p.post_id,
            Content = p.content,
            ContentWithLinks = _hashtagService.ContentWithHashtagLinks(p.content),
            CreatedAt = p.created_at,
            UserName = p.User?.display_name ?? "Unknown",
            Username = p.User?.username ?? "unknown",
            AvatarUrl = p.User?.avatar_url ?? "https://i.pravatar.cc/100",
            CommentsCount = p.Interactions?.Count(i => i.interaction_type == "comment") ?? 0,
            LikesCount = p.Interactions?.Count(i => i.interaction_type == "like") ?? 0,
            ReribbsCount = p.Interactions?.Count(i => i.interaction_type == "reribb") ?? 0
        }).ToList();

        var trending = await _context.Tags
            .OrderByDescending(t => t.usage_count)
            .Take(5)
            .ToListAsync();

        ViewBag.TrendingTags = trending.Select(t => new TrendingTag
        {
            Name = t.tag_name.TrimStart('#'),
            Count = t.usage_count
        }).ToList();
        ViewBag.TagName = tag;

        return View(viewModels);
    }
}

public class PostWithInfo
{
    public int PostId { get; set; }
    public string Content { get; set; } = string.Empty;
    public string ContentWithLinks { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public int CommentsCount { get; set; }
    public int LikesCount { get; set; }
    public int ReribbsCount { get; set; }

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

public class TrendingTag
{
    public string Name { get; set; } = string.Empty;
    public int Count { get; set; }
}