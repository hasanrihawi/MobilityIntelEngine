using com.Shared.Core.Consts.Attributes;
using Microsoft.EntityFrameworkCore;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Seed
{
    public static class ModelBuilderExtensions
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Brand>().HasData(SeedData.Brands);
            modelBuilder.Entity<AttributeName>().HasData(SeedData.AttributeNames);
            modelBuilder.Entity<AttributeValue>().HasData(SeedData.AttributeValues);
            modelBuilder.Entity<Category>().HasData(SeedData.Categories);
            modelBuilder.Entity<CategoryAttribute>().HasData(SeedData.CategoryAttributes);
        }
    }
}
