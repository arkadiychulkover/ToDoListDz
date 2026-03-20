using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ToDoListDz.Data;
using ToDoListDz.Models;
using ToDoListDz.ViewModels;

namespace ToDoListDz.Pages.User
{
    public class RegisterModel : PageModel
    {
        public ToDoListDzContext _con { get; set; }

        public RegisterModel(ToDoListDzContext con)
        {
            _con = con;
        }

        [BindProperty]
        public UserViewModel user { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            var newUser = new ToDoListDz.Models.User
            {
                Name = user.Name,
                Password = user.Password
            };

            _con.Users.Add(newUser);
            _con.SaveChanges();

            return RedirectToPage("/User/Login");
        }
    }
}