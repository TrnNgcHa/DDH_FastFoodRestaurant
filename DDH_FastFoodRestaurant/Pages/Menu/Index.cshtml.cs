using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DDH_FastFoodRestaurant.Data;
using DDH_FastFoodRestaurant.Models;

namespace DDH_FastFoodRestaurant.Pages.Menu
{
    public class IndexModel : PageModel
    {
        private readonly DDH_FastFoodRestaurant.Data.DDH_FastFoodRestaurantContext _context;

        public IndexModel(DDH_FastFoodRestaurant.Data.DDH_FastFoodRestaurantContext context)
        {
            _context = context;
        }

        public IList<Food> Food { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Food = await _context.Food.ToListAsync();
        }
    }
}
