using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorMySqlApp.Models;
using RazorMySqlApp.Data;

namespace RazorMySqlApp.Pages.Personas.Create
{
    public class CreateModel : PageModel
    {
        // Crear variables
        [BindProperty]
        public Persona Persona { get; set; } = new ();
        private readonly AppDbContext _context;
// -------------------------------------------------
        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnPostCreate()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Personas.Add(Persona);
            await _context.SaveChangesAsync();

            ModelState.Clear();

            return RedirectToPage("../../Index", new { });
        }

        public void OnGet()
        {
        }
    }
}
