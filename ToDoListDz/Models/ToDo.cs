using System.ComponentModel.DataAnnotations;

namespace ToDoListDz.Models
{
    public class ToDo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название обязательно")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Описание обязательно")]
        public string Content { get; set; }

        public bool IsComplete { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }
    }
}