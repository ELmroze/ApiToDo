using System.ComponentModel.DataAnnotations;

namespace ApiToDo.Models
{
    public class ToDoDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
    }
}
