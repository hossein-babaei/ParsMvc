using Helpers;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace PMVC.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<AdminTheme> AdminTheme { get; set; }
        public DbSet<ApplicationUser> ApplicationUser { get; set; }
        public DbSet<Blog> Blog { get; set; }
        public DbSet<BlogPostTags> BlogPostTags { get; set; }
        public DbSet<Comment> Comment { get; set; }
        public DbSet<CommentScore> CommentScore { get; set; }
        public DbSet<Config> Config { get; set; }
        public DbSet<ContactUs> ContactUs { get; set; }
        public DbSet<Faq> Faq { get; set; }
        public DbSet<SampleGallery> SampleGallery { get; set; }
        public DbSet<Samples> Samples { get; set; }
        public DbSet<SampleType> SampleType { get; set; }
        public DbSet<Services> Services { get; set; }
        public DbSet<ServicesAttr> ServicesAttr { get; set; }
        public DbSet<ServicesAttrPrice> ServicesAttrPrice { get; set; }
        public DbSet<ShortLink> ShortLink { get; set; }
        public DbSet<Tag> Tag { get; set; }
        public DbSet<UploadedFiles> UploadedFiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasDefaultSchema("dbo");

            modelBuilder.Entity<Comment>().HasOne(i => i.Blog).WithMany(a => a.Comment).OnDelete(DeleteBehavior.NoAction);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder builder)
        {
            if (!builder.IsConfigured)
            {
                builder.UseSqlServer(ConfigurationManager.AppSetting["ConnectionStrings:DefaultConnection"]);
            }

            base.OnConfiguring(builder);
        }
    }
}
