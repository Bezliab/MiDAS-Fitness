using Microsoft.EntityFrameworkCore;
using MIDAS_Fitness.Models;

namespace MIDAS_Fitness.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<PersonalDetails> PersonalDetails { get; set; }
        public DbSet<EmailTrackingEvent> EmailTrackingEvents { get; set; }
        public DbSet<EmailTrackingLink> EmailTrackingLinks { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<User> Users { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure PersonalDetails entity
            modelBuilder.Entity<PersonalDetails>()
                .HasKey(p => p.Id);

            modelBuilder.Entity<PersonalDetails>()
                .Property(p => p.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<PersonalDetails>()
                .Property(p => p.LastName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<PersonalDetails>()
                .Property(p => p.Email)
                .IsRequired()
                .HasMaxLength(255);

            modelBuilder.Entity<PersonalDetails>()
                .Property(p => p.PasswordHash)
                .IsRequired()
                .HasMaxLength(500); // Increased length for hashed passwords

            modelBuilder.Entity<PersonalDetails>()
                .Property(p => p.CellPhone)
                .IsRequired()
                .HasMaxLength(20);

            modelBuilder.Entity<PersonalDetails>()
                .Property(p => p.Street)
                .IsRequired()
                .HasMaxLength(255);

            modelBuilder.Entity<PersonalDetails>()
                .Property(p => p.City)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<PersonalDetails>()
                .Property(p => p.PostalCode)
                .IsRequired()
                .HasMaxLength(20);

            modelBuilder.Entity<PersonalDetails>()
                .Property(p => p.ProfilePhotoPath)
                .IsRequired(false)
                .HasMaxLength(255);

            modelBuilder.Entity<PersonalDetails>()
                .Property(p => p.DateOfBirth)
                .HasColumnType("datetime2");

            modelBuilder.Entity<PersonalDetails>()
                .Property(p => p.StartDate)
                .HasColumnType("datetime2");

            // Configure EmailTrackingEvent entity

            modelBuilder.Entity<EmailTrackingEvent>()
                .HasIndex(e => e.TrackingId);
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EmailTrackingEvent>()
                .HasIndex(e => e.RecipientEmail);

            modelBuilder.Entity<EmailTrackingLink>()
                .HasIndex(e => e.TrackingId);

            modelBuilder.Entity<EmailTrackingLink>()
                .HasIndex(e => e.LinkId);


            // Configure BlogPost entity
            modelBuilder.Entity<BlogPost>()
                .HasKey(b => b.Id);

            modelBuilder.Entity<BlogPost>()
                .Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<BlogPost>()
                .Property(b => b.Subtitle)
                .IsRequired()
                .HasMaxLength(500);

            modelBuilder.Entity<BlogPost>()
                .Property(b => b.Content)
                .IsRequired();

            modelBuilder.Entity<BlogPost>()
                .Property(b => b.Author)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<BlogPost>()
                .Property(b => b.Category)
                .HasMaxLength(50);

            modelBuilder.Entity<BlogPost>()
                .Property(b => b.ImagePath)
                .HasMaxLength(255);

            // Configure User entity
            modelBuilder.Entity<User>()
                .HasKey(u => u.Id);

            modelBuilder.Entity<User>()
                .Property(u => u.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<User>()
                .Property(u => u.LastName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<User>()
                .Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(255);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(500);

            modelBuilder.Entity<User>()
                .Property(u => u.PhoneNumber)
                .HasMaxLength(20);

            modelBuilder.Entity<User>()
                .Property(u => u.CreatedDate)
                .HasColumnType("datetime2");
        }
    }
}



    