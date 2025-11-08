using FreakyFashion.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FreakyFashion.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets - Represent tables in the database
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Category entity
            modelBuilder.Entity<Category>(entity =>
            {
                // Table name
                entity.ToTable("Categories");

                // Primary Key
                entity.HasKey(c => c.Id);

                // Properties
                entity.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(c => c.Image)
                    .HasMaxLength(500);

                entity.Property(c => c.UrlSlug)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(c => c.CreatedAt)
                    .IsRequired()
                    .HasDefaultValueSql("GETUTCDATE()");

                // Unique Index on UrlSlug
                entity.HasIndex(c => c.UrlSlug)
                    .IsUnique()
                    .HasDatabaseName("IX_Categories_UrlSlug");

                // Configure relationship: One Category -> Many Products
                entity.HasMany(c => c.Products)
                    .WithOne(p => p.Category)
                    .HasForeignKey(p => p.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete
            });

            // Configure Product entity
            modelBuilder.Entity<Product>(entity =>
            {
                // Table name
                entity.ToTable("Products");

                // Primary Key
                entity.HasKey(p => p.Id);

                // Properties
                entity.Property(p => p.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(p => p.Description)
                    .HasMaxLength(1000);

                entity.Property(p => p.Price)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)");

                entity.Property(p => p.Image)
                    .HasMaxLength(500);

                entity.Property(p => p.UrlSlug)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(p => p.CreatedAt)
                    .IsRequired()
                    .HasDefaultValueSql("GETUTCDATE()");

                // Unique Index on UrlSlug
                entity.HasIndex(p => p.UrlSlug)
                    .IsUnique()
                    .HasDatabaseName("IX_Products_UrlSlug");

                // Index on CategoryId for faster lookups
                entity.HasIndex(p => p.CategoryId)
                    .HasDatabaseName("IX_Products_CategoryId");
            });
        }
    }
}