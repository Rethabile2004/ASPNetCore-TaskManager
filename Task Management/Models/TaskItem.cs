//
//  Rethabile Eric Siase
//  Github: https://github.com/Rethabile2004
//

using System.ComponentModel.DataAnnotations;

namespace Task_Management.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Title is required")]
        [StringLength(100,ErrorMessage ="Title must be under 100 characters")]
        public string Title { get; set; }
        public bool IsCompleted { get; set; }

    }
}


