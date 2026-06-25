using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyLibrary.Models;

namespace MyLibrary.Pages
{
    public class IndexModel : PageModel
    {
        public int totalBooks { get; set; }

        public void OnGet()
        {
            totalBooks = BookRepository.books.Count;
        }
    }
}
