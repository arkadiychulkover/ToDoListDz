using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using ToDoListDz.Data;
using ToDoListDz.ViewModels;

namespace ToDoListDz.Pages.ToDo
{
    [Authorize]
    public class CreateCardModel : PageModel
    {
        public ToDoListDzContext _con { get; set; }
        public ToDoListDz.Models.ToDo todo { get; set; }
        public CreateCardModel(ToDoListDzContext con)
        {
            _con = con;
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost(ToDoViewModel toDo) 
        {
            if (!ModelState.IsValid)
                return Page();

            int id = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var user = _con.Users.FirstOrDefault(u => u.Id == id);

            ToDoListDz.Models.ToDo todo = new() 
            {
                Name = toDo.Name,
                Content = toDo.Content,
                IsComplete = toDo.IsComplete,
                User = user,
                UserId = user.Id
            };

            _con.ToDos.Add(todo);
            _con.SaveChanges();

            return RedirectToPage("/Index");
        }
    }
}
