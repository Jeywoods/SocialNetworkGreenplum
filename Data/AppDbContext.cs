using Microsoft.EntityFrameworkCore;
using GreenswampSite.Models;

namespace GreenswampSite.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<PostTag> PostTags { get; set; }
        public DbSet<Interaction> Interactions { get; set; }
        public DbSet<Event> Events { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Игнорируем Auth (Identity) в основном контексте
            modelBuilder.Ignore<Auth>();

            // Связь User -> Posts (один-ко-многим)
            modelBuilder.Entity<User>()
                .HasMany(u => u.Posts)
                .WithOne(p => p.User)
                .HasForeignKey(p => p.user_id)
                .OnDelete(DeleteBehavior.Cascade);

            // Связь Post -> Event (один-к-одному)
            modelBuilder.Entity<Event>()
                .HasOne(e => e.Post)
                .WithOne(p => p.Event)
                .HasForeignKey<Event>(e => e.post_id)
                .OnDelete(DeleteBehavior.Cascade);

            // Связь Post -> Interactions (один-ко-многим)
            modelBuilder.Entity<Post>()
                .HasMany(p => p.Interactions)
                .WithOne(i => i.Post)
                .HasForeignKey(i => i.post_id)
                .OnDelete(DeleteBehavior.Cascade);

            // Связь User -> Interactions (один-ко-многим)
            modelBuilder.Entity<User>()
                .HasMany(u => u.Interactions)
                .WithOne(i => i.User)
                .HasForeignKey(i => i.user_id)
                .OnDelete(DeleteBehavior.Cascade);

            // Связь Post -> Post (самореференция для комментариев)
            modelBuilder.Entity<Post>()
                .HasOne(p => p.ParentPost)
                .WithMany(p => p.Replies)
                .HasForeignKey(p => p.parent_post_id)
                .OnDelete(DeleteBehavior.Restrict);

            // PostTag (составной ключ)
            modelBuilder.Entity<PostTag>()
                .HasKey(pt => new { pt.post_id, pt.tag_id });

            modelBuilder.Entity<PostTag>()
                .HasOne(pt => pt.Post)
                .WithMany(p => p.PostTags)
                .HasForeignKey(pt => pt.post_id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PostTag>()
                .HasOne(pt => pt.Tag)
                .WithMany(t => t.PostTags)
                .HasForeignKey(pt => pt.tag_id)
                .OnDelete(DeleteBehavior.Cascade);

            // Индексы для оптимизации
            modelBuilder.Entity<Post>().HasIndex(p => p.created_at);
            modelBuilder.Entity<Post>().HasIndex(p => p.post_type);
            modelBuilder.Entity<Interaction>().HasIndex(i => i.interaction_type);
            modelBuilder.Entity<Tag>().HasIndex(t => t.tag_name);
            modelBuilder.Entity<Event>().HasIndex(e => e.event_time);

            // Уникальное ограничение: один пользователь может поставить только один лайк/рерибб на пост
            modelBuilder.Entity<Interaction>()
                .HasIndex(i => new { i.user_id, i.post_id, i.interaction_type })
                .IsUnique();
        }
    }
}