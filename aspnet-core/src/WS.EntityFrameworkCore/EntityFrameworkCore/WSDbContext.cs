using WS.SystemParameters;
using WS.DataPermissons;
using WS.Categorys;
using WS.CategoryGroupSubsystems;
using WS.CategoryGroups;
using WS.Products;
using WS.Orders;
using WS.OrderItems;
using Abp.IdentityServer4vNext;
using Abp.Zero.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using WS.Authorization.Delegation;
using WS.Authorization.Roles;
using WS.Authorization.Users;
using WS.Chat;
using WS.Editions;
using WS.Friendships;
using WS.MultiTenancy;
using WS.MultiTenancy.Accounting;
using WS.MultiTenancy.Payments;
using WS.Storage;
using WS.OrganizationUnits;

namespace WS.EntityFrameworkCore
{
    public class WSDbContext : AbpZeroDbContext<Tenant, Role, User, WSDbContext>, IAbpPersistedGrantDbContext
    {
        public virtual DbSet<SystemParameter> SystemParameters { get; set; }

        public virtual DbSet<DataPermisson> DataPermissons { get; set; }

        public virtual DbSet<Category> Categories { get; set; }

        public virtual DbSet<OrganizationUnitExtended> OrganizationUnitExtendeds { get; set; }

        public virtual DbSet<CategoryGroupSubsystem> CategoryGroupSubsystems { get; set; }

        public virtual DbSet<CategoryGroup> CategoryGroups { get; set; }

        public virtual DbSet<Product> Products { get; set; }

        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderItem> OrderItems { get; set; }


        /* Define an IDbSet for each entity of the application */

        public virtual DbSet<BinaryObject> BinaryObjects { get; set; }

        public virtual DbSet<Friendship> Friendships { get; set; }

        public virtual DbSet<ChatMessage> ChatMessages { get; set; }

        public virtual DbSet<SubscribableEdition> SubscribableEditions { get; set; }

        public virtual DbSet<SubscriptionPayment> SubscriptionPayments { get; set; }

        public virtual DbSet<Invoice> Invoices { get; set; }

        public virtual DbSet<PersistedGrantEntity> PersistedGrants { get; set; }

        public virtual DbSet<SubscriptionPaymentExtensionData> SubscriptionPaymentExtensionDatas { get; set; }

        public virtual DbSet<UserDelegation> UserDelegations { get; set; }

        public WSDbContext(DbContextOptions<WSDbContext> options)
            : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SystemParameter>(s =>
            {
                s.HasIndex(e => new { e.TenantId });
            });
            modelBuilder.Entity<Category>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<CategoryGroupSubsystem>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<CategoryGroup>(c =>
                       {
                           c.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Product>(p =>
                       {
                           p.HasIndex(e => new { e.CategoryId });
                           p.HasIndex(e => new { e.Code });
                       });
            modelBuilder.Entity<BinaryObject>(b =>
                       {
                           b.HasIndex(e => new { e.TenantId });
                       });
            modelBuilder.Entity<Order>(o =>
                            {
                                o.HasMany(order => order.OrderItems)
                                .WithOne(item => item.Order)
                                .HasForeignKey(item => item.OrderId)
                                .OnDelete(DeleteBehavior.Cascade);

                                o.HasIndex(e => new { e.OrderNumber });
                                o.HasIndex(e => new { e.CustomerId });
                                o.HasIndex(e => new { e.OrderDate });
                                o.HasIndex(e => new { e.Status });
                            });

            modelBuilder.Entity<OrderItem>(oi =>
            {
                oi.HasIndex(e => new { e.OrderId, e.ProductId });
                oi.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
                oi.Property(e => e.TotalPrice).HasColumnType("decimal(18,2)");
                
            });

            modelBuilder.Entity<ChatMessage>(b =>
            {
                b.HasIndex(e => new { e.TenantId, e.UserId, e.ReadState });
                b.HasIndex(e => new { e.TenantId, e.TargetUserId, e.ReadState });
                b.HasIndex(e => new { e.TargetTenantId, e.TargetUserId, e.ReadState });
                b.HasIndex(e => new { e.TargetTenantId, e.UserId, e.ReadState });
            });

            modelBuilder.Entity<Friendship>(b =>
            {
                b.HasIndex(e => new { e.TenantId, e.UserId });
                b.HasIndex(e => new { e.TenantId, e.FriendUserId });
                b.HasIndex(e => new { e.FriendTenantId, e.UserId });
                b.HasIndex(e => new { e.FriendTenantId, e.FriendUserId });
            });

            modelBuilder.Entity<Tenant>(b =>
            {
                b.HasIndex(e => new { e.SubscriptionEndDateUtc });
                b.HasIndex(e => new { e.CreationTime });
            });

            modelBuilder.Entity<SubscriptionPayment>(b =>
            {
                b.HasIndex(e => new { e.Status, e.CreationTime });
                b.HasIndex(e => new { PaymentId = e.ExternalPaymentId, e.Gateway });
            });

            modelBuilder.Entity<SubscriptionPaymentExtensionData>(b =>
            {
                b.HasQueryFilter(m => !m.IsDeleted)
                    .HasIndex(e => new { e.SubscriptionPaymentId, e.Key, e.IsDeleted })
                    .IsUnique();
            });

            modelBuilder.Entity<UserDelegation>(b =>
            {
                b.HasIndex(e => new { e.TenantId, e.SourceUserId });
                b.HasIndex(e => new { e.TenantId, e.TargetUserId });
            });

            modelBuilder.ConfigurePersistedGrantEntity();
        }
    }
}