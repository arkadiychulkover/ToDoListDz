using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using ToDoListDz.Data;
using ToDoListDz.Models;

namespace ToDoListDz.Pages.ToDo
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly ToDoListDzContext _con;

        public EditModel(ToDoListDzContext con)
        {
            _con = con;
        }

        [BindProperty]
        public ToDoListDz.Models.ToDo Todo { get; set; }

        // Проверка, что пользователь авторизован и возвращаем int UserId
        private bool TryGetUserId(out int userId)
        {
            userId = 0;
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claim, out userId);
        }

        public IActionResult OnGet(int id)
        {
            Console.WriteLine("=== OnGet started ===");

            if (!TryGetUserId(out int userId))
            {
                Console.WriteLine("User not logged in");
                return RedirectToPage("/User/Login");
            }
            Console.WriteLine($"UserId found: {userId}");

            Todo = _con.ToDos.FirstOrDefault(t => t.Id == id && t.UserId == userId);
            if (Todo == null)
            {
                Console.WriteLine($"ToDo {id} not found for user {userId}");
                return NotFound();
            }

            Console.WriteLine($"ToDo {Todo.Id} loaded for editing");
            Console.WriteLine("=== OnGet finished ===");
            return Page();
        }

        public IActionResult OnPost()
        {
            if (!TryGetUserId(out int userId))
            {
                return RedirectToPage("/User/Login");
            }

            var existing = _con.ToDos.FirstOrDefault(t => t.Id == Todo.Id && t.UserId == userId);
            if (existing == null)
            {
                return NotFound();
            }


            existing.Name = Todo.Name;
            existing.Content = Todo.Content;
            existing.IsComplete = Todo.IsComplete;


            _con.SaveChanges();

            return RedirectToPage("/Index");
        }
    }
}