using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesTutor.Data;
using RazorPagesTutor.Models;

namespace RazorPagesTutor.Pages
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationContext _context;

        public CreateModel(ApplicationContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Note Note { get; set; } = new Note();

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Set creation date
            Note.CreateDate = DateTime.Now;

            // Add to database
            _context.Notes.Add(Note);
            await _context.SaveChangesAsync();

            // Redirect to home page
            return RedirectToPage("/Index");
        }
    }
}