using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesTutor.Data;
using RazorPagesTutor.Models;

namespace RazorPagesTutor.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationContext _context;

        public List<Note> Notes { get; set; } = new();

        [BindProperty]
        public Note Note { get; set; } = new();

        public IndexModel(ApplicationContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
            Notes = _context.Notes.ToList();
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            if (!ModelState.IsValid)
            {
                Notes = _context.Notes.ToList();
                return Page();
            }

            Note.CreateDate = DateTime.Now;
            Note.IsReady = false;

            _context.Notes.Add(Note);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public IActionResult OnGetEdit(int id)
        {
            return RedirectToPage("/Edit", new { id });
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var note = await _context.Notes.FindAsync(id);

            if (note != null)
            {
                _context.Notes.Remove(note);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostReadyAsync(int id)
        {
            var note = await _context.Notes.FindAsync(id);

            if (note != null)
            {
                note.IsReady = true;
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUnReadyAsync(int id)
        {
            var note = await _context.Notes.FindAsync(id);

            if (note != null)
            {
                note.IsReady = false;
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}