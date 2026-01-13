using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace SchoolCRUD.Models
{
    public class Class
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Class name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please select a school")]
        public int SchoolId { get; set; }

        [ForeignKey("SchoolId")]
        public School? School { get; set; }

        // Add this inverse navigation property
        public ICollection<Student>? Students { get; set; }
    }
}