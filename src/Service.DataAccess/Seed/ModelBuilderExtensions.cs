using com.Shared.Core.Consts.Attributes;
using Microsoft.EntityFrameworkCore;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Service.DataAccess.Seed
{
    public static class ModelBuilderExtensions
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Business>().HasData(SeedData.Businesses);
            modelBuilder.Entity<User>().HasData(SeedData.Users);
            modelBuilder.Entity<Brand>().HasData(SeedData.Brands);
            modelBuilder.Entity<AttributeName>().HasData(SeedData.AttributeNames);
            modelBuilder.Entity<AttributeValue>().HasData(SeedData.AttributeValues);
            modelBuilder.Entity<Category>().HasData(SeedData.Categories);
            modelBuilder.Entity<CategoryAttribute>().HasData(SeedData.CategoryAttributes);
        }


        public static void AddinIndex(this ModelBuilder modelBuilder)
        {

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
            modelBuilder.Entity<RowPrice>().HasAlternateKey(c => c.ReferenceId);

            modelBuilder.Entity<LinkActivity>().HasAlternateKey(c => c.ReferenceId);


            modelBuilder.Entity<BrandDaily>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<EditionDaily>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<EditionHourly>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<EditionMonthly>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<SpecificationDaily>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<SpecificationHourly>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<SpecificationMonthly>().HasAlternateKey(c => c.ReferenceId);

            modelBuilder.Entity<Business>().HasAlternateKey(c => c.ReferenceId);

            modelBuilder.Entity<Business>().HasAlternateKey(c => c.ReferenceId);

            modelBuilder.Entity<User>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<User>().HasAlternateKey(c => c.ExternalReferenceId);

            modelBuilder.Entity<Wishlist>().HasAlternateKey(c => c.ReferenceId);

            ///Manay-to-manay
            modelBuilder.Entity<WishlistEditions>().HasKey(t => new { t.WishlistId, t.EditionId});

        }
    }
}
