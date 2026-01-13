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
    public class DetailsModel : PageModel
    {
        private readonly DDH_FastFoodRestaurant.Data.DDH_FastFoodRestaurantContext _context;

        public DetailsModel(DDH_FastFoodRestaurant.Data.DDH_FastFoodRestaurantContext context)
        {
            _context = context;
        }

        public Food Food { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var food = await _context.Food.FirstOrDefaultAsync(m => m.Id == id);
            if (food == null)
            {
                return NotFound();
            }
            else
            {
                Food = food;
            }
            return Page();
        }
    }
}
