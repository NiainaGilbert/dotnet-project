using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Douane.Models;

namespace Douane.Data
{
    public class DouaneContext : DbContext
    {
        public DouaneContext (DbContextOptions<DouaneContext> options)
            : base(options)
        {
        }

        public DbSet<Douane.Models.Employees> Employees { get; set; } = default!;
        public DbSet<Douane.Models.Roles> Roles { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Roles>().HasData(
                new Roles { Id = 1, Name = "Admin" },
                new Roles { Id = 2, Name = "User" });
        }

    }
}