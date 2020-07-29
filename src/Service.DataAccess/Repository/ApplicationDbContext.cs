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
           : base(options) { 
        
            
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
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Brand>().HasIndex(c => c.Name).IsUnique();
            modelBuilder.Entity<Brand>().HasIndex(c => c.ReferenceId).IsUnique();

            modelBuilder.Entity<Product>().HasAlternateKey(c => c.Name);
            modelBuilder.Entity<Product>().HasAlternateKey(c => c.ReferenceId);

            modelBuilder.Entity<Category>().HasAlternateKey(c => c.Name);
            modelBuilder.Entity<Category>().HasAlternateKey(c => c.ReferenceId);

            modelBuilder.Entity<Provider>().HasAlternateKey(c => c.Name);
            modelBuilder.Entity<Provider>().HasAlternateKey(c => c.ReferenceId);

            modelBuilder.Entity<AttributeName>().HasAlternateKey(c => c.ReferenceId);
            
            
            modelBuilder.Entity<Edition>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<Specification>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<EditionAttribute>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<SpecificationAttribute>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<Link>().HasAlternateKey(c => c.ReferenceId);


            modelBuilder.Entity<AttributeValue>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<CategoryAttribute>().HasAlternateKey(c => c.ReferenceId);



            modelBuilder.Seed();
        }


        //public virtual DbSet<Category> Categories { get; set; }
    }
}
