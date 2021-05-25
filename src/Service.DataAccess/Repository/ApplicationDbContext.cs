using Microsoft.EntityFrameworkCore;
using Service.DataAccess.Model;
using Service.DataAccess.Extensions;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using com.Shared.Core.Consts;

namespace Service.DataAccess.Repository
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
           : base(options)
        {

        }

        #region DbSets
        public virtual DbSet<Brand> Brands { get; set; }
        public virtual DbSet<AttributeName> AttributeNames { get; set; }
        public virtual DbSet<AttributeValue> AttributeValues { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<CategoryAttribute> CategoryAttributes { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Edition> Editions { get; set; }
        public virtual DbSet<Specification> Specifications { get; set; }
        public virtual DbSet<Provider> Providers { get; set; }
        public virtual DbSet<Link> Links { get; set; }
        public virtual DbSet<RawPrice> RawPrices { get; set; }
        public virtual DbSet<LinkActivity> LinkActivities { get; set; }

        public virtual DbSet<BrandHourly> BrandHourly { get; set; }
        public virtual DbSet<EditionDaily> EditionDaily { get; set; }
        public virtual DbSet<EditionHourly> EditionHourly { get; set; }
        public virtual DbSet<EditionMonthly> EditionMonthly { get; set; }
        public virtual DbSet<SpecificationDaily> SpecificationDaily { get; set; }
        public virtual DbSet<SpecificationHourly> SpecificationHourly { get; set; }
        public virtual DbSet<SpecificationMonthly> SpecificationMonthly { get; set; }

        public virtual DbSet<Business> Businesses { get; set; }

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<WatchList> WatchLists { get; set; }
        public virtual DbSet<Market> Markets { get; set; }

        public virtual DbSet<RawPriceSpecHourly> RawPriceSummaries { get; set; }

        public virtual DbSet<Post> Posts { get; set; }
        public virtual DbSet<Comment> Comments { get; set; }
        public virtual DbSet<Topic> Topics { get; set; }

        public virtual DbSet<AttendeeInfo> AttendeeInfos { get; set; }

        public virtual DbSet<SocialSummary> SocialSummaries { get; set; }

        public virtual DbSet<Reaction> Reactions { get; set; }

        public virtual DbSet<PostReport> PostReports { get; set; }
        #endregion

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.AddView();
            modelBuilder.AddIndex();
            modelBuilder.Seed();
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            saveChanges();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            saveChanges();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void saveChanges()
        {
            this.ChangeTracker.DetectChanges();
            var entities = ChangeTracker.Entries().Where(x => x.Entity is BaseEntity && (x.State == EntityState.Added || x.State == EntityState.Modified));

            foreach (var entity in entities)
            {
                if (entity.State == EntityState.Added)
                {
                    if (Environment.GetEnvironmentVariable(EnvironmentVariableConsts.ASPNETCORE_ENVIRONMENT) != EnvironmentVariableConsts.Testing)
                        ((BaseEntity)entity.Entity).CreatedDate = DateTime.UtcNow;

                    ((BaseEntity)entity.Entity).UpdatedDate = DateTime.UtcNow;
                }

                if (entity.State == EntityState.Modified)
                {
                    ((BaseEntity)entity.Entity).UpdatedDate = DateTime.UtcNow;
                    entity.Property(nameof(BaseEntity.CreatedDate)).IsModified = false;
                    entity.Property(nameof(BaseEntity.ReferenceId)).IsModified = false;
                }
            }



            entities = ChangeTracker.Entries().Where(x => x.Entity is IBaseAudit && (x.State == EntityState.Added || x.State == EntityState.Modified));
            foreach (var entity in entities)
            {
                if (entity.State == EntityState.Modified)
                {
                    entity.Property(nameof(IBaseAudit.CreatedById)).IsModified = false;
                }
            }

            entities = ChangeTracker.Entries().Where(x => x.Entity is IConcurrency && (x.State == EntityState.Added || x.State == EntityState.Modified));

            foreach (var entity in entities)
            {
                if (entity.State == EntityState.Modified)
                {
                    var timestamp = entity.Property(nameof(IConcurrency.Timestamp));
                    timestamp.OriginalValue = timestamp.CurrentValue;
                }
            }
        }


        public override void Dispose()
        {
            base.Dispose();
        }

        public override ValueTask DisposeAsync()
        {
            return base.DisposeAsync();
        }
    }
}
