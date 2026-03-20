using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using ToDoListDz.Data;
using ToDoListDz.ViewModels;

namespace ToDoListDz.Pages.User
{
    public class LoginModel : PageModel
    {
        private readonly ToDoListDzContext _con;

        public LoginModel(ToDoListDzContext con)
        {
            _con = con;
        }

        [BindProperty]
        public UserViewModel user { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            var dbUser = _con.Users
                .FirstOrDefault(u => u.Name == user.Name && u.Password == user.Password);

            if (dbUser == null)
                return RedirectToPage("/User/Register");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, dbUser.Id.ToString()),
                new Claim(ClaimTypes.Name, dbUser.Name)
            };

            var identity = new ClaimsIdentity(claims, "Cookies");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("Cookies", principal);

            return RedirectToPage("/Index");
        }
    }
}