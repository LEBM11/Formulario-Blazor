using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorMySqlApp.Models;
using RazorMySqlApp.Data;

namespace RazorMySqlApp.Pages{

    public class IndexModel : PageModel
    {
        // Campos formulario

    // -------------------------------------------------  
        // Crear variables
        private readonly AppDbContext _context;

        public IList<Persona> Personas { get; set; } = new List<Persona>();

    // --------------------------------------------------
    // funciones

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnPostDelete(int id)
        {
            var persona = await _context.Personas.FindAsync(id);

            if (persona != null)
            {
                _context.Personas.Remove(persona);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }



        public async Task<IActionResult> OnGetAsync()
        {
            Personas = await _context.Personas.ToListAsync();
            return Page();
        }

    }
}
