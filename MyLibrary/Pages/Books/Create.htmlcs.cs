using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyLibrary.Models;

namespace MyLibrary.Pages.Books
{
    public class CreateModel : PageModel
    {
       
        [BindProperty]
        public Book NewBook { get; set; } = new();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
           
            if (!ModelState.IsValid)
            {
                return Page();
            }

            int nextId = BookRepository.books.Any() ? BookRepository.books.Max(b => b.Id) + 1 : 1;
            NewBook.Id = nextId;

           
            BookRepository.books.Add(NewBook);

           
            return RedirectToPage("/Books/Index");
        }
    }
}