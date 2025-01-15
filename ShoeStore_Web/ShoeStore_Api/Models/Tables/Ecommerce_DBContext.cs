using System.Transactions;
using GenericRepository.DbContext_;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace ShoeStore_Api.Models.Tables
{
    public partial class Ecommerce_DBContext : DbContext, IDbContext
    {
        private readonly IConfiguration _configuration;
        public Ecommerce_DBContext()
        {
        }

        public Ecommerce_DBContext(DbContextOptions<Ecommerce_DBContext> options, IConfiguration configuration)
            : base(options)
        {
            _configuration = configuration;
        }

        public virtual DbSet<Address> Addresses { get; set; } = null!;
        public virtual DbSet<Bill> Bills { get; set; } = null!;
        public virtual DbSet<BillItem> BillItems { get; set; } = null!;
        public virtual DbSet<Brand> Brands { get; set; } = null!;
        public virtual DbSet<Category> Categories { get; set; } = null!;
        public virtual DbSet<Discount> Discounts { get; set; } = null!;
        public virtual DbSet<InvalidatedToken> InvalidatedTokens { get; set; } = null!;
        public virtual DbSet<Product> Products { get; set; } = null!;
        public virtual DbSet<ProductDiscount> ProductDiscounts { get; set; } = null!;
        public virtual DbSet<ProductItem> ProductItems { get; set; } = null!;
        public virtual DbSet<ProductVariant> ProductVariants { get; set; } = null!;
        public virtual DbSet<Review> Reviews { get; set; } = null!;
        public virtual DbSet<User> Users { get; set; } = null!;
        public virtual DbSet<Variant> Variants { get; set; } = null!;
        public virtual DbSet<VariantOption> VariantOptions { get; set; } = null!;

        public TransactionScope BeginTransaction()
        {
            return new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { Timeout = TimeSpan.FromMinutes(3), IsolationLevel = IsolationLevel.ReadCommitted });
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Address>(entity =>
            {
                entity.ToTable("Address");

                entity.Property(e => e.AddressId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Address_Id");

                entity.Property(e => e.City).HasMaxLength(50);

                entity.Property(e => e.Country).HasMaxLength(50);

                entity.Property(e => e.District).HasMaxLength(50);

                entity.Property(e => e.FullName).HasMaxLength(200);

                entity.Property(e => e.IsDefault).HasColumnName("isDefault");

                entity.Property(e => e.PhoneNumber)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Phone_Number");

                entity.Property(e => e.Province).HasMaxLength(50);

                entity.Property(e => e.UserId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("User_Id");

                entity.Property(e => e.Ward).HasMaxLength(50);

                entity.Property(e => e.ZipCode)
                    .HasMaxLength(50)
                    .HasColumnName("Zip_Code");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Addresses)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK__Address__User_Id__73852659");
            });

            modelBuilder.Entity<Bill>(entity =>
            {
                entity.ToTable("Bill");

                entity.Property(e => e.BillId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Bill_Id");

                entity.Property(e => e.CreateDate).HasColumnName("Create_Date");

                entity.Property(e => e.DiscountCode)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("Discount_Code");

                entity.Property(e => e.OrderDate).HasColumnName("Order_Date");

                entity.Property(e => e.Paid).HasDefaultValueSql("((0))");

                entity.Property(e => e.PaymentDate).HasColumnName("Payment_Date");

                entity.Property(e => e.PaymentMethod)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Payment_Method");

                entity.Property(e => e.ShippingMethod)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Shipping_Method");

                entity.Property(e => e.Status)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.TotalPrice).HasColumnName("Total_Price");

                entity.Property(e => e.UserId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("User_Id");

                entity.HasOne(d => d.DiscountCodeNavigation)
                    .WithMany(p => p.Bills)
                    .HasPrincipalKey(p => p.DiscountCode)
                    .HasForeignKey(d => d.DiscountCode)
                    .HasConstraintName("FK__Bill__Discount_C__40F9A68C");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Bills)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK__Bill__User_Id__2CF2ADDF");
            });

            modelBuilder.Entity<BillItem>(entity =>
            {
                entity.ToTable("Bill_Item");

                entity.Property(e => e.BillItemId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Bill_Item_Id");

                entity.Property(e => e.BillId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Bill_Id");

                entity.Property(e => e.OrderQuantity).HasColumnName("Order_Quantity");

                entity.Property(e => e.ProductItemId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Product_Item_Id");

                entity.Property(e => e.ShipDate).HasColumnName("Ship_Date");

                entity.HasOne(d => d.Bill)
                    .WithMany(p => p.BillItems)
                    .HasForeignKey(d => d.BillId)
                    .HasConstraintName("FK__Bill_Item__Bill___30C33EC3");

                entity.HasOne(d => d.ProductItem)
                    .WithMany(p => p.BillItems)
                    .HasForeignKey(d => d.ProductItemId)
                    .HasConstraintName("FK__Bill_Item__Produ__3587F3E0");
            });

            modelBuilder.Entity<Brand>(entity =>
            {
                entity.ToTable("Brand");

                entity.Property(e => e.BrandId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Brand_Id");

                entity.Property(e => e.BrandName)
                    .HasMaxLength(100)
                    .HasColumnName("Brand_Name");
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Category");

                entity.Property(e => e.CategoryId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Category_Id");

                entity.Property(e => e.CategoryName)
                    .HasMaxLength(100)
                    .HasColumnName("Category_Name");

                entity.Property(e => e.ParentId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Parent_Id");

                entity.HasOne(d => d.Parent)
                    .WithMany(p => p.InverseParent)
                    .HasForeignKey(d => d.ParentId)
                    .HasConstraintName("FK__Category__Parent__756D6ECB");
            });

            modelBuilder.Entity<Discount>(entity =>
            {
                entity.ToTable("Discount");

                entity.HasIndex(e => e.DiscountCode, "UQ__Discount__79976906B077549D")
                    .IsUnique();

                entity.Property(e => e.DiscountId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Discount_Id");

                entity.Property(e => e.DiscountCode)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("Discount_Code");

                entity.Property(e => e.DiscountDescription)
                    .HasMaxLength(2000)
                    .HasColumnName("Discount_Description");

                entity.Property(e => e.DiscountUnit)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("Discount_Unit");

                entity.Property(e => e.DiscountValue).HasColumnName("Discount_Value");

                entity.Property(e => e.EndDate)
                    .HasColumnType("datetime")
                    .HasColumnName("End_Date");

                entity.Property(e => e.MaxDiscountAmount).HasColumnName("Max_Discount_Amount");

                entity.Property(e => e.MinOrderValue).HasColumnName("Min_Order_Value");

                entity.Property(e => e.StartDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Start_Date");
            });

            modelBuilder.Entity<InvalidatedToken>(entity =>
            {
                entity.HasKey(e => e.TokenId)
                    .HasName("PK__invalida__3213E83FA75EB8D2");

                entity.ToTable("Invalidated_Token");

                entity.Property(e => e.TokenId)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("Token_Id");

                entity.Property(e => e.ExpiryTime)
                    .HasPrecision(6)
                    .HasColumnName("Expiry_Time");
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Product");

                entity.ToTable(tb => tb.IsTemporal(ttb =>
    {
        ttb.UseHistoryTable("MSSQL_TemporalHistoryFor_1669580986", "dbo");
        ttb
            .HasPeriodStart("SysStartTime")
            .HasColumnName("SysStartTime");
        ttb
            .HasPeriodEnd("SysEndTime")
            .HasColumnName("SysEndTime");
    }
));

                entity.Property(e => e.ProductId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Product_Id");

                entity.Property(e => e.BrandId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Brand_id");

                entity.Property(e => e.CategoryId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Category_Id");

                entity.Property(e => e.CreateDate).HasColumnName("Create_Date");

                entity.Property(e => e.ProductDescription)
                    .HasMaxLength(4000)
                    .HasColumnName("Product_Description");

                entity.Property(e => e.ProductImages)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Product_Images");

                entity.Property(e => e.ProductName)
                    .HasMaxLength(200)
                    .HasColumnName("Product_Name");

                entity.Property(e => e.UpdateDate).HasColumnName("Update_Date");

                entity.HasOne(d => d.Brand)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.BrandId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Product__Brand_i__4A8310C6");

                entity.HasOne(d => d.Category)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.CategoryId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Product__Categor__498EEC8D");
            });

            modelBuilder.Entity<ProductDiscount>(entity =>
            {
                entity.HasKey(p=>new {p.ProductId,p.DiscountId});

                entity.ToTable("Product_Discount");

                entity.Property(e => e.DiscountId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Discount_Id");

                entity.Property(e => e.ProductId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Product_Id");

                entity.HasOne(d => d.Discount)
                    .WithMany()
                    .HasForeignKey(d => d.DiscountId)
                    .HasConstraintName("FK__Product_D__Disco__3E1D39E1");

                entity.HasOne(d => d.Product)
                    .WithMany()
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK__Product_D__Produ__3A4CA8FD");
            });

            modelBuilder.Entity<ProductItem>(entity =>
            {
                entity.ToTable("Product_Item");

                entity.ToTable(tb => tb.IsTemporal(ttb =>
    {
        ttb.UseHistoryTable("MSSQL_TemporalHistoryFor_1141579105_9A48FE26", "dbo");
        ttb
            .HasPeriodStart("SysStartTime")
            .HasColumnName("SysStartTime");
        ttb
            .HasPeriodEnd("SysEndTime")
            .HasColumnName("SysEndTime");
    }
));

                entity.Property(e => e.ProductItemId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Product_Item_id");

                entity.Property(e => e.ProductId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Product_Id");

                entity.Property(e => e.ProductPrice).HasColumnName("Product_Price");

                entity.Property(e => e.Sku)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SKU");

                entity.Property(e => e.StockQuantity).HasColumnName("Stock_Quantity");

                entity.Property(e => e.VariantImg)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("Variant_Img");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.ProductItems)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK__Product_I__Produ__02FC7413");
            });

            modelBuilder.Entity<ProductVariant>(entity =>
            {
                entity.HasKey(e => new { e.VariantOptionId, e.ProductItemId });

                entity.ToTable("Product_Variant");

                entity.HasIndex(e => new { e.VariantOptionId, e.ProductItemId }, "UQ__Product___7B894B3D3A30E1FE")
                    .IsUnique();

                entity.Property(e => e.ProductItemId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Product_Item_Id");

                entity.Property(e => e.VariantOptionId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Variant_Option_Id");

                entity.HasOne(d => d.ProductItem)
                    .WithMany()
                    .HasForeignKey(d => d.ProductItemId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Product_V__Produ__37703C52");

                entity.HasOne(d => d.VariantOption)
                    .WithMany()
                    .HasForeignKey(d => d.VariantOptionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Product_V__Varia__078C1F06");
            });

            modelBuilder.Entity<Review>(entity =>
            {
                entity.ToTable("Review");

                entity.Property(e => e.ReviewId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Review_Id");

                entity.Property(e => e.CreateDate).HasColumnName("Create_Date");

                entity.Property(e => e.ProductId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Product_Id");

                entity.Property(e => e.Rating).HasColumnName("rating");

                entity.Property(e => e.ReviewContent)
                    .HasMaxLength(4000)
                    .IsUnicode(false)
                    .HasColumnName("Review_Content");

                entity.Property(e => e.UpdateDate).HasColumnName("Update_Date");

                entity.Property(e => e.UserId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("User_Id");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.Reviews)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK__Review__Product___45BE5BA9");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Reviews)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK__Review__User_Id__44CA3770");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("User");

                entity.HasIndex(e => e.UserEmail, "User_UNIQUE")
                    .IsUnique();

                entity.Property(e => e.UserId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("User_Id");

                entity.Property(e => e.CreateAt).HasPrecision(0);

                entity.Property(e => e.Dob).HasColumnType("date");

                entity.Property(e => e.Fullname)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Gender).HasMaxLength(10);

                entity.Property(e => e.IsActivate).HasColumnName("isActivate");

                entity.Property(e => e.IsAdmin).HasColumnName("Is_Admin");

                entity.Property(e => e.IsDelete).HasColumnName("isDelete");

                entity.Property(e => e.Phonenumber)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.RefreshToken)
                    .HasColumnType("text")
                    .HasColumnName("Refresh_Token");

                entity.Property(e => e.UpdateAt).HasPrecision(0);

                entity.Property(e => e.UserEmail)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("User_Email");

                entity.Property(e => e.UserPassword)
                    .HasMaxLength(60)
                    .HasColumnName("User_password");

                entity.Property(e => e.UserPicture)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("User_Picture");

                entity.Property(e => e.Username)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Variant>(entity =>
            {
                entity.ToTable("Variant");

                entity.Property(e => e.VariantId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Variant_Id");

                entity.Property(e => e.ProductId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Product_Id");

                entity.Property(e => e.VariantName)
                    .HasMaxLength(50)
                    .HasColumnName("Variant_Name");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.Variants)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK__Variant__Product__02084FDA");
            });

            modelBuilder.Entity<VariantOption>(entity =>
            {
                entity.ToTable("Variant_Option");

                entity.Property(e => e.VariantOptionId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Variant_Option_Id");

                entity.Property(e => e.Option)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.VariantId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Variant_Id");

                entity.HasOne(d => d.Variant)
                    .WithMany(p => p.VariantOptions)
                    .HasForeignKey(d => d.VariantId)
                    .HasConstraintName("FK__Variant_O__Varia__06CD04F7");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
