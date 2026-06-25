using Microsoft.AspNetCore.Mvc.RazorPages;
using MyLibrary.Models;


namespace MyLibrary.Pages.Books

{
    public class IndexModel : PageModel
    {
        public List<Book> Books { get; set; } = new List<Book>();
        public void OnGet()
        {
            Books = BookRepository.books;
        }
    }
}
