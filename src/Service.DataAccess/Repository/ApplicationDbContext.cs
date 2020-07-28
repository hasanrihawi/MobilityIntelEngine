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
           : base(options) { }

        public virtual DbSet<Brand> Brands { get; set; }

        public virtual DbSet<AttributeName> AttributeNames { get; set; }

        public virtual DbSet<AttributeValue> AttributeValues { get; set; }

        public virtual DbSet<Category> Categories { get; set; }

        public virtual DbSet<CategoryAttribute> CategoryAttributes { get; set; }

        public virtual DbSet<Product> Products { get; set; }

        public virtual DbSet<Edition> Editions { get; set; }
        public virtual DbSet<Specification> Specifications { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Seed();
        }


        //public virtual DbSet<Category> Categories { get; set; }
    }
}
