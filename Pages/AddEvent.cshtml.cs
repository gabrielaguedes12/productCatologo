using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProductCatalog.Models;

namespace productCatologo.Pages
{
    public class AddEventModel : PageModel
    {
        [BindProperty]
        public Event NewEvent { get; set; }

        public bool Submitted { get; set; }

        public void OnPost()
        {
            Submitted = true;
            Console.WriteLine($"Evento criado: {NewEvent.Title}");
        }
    }
}