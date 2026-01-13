using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using DDH_FastFoodRestaurant.Data;
using DDH_FastFoodRestaurant.Models;

namespace DDH_FastFoodRestaurant.Pages.Menu
{
    public class CreateModel : PageModel
    {
        private readonly DDH_FastFoodRestaurant.Data.DDH_FastFoodRestaurantContext _context;

        public CreateModel(DDH_FastFoodRestaurant.Data.DDH_FastFoodRestaurantContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Food Food { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Food.Add(Food);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
