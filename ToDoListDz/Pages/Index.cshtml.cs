using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using ToDoListDz.Data;
using ToDoListDz.Models;

namespace ToDoListDz.Pages
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ToDoListDzContext _con;

        public IndexModel(ToDoListDzContext con)
        {
            _con = con;
        }

        public List<ToDoListDz.Models.ToDo> ToDos { get; set; }

        public IActionResult OnGet()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return RedirectToPage("/User/Login");

            int id = int.Parse(userId);

            ToDos = _con.ToDos
                .Where(t => t.UserId == id)
                .ToList();

            return Page();
        }

        public IActionResult OnPostToggle(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return RedirectToPage("/User/Login");

            var todo = _con.ToDos
                .FirstOrDefault(t => t.Id == id && t.UserId == int.Parse(userId));

            if (todo == null)
                return NotFound();

            todo.IsComplete = !todo.IsComplete;

            _con.SaveChanges();

            return RedirectToPage();
        }

        public IActionResult OnPostDelete(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return RedirectToPage("/User/Login");

            var todo = _con.ToDos
                .FirstOrDefault(t => t.Id == id && t.UserId == int.Parse(userId));

            if (todo == null)
                return NotFound();

            _con.ToDos.Remove(todo);
            _con.SaveChanges();

            return RedirectToPage();
        }
    }
}