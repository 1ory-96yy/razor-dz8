using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication8.Models;

namespace WebApplication8.Pages
{
    public class ProductAddModel : PageModel
    {
        [BindProperty]
        public Product Product { get; set; }
        public bool Success { get; set; }

        public void OnGet()
        {
            Success = false;
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                Success = false;
                return Page();
            }
            Success = true;
            ModelState.Clear();
            return Page();
        }
    }
}
