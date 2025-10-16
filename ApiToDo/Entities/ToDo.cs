using System.ComponentModel.DataAnnotations;
using System.Data;

namespace ApiToDo.Entities
{
    public class ToDo
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Title { get; set; } = string.Empty;
        [Required]
        [StringLength(200)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public DateTime ExpiryDate { get; set; }
        [Required]
        public int PercentComplete { get; set; }// 0 to 100
        [Required]
        public bool IsDone { get; set; }
        
        public ToDo(string title,string description, DateTime expirydate)//construktor
        {
            (Title, Description, ExpiryDate)= (title, description, expirydate);
            PercentComplete = 0;
            IsDone = false;
        }
        public ToDo() {}
    }
}
