using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace SchoolCRUD.Models
{
    public class Subject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Subject name is required")]
        [StringLength(100)]
        [Display(Name = "Subject Name")]
        public string Name { get; set; }

        // Many-to-many
        public ICollection<StudentSubject>? StudentSubjects { get; set; }
    }
}
