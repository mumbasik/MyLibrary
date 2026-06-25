using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyLibrary.Models;

namespace MyLibrary.Pages.Books
{
    public class DetailsModel : PageModel
    {
        public Book CurrentBook { get; set; }

        public IActionResult OnGet(int id)
        {
            CurrentBook = BookRepository.books.FirstOrDefault(b => b.Id == id);

            if (CurrentBook == null)
            {
                return RedirectToPage("/Books/Index");
            }

            return Page();
        }
    }
}