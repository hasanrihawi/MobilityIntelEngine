using com.Shared.Core;
using com.Shared.Core.Consts.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Service.DataAccess.Model;
using Service.DataAccess.Seed;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Service.DataAccess.Repository
{
    public class ApplicationDbContext : DbContext
    {
        private readonly ICurrentRequestData currentRequestData;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
           : base(options)
        {
            //_context = context;

        }

   //     public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ICurrentRequestData currentRequestData)
   //: base(options)
   //     {
   //         this.currentRequestData = currentRequestData;

   //     }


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
        public virtual DbSet<RowPrice> RowPrices { get; set; }
        public virtual DbSet<LinkActivity> LinkActivities { get; set; }

        public virtual DbSet<BrandDaily> BrandDaily { get; set; }
        public virtual DbSet<EditionDaily> EditionDaily { get; set; }
        public virtual DbSet<EditionHourly> EditionHourly { get; set; }
        public virtual DbSet<EditionMonthly> EditionMonthly { get; set; }
        public virtual DbSet<SpecificationDaily> SpecificationDaily { get; set; }
        public virtual DbSet<SpecificationHourly> SpecificationHourly { get; set; }
        public virtual DbSet<SpecificationMonthly> SpecificationMonthly { get; set; }

        public virtual DbSet<Business> Businesses { get; set; }

        public virtual DbSet<User> Users { get; set; } 
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.AddinIndex();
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
            var entities = ChangeTracker.Entries().Where(x => x.Entity is BaseModel && (x.State == EntityState.Added || x.State == EntityState.Modified));
            //var username = _context.HttpContext.User?.Identity?.Name;

            foreach (var entity in entities)
            {
                if (entity.State == EntityState.Added)
                {
                    ((BaseModel)entity.Entity).CreateDate = DateTime.UtcNow;
                    //((BaseModel)entity.Entity).UserCreated = currentUsername;
                }

                if (entity.State == EntityState.Modified)
                {
                    ((BaseModel)entity.Entity).UpdateDate = DateTime.UtcNow;
                    entity.Property(nameof(BaseModel.CreateDate)).IsModified = false;
                    //((BaseModel)entity.Entity).UserModified = currentUsername;
                }
            }



            entities = ChangeTracker.Entries().Where(x => x.Entity is IBaseAudit && (x.State == EntityState.Added || x.State == EntityState.Modified));

            //foreach (var entity in entities)
            //{
            //    if (entity.State == EntityState.Added)
            //    {
            //        ((IBaseAudit)entity.Entity).CreatedById = 1;

            //    }

            //    if (entity.State == EntityState.Modified)
            //    {
            //        ((IBaseAudit)entity.Entity).UpdateDate = DateTime.UtcNow;

            //    }
            //}
        }

    }
}
