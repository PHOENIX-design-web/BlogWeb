using BlogWeb.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace BlogWeb.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
         public DbSet<PostMv> Posts { get; set; }
        public DbSet<CategoryMv> Categories { get; set; }
        public DbSet<CommentMv> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<CategoryMv>().HasData(
                new CategoryMv { CategoryId = 1, Name = "Technology" },
                new CategoryMv { CategoryId = 2, Name = "Health" },
                new CategoryMv { CategoryId = 3, Name = "LifeStyle" }
                );
            modelBuilder.Entity<PostMv>().HasData(

new PostMv
{
    PostId = 1,
    Title = "Tech Post 1",
    Content = "Content of Tech Post 1",
    Author = "John Doe",
    PublishedDate = new DateTime(2023, 1, 1), // Static date instead of DateTime.Now
    CategoryId = 1,
    FeatureImagePath = "tech_image.jpg", // Sample image path
},
                new PostMv
                {
                    PostId = 2,
                    Title = "Health Post 1",
                    Content = "Content of Health Post 1",
                    Author = "Jane Doe",
                    PublishedDate = new DateTime(2023, 1, 1), // Static date
                    CategoryId = 2,
                    FeatureImagePath = "health_image.jpg", // Sample image path
                },
                new PostMv
                {
                    PostId = 3,
                    Title = "Lifestyle Post 1",
                    Content = "Content of Lifestyle Post 1",
                    Author = "Alex Smith",
                    PublishedDate = new DateTime(2023, 1, 1), // Static date
                    CategoryId = 3,
                    FeatureImagePath = "lifestyle_image.jpg", // Sample image path
                }
                );
        }
    }
}
    


