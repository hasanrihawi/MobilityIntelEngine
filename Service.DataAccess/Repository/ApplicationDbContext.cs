using Microsoft.EntityFrameworkCore;
using Service.DataAccess.Model;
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

        //public virtual DbSet<Category> Categories { get; set; }
    }
}
