using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebDienThoai.Models;

public partial class DienthoaiContext : DbContext
{
    public DienthoaiContext()
    {
    }

    public DienthoaiContext(DbContextOptions<DienthoaiContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Accessory> Accessories { get; set; }

    public virtual DbSet<AccessoryType> AccessoryTypes { get; set; }

    public virtual DbSet<Cart> Carts { get; set; }

    public virtual DbSet<CartItem> CartItems { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductAccessory> ProductAccessories { get; set; }

    public virtual DbSet<ProductImage> ProductImages { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-S8A7OSA;Database=Dienthoai;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Accessory>(entity =>
        {
            entity.HasKey(e => e.AccessoryId).HasName("PK__Accessor__09C3F09B3ED39307");

            entity.ToTable("Accessory");

            entity.HasIndex(e => e.AccessoryTypeId, "IX_Accessory_AccessoryTypeId");

            entity.HasIndex(e => e.CompatiblePhone, "IX_Accessory_CompatiblePhone");

            entity.Property(e => e.AccessoryName).HasMaxLength(200);
            entity.Property(e => e.Brand).HasMaxLength(100);
            entity.Property(e => e.CompatiblePhone).HasMaxLength(200);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())", "DF_Accessory_CreatedDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.ImagePath).HasMaxLength(255);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.SalePrice).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.AccessoryType).WithMany(p => p.Accessories)
                .HasForeignKey(d => d.AccessoryTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Accessory__AccessoryTypeId");
        });

        modelBuilder.Entity<AccessoryType>(entity =>
        {
            entity.HasKey(e => e.AccessoryTypeId).HasName("PK__Accessor__76778E0D8C901064");

            entity.ToTable("AccessoryType");

            entity.HasIndex(e => e.TypeName, "UQ__Accessor__D4E7DFA8331F4DD8").IsUnique();

            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.Icon).HasMaxLength(50);
            entity.Property(e => e.TypeName).HasMaxLength(100);
        });

        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasKey(e => e.CartId).HasName("PK__Cart__51BCD7B7FA903B5C");

            entity.ToTable("Cart");

            entity.HasIndex(e => e.UserId, "UQ__Cart__1788CC4DA36555EF").IsUnique();

            entity.HasOne(d => d.User).WithOne(p => p.Cart)
                .HasForeignKey<Cart>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Cart__UserId");
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(e => e.CartItemId).HasName("PK__CartItem__488B0B0A7ABFF030");

            entity.ToTable("CartItem");

            entity.Property(e => e.Quantity).HasDefaultValue(1, "DF_CartItem_Quantity");

            entity.HasOne(d => d.Accessory).WithMany(p => p.CartItems)
                .HasForeignKey(d => d.AccessoryId)
                .HasConstraintName("FK__CartItem__AccessoryId");

            entity.HasOne(d => d.Cart).WithMany(p => p.CartItems)
                .HasForeignKey(d => d.CartId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CartItem__CartId");

            entity.HasOne(d => d.Product).WithMany(p => p.CartItems)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__CartItem__ProductId");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__Orders__C3905BCF1A61F00B");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())", "DF_Orders_CreatedAt")
                .HasColumnType("datetime");
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(50)
                .HasDefaultValue("COD", "DF_Orders_PaymentMethod");
            entity.Property(e => e.ShippingAddress).HasMaxLength(300);
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValue("Pending", "DF_Orders_Status");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Orders__UserId");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.OrderItemId).HasName("PK__OrderIte__57ED0681E935EFA8");

            entity.ToTable("OrderItem");

            entity.Property(e => e.Quantity).HasDefaultValue(1, "DF_OrderItem_Quantity");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OrderItem__OrderId");

            entity.HasOne(d => d.Product).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__OrderItem__ProductId");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK__Products__B40CC6CD6CBD812E");

            entity.Property(e => e.Brand).HasMaxLength(100);
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.Compatible).HasMaxLength(200);
            entity.Property(e => e.ImagePath).HasMaxLength(255);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.ProductName).HasMaxLength(200);
            entity.Property(e => e.SalePrice).HasColumnType("decimal(18, 0)");
        });

        modelBuilder.Entity<ProductAccessory>(entity =>
        {
            entity.HasKey(e => e.ProductAccessoryId).HasName("PK__ProductA__9F59DE44415E8C54");

            entity.ToTable("ProductAccessory");

            entity.HasIndex(e => e.AccessoryId, "IX_ProductAccessory_AccessoryId");

            entity.HasIndex(e => e.ProductId, "IX_ProductAccessory_ProductId");

            entity.HasIndex(e => new { e.ProductId, e.AccessoryId }, "UQ__ProductAccessory").IsUnique();

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())", "DF_ProductAccessory_CreatedDate")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Accessory).WithMany(p => p.ProductAccessories)
                .HasForeignKey(d => d.AccessoryId)
                .HasConstraintName("FK__ProductAccessory__AccessoryId");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductAccessories)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__ProductAccessory__ProductId");
        });

        modelBuilder.Entity<ProductImage>(entity =>
        {
            entity.HasKey(e => e.ProductImageId).HasName("PK__ProductI__07B2B1B8E6875DFB");

            entity.ToTable("ProductImage");

            entity.HasIndex(e => e.IsMain, "IX_ProductImage_IsMain");

            entity.HasIndex(e => e.ProductId, "IX_ProductImage_ProductId");

            entity.Property(e => e.ImagePath).HasMaxLength(255);

            entity.HasOne(d => d.Product).WithMany(p => p.ProductImages)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__ProductImage__ProductId");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C4A41BE50");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D10534E76E311D").IsUnique();

            entity.HasIndex(e => e.UserName, "UQ__Users__C9F2845671BDE8F4").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(300);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasDefaultValue("customer", "DF_Users_Role");
            entity.Property(e => e.UserName).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
