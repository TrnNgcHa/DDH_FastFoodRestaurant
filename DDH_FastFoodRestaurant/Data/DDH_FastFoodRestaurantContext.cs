using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DDH_FastFoodRestaurant.Models;

namespace DDH_FastFoodRestaurant.Data
{
    public class DDH_FastFoodRestaurantContext : DbContext
    {
        public DDH_FastFoodRestaurantContext (DbContextOptions<DDH_FastFoodRestaurantContext> options)
            : base(options)
        {
        }

        public DbSet<DDH_FastFoodRestaurant.Models.Food> Food { get; set; } = default!;
    }
}
