using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GreenswampSite.Models;

namespace GreenswampSite.Data
{
    public class AppIdentityDbContext : IdentityDbContext<Auth>
    {
        public AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Auth>().ToTable("Auth");

            // Игнорируем модели из основного контекста
            builder.Ignore<User>();
            builder.Ignore<Post>();
            builder.Ignore<Tag>();
            builder.Ignore<PostTag>();
            builder.Ignore<Interaction>();
            builder.Ignore<Event>();
        }
    }
}