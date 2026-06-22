using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using sample23.Models;

namespace sample23.Data
{
    public class Sample23DbContext : DbContext
    {
        public Sample23DbContext()
        {

        }
        public Sample23DbContext(DbContextOptions<Sample23DbContext> options) : base(options)
        {

        }
        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Item> Items => Set<Item>();
        public DbSet<Order> Orders => Set<Order>();
    }
}