using System.ComponentModel.DataAnnotations;

namespace ToDoListDz.ViewModels
{
    public class UserViewModel
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
