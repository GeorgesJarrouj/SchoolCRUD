using System.ComponentModel.DataAnnotations;

namespace SchoolCRUD.Models
{
    public class School
    {
        [Key]
        public int Id { get; set; }
        [Required]  
        public string Name { get; set; }

        public ICollection<Class> Classes { get; set; } = new List<Class>();
    }
    
}
