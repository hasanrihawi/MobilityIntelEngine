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

            modelBuilder.Entity<Provider>().HasData(SeedData.Providers);
            modelBuilder.Entity<Product>().HasData(SeedData.Products);
            modelBuilder.Entity<Market>().HasData(SeedData.Markets);

            //modelBuilder.Entity<Edition>().OwnsOne(p => p.Attributes, od =>
            //{
            //    od.WithOwner(d => d.Edition);
            //    od.Navigation(d => d.Order).UsePropertyAccessMode(PropertyAccessMode.Property);
            //    od.OwnsOne(c => c.);
            //    od.OwnsOne(c => c.ShippingAddress);
            //});

            //modelBuilder.Entity<Edition>(entity =>
            //{
            //    entity.OwnsOne(x => x.Attributes);
            //    entity.OwnsOne(x => x.Specifications);

            //});

            //modelBuilder.Entity<Edition>().OwnsOne(c => c.Specifications);
            //modelBuilder.Entity<Edition>().OwnsOne(c => c.Attributes);
            modelBuilder.Entity<Edition>().HasData(SeedData.Editions);

            modelBuilder.Entity<EditionAttribute>().HasData(SeedData.EditionAttributes);
            modelBuilder.Entity<Specification>().HasData(SeedData.Specifications);
            modelBuilder.Entity<SpecificationAttribute>().HasData(SeedData.SpecificationAttributes);

            modelBuilder.Entity<Link>().HasData(SeedData.Links);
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

            modelBuilder.Entity<WatchList>().HasAlternateKey(c => c.ReferenceId);
            modelBuilder.Entity<WatchList>().HasIndex(c => c.UserId).IsUnique();

            modelBuilder.Entity<Market>().HasAlternateKey(c => c.Name);
            modelBuilder.Entity<Market>().HasAlternateKey(c => c.ReferenceId);

            ///Manay-to-manay
            modelBuilder.Entity<WatchListEditions>().HasKey(t => new { t.WatchListId, t.EditionId});

        }
    }
}
