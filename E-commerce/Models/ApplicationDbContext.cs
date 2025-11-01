using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace E_commerce.Models
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Product Configuration
            builder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Price).HasColumnType("decimal(18,2)");
                entity.HasOne(p => p.Category)
                    .WithMany(c => c.Products)
                    .HasForeignKey(p => p.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Order Configuration
            builder.Entity<Order>(entity =>
            {
                entity.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
                entity.HasOne(o => o.User)
                    .WithMany(u => u.Orders)
                    .HasForeignKey(o => o.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // OrderItem Configuration
            builder.Entity<OrderItem>(entity =>
            {
                entity.Property(oi => oi.Price).HasColumnType("decimal(18,2)");
                entity.HasOne(oi => oi.Order)
                    .WithMany(o => o.OrderItems)
                    .HasForeignKey(oi => oi.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(oi => oi.Product)
                    .WithMany(p => p.OrderItems)
                    .HasForeignKey(oi => oi.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // CartItem Configuration
            builder.Entity<CartItem>(entity =>
            {
                entity.HasOne(ci => ci.User)
                    .WithMany(u => u.CartItems)
                    .HasForeignKey(ci => ci.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(ci => ci.Product)
                    .WithMany(p => p.CartItems)
                    .HasForeignKey(ci => ci.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(ci => new { ci.UserId, ci.ProductId }).IsUnique();
            });

            // SEED DATA

            // Seed Roles
            var adminRoleId = "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p";
            var customerRoleId = "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q";

            builder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = adminRoleId,
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                new IdentityRole
                {
                    Id = customerRoleId,
                    Name = "Customer",
                    NormalizedName = "CUSTOMER",
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                }
            );

            // Seed Users
            var hasher = new PasswordHasher<ApplicationUser>();

            var adminUserId = "admin-user-id-1234567890";
            var customer1Id = "customer1-id-1234567890";
            var customer2Id = "customer2-id-1234567890";

            builder.Entity<ApplicationUser>().HasData(
                new ApplicationUser
                {
                    Id = adminUserId,
                    UserName = "admin@ecommerce.com",
                    NormalizedUserName = "ADMIN@ECOMMERCE.COM",
                    Email = "admin@ecommerce.com",
                    NormalizedEmail = "ADMIN@ECOMMERCE.COM",
                    EmailConfirmed = true,
                    PasswordHash = hasher.HashPassword(null, "Admin@123"),
                    SecurityStamp = Guid.NewGuid().ToString(),
                    Role = "Admin",
                    Age = 30,
                    CreatedAt = DateTime.UtcNow
                },
                new ApplicationUser
                {
                    Id = customer1Id,
                    UserName = "john.doe@email.com",
                    NormalizedUserName = "JOHN.DOE@EMAIL.COM",
                    Email = "john.doe@email.com",
                    NormalizedEmail = "JOHN.DOE@EMAIL.COM",
                    EmailConfirmed = true,
                    PasswordHash = hasher.HashPassword(null, "Customer@123"),
                    SecurityStamp = Guid.NewGuid().ToString(),
                    Role = "Customer",
                    Age = 28,
                    CreatedAt = DateTime.UtcNow
                },
                new ApplicationUser
                {
                    Id = customer2Id,
                    UserName = "jane.smith@email.com",
                    NormalizedUserName = "JANE.SMITH@EMAIL.COM",
                    Email = "jane.smith@email.com",
                    NormalizedEmail = "JANE.SMITH@EMAIL.COM",
                    EmailConfirmed = true,
                    PasswordHash = hasher.HashPassword(null, "Customer@123"),
                    SecurityStamp = Guid.NewGuid().ToString(),
                    Role = "Customer",
                    Age = 25,
                    CreatedAt = DateTime.UtcNow
                }
            );

            // Seed User Roles
            builder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string>
                {
                    RoleId = adminRoleId,
                    UserId = adminUserId
                },
                new IdentityUserRole<string>
                {
                    RoleId = customerRoleId,
                    UserId = customer1Id
                },
                new IdentityUserRole<string>
                {
                    RoleId = customerRoleId,
                    UserId = customer2Id
                }
            );

            // Seed Categories
            builder.Entity<Category>().HasData(
                new Category
                {
                    Id = 1,
                    Name = "Electronics",
                    Description = "Electronic devices and accessories",
                    CreatedAt = DateTime.UtcNow
                },
                new Category
                {
                    Id = 2,
                    Name = "Clothing",
                    Description = "Men's and Women's fashion",
                    CreatedAt = DateTime.UtcNow
                },
                new Category
                {
                    Id = 3,
                    Name = "Books",
                    Description = "Books and reading materials",
                    CreatedAt = DateTime.UtcNow
                },
                new Category
                {
                    Id = 4,
                    Name = "Home & Kitchen",
                    Description = "Home appliances and kitchen items",
                    CreatedAt = DateTime.UtcNow
                },
                new Category
                {
                    Id = 5,
                    Name = "Sports",
                    Description = "Sports equipment and accessories",
                    CreatedAt = DateTime.UtcNow
                }
            );

            // Seed Products
            builder.Entity<Product>().HasData(
                
                new Product
                {
                    Id = 1,
                    Name = "Smartphone X Pro",
                    Description = "Latest flagship smartphone with advanced features",
                    Price = 999.99m,
                    Quantity = 50,
                    CategoryId = 1,
                    ImageUrl = "/images/products/smartphone.jpg",
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Id = 2,
                    Name = "Wireless Headphones",
                    Description = "Premium noise-canceling wireless headphones",
                    Price = 249.99m,
                    Quantity = 100,
                    CategoryId = 1,
                    ImageUrl = "/images/products/headphones.jpg",
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Id = 3,
                    Name = "Laptop Pro 15",
                    Description = "High-performance laptop for professionals",
                    Price = 1599.99m,
                    Quantity = 30,
                    CategoryId = 1,
                    ImageUrl = "/images/products/laptop.jpg",
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Id = 4,
                    Name = "Men's Casual Shirt",
                    Description = "Comfortable cotton casual shirt",
                    Price = 39.99m,
                    Quantity = 200,
                    CategoryId = 2,
                    ImageUrl = "/images/products/shirt.jpg",
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Id = 5,
                    Name = "Women's Summer Dress",
                    Description = "Elegant summer dress in various colors",
                    Price = 59.99m,
                    Quantity = 150,
                    CategoryId = 2,
                    ImageUrl = "/images/products/dress.jpg",
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Id = 6,
                    Name = "Denim Jeans",
                    Description = "Classic fit denim jeans",
                    Price = 49.99m,
                    Quantity = 180,
                    CategoryId = 2,
                    ImageUrl = "/images/products/jeans.jpg",
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Id = 7,
                    Name = "Programming Fundamentals",
                    Description = "Comprehensive guide to programming",
                    Price = 29.99m,
                    Quantity = 75,
                    CategoryId = 3,
                    ImageUrl = "/images/products/book-programming.jpg",
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Id = 8,
                    Name = "Mystery Novel Collection",
                    Description = "Bestselling mystery novels bundle",
                    Price = 24.99m,
                    Quantity = 120,
                    CategoryId = 3,
                    ImageUrl = "/images/products/book-mystery.jpg",
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Id = 9,
                    Name = "Coffee Maker Deluxe",
                    Description = "Programmable coffee maker with timer",
                    Price = 79.99m,
                    Quantity = 60,
                    CategoryId = 4,
                    ImageUrl = "/images/products/coffee-maker.jpg",
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Id = 10,
                    Name = "Non-Stick Cookware Set",
                    Description = "10-piece non-stick cookware set",
                    Price = 149.99m,
                    Quantity = 45,
                    CategoryId = 4,
                    ImageUrl = "/images/products/cookware.jpg",
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Id = 11,
                    Name = "Yoga Mat Premium",
                    Description = "Extra thick yoga mat with carrying strap",
                    Price = 34.99m,
                    Quantity = 90,
                    CategoryId = 5,
                    ImageUrl = "/images/products/yoga-mat.jpg",
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Id = 12,
                    Name = "Running Shoes",
                    Description = "Lightweight running shoes with cushioning",
                    Price = 89.99m,
                    Quantity = 110,
                    CategoryId = 5,
                    ImageUrl = "/images/products/running-shoes.jpg",
                    CreatedAt = DateTime.UtcNow
                }
            );
        }
    }
}