using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorMySqlApp.Models;
using RazorMySqlApp.Data;
using System.Diagnostics;
using System.Dynamic;

namespace RazorMySqlApp.Pages.Personas.Edit
{
    public class EditModel : PageModel
    {
        // Crear campos del formulario
        [BindProperty]
        public Persona Persona { get; set; } = new ();

        // -------------------------------
        // crear estancia de la base de datos
        private readonly AppDbContext _context;

        //---------------------------------  
        // Constructor
        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        // -------------------------------
        // Metodo para editar una persona
        public async Task<IActionResult> OnPostEdit()
        {
            Console.WriteLine("Persona a editar: " + Persona.Nombre + " " + Persona.Edad + " " + Persona.idPersonas);

            if (!ModelState.IsValid)
            {
                return Page();
            }
            _context.Attach(Persona).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            await _context.SaveChangesAsync();

            ModelState.Clear();

            return RedirectToPage("../../Index", new { });
        }

        // -------------------------------
        // Metodo para obtener una persona por su ID
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Persona = await _context.Personas.FindAsync(id);
            if (Persona == null)
            {
                Debug.WriteLine("No se encontró la persona con ID: " + id);
                return NotFound();
            }
            Console.WriteLine("Persona a editar: " + Persona.Nombre + " " + Persona.Edad + " " + Persona.idPersonas);
            return Page();
        }
    }
}
