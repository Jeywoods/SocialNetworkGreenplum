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
        public DbSet<Auth> Auths { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. User -> Auth (один-к-одному)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Auth)
                .WithOne(a => a.User)
                .HasForeignKey<Auth>(a => a.user_id);

            // 2. User -> Posts (один-ко-многим)
            modelBuilder.Entity<User>()
                .HasMany(u => u.Posts)
                .WithOne(p => p.User)
                .HasForeignKey(p => p.user_id);

            // 3. Post -> Event (один-к-одному)
            modelBuilder.Entity<Post>()
                .HasOne(p => p.Event)
                .WithOne(e => e.Post)
                .HasForeignKey<Event>(e => e.post_id);

            // 4. Post -> Interactions (один-ко-многим)
            modelBuilder.Entity<Post>()
                .HasMany(p => p.Interactions)
                .WithOne(i => i.Post)
                .HasForeignKey(i => i.post_id);

            // 5. User -> Interactions (один-ко-многим)
            modelBuilder.Entity<User>()
                .HasMany(u => u.Interactions)
                .WithOne(i => i.User)
                .HasForeignKey(i => i.user_id);

            // 6. Post -> Post (самореференция для комментариев)
            modelBuilder.Entity<Post>()
                .HasOne(p => p.ParentPost)
                .WithMany(p => p.Replies)
                .HasForeignKey(p => p.parent_post_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PostTag>()
                .HasKey(pt => new { pt.post_id, pt.tag_id });

            modelBuilder.Entity<PostTag>()
                .HasOne(pt => pt.Post)
                .WithMany(p => p.PostTags)
                .HasForeignKey(pt => pt.post_id);

            modelBuilder.Entity<PostTag>()
                .HasOne(pt => pt.Tag)
                .WithMany(t => t.PostTags)
                .HasForeignKey(pt => pt.tag_id);

            // Индексы
            modelBuilder.Entity<Post>()
                .HasIndex(p => p.created_at);

            modelBuilder.Entity<Post>()
                .HasIndex(p => p.post_type);

            modelBuilder.Entity<Interaction>()
                .HasIndex(i => i.interaction_type);

            modelBuilder.Entity<Tag>()
                .HasIndex(t => t.tag_name);

            modelBuilder.Entity<Event>()
                .HasIndex(e => e.event_time);

            modelBuilder.Entity<Interaction>()
                .HasIndex(i => new { i.user_id, i.post_id, i.interaction_type })
                .IsUnique();
        }
    }
}