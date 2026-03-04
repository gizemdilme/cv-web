using Microsoft.EntityFrameworkCore;
using CvWeb.Models;

namespace CvWeb.Data
{
    public class CvDbContext : DbContext
    {
        public CvDbContext(DbContextOptions<CvDbContext> options) : base(options)
        {
        }

        public DbSet<About> Abouts { get; set; }
        public DbSet<Awards> Awards { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Education> Educations { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<Interests> Interests { get; set; }
        public DbSet<Login> Logins { get; set; }
        public DbSet<Skills> Skills { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Tablo isimlerini küçük harfle PostgreSQL uyumlu yap
            modelBuilder.Entity<About>().ToTable("about");
            modelBuilder.Entity<Awards>().ToTable("awards");
            modelBuilder.Entity<Contact>().ToTable("contact");
            modelBuilder.Entity<Education>().ToTable("education");
            modelBuilder.Entity<Experience>().ToTable("experience");
            modelBuilder.Entity<Interests>().ToTable("interests");
            modelBuilder.Entity<Login>().ToTable("login");
            modelBuilder.Entity<Skills>().ToTable("skills");
        }
    }
}

