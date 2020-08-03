using com.Shared.Core.Consts.Attributes;
using Microsoft.EntityFrameworkCore;
using Service.DataAccess.Model;
using Service.DataAccess.Seed;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Repository
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
           : base(options)
        {


        }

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
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.AddinIndex();
            modelBuilder.Seed();
        }


        //public virtual DbSet<Category> Categories { get; set; }
    }
}
