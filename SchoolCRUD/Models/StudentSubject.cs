using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolCRUD.Models
{
    public class StudentSubject
    {
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;  // EF Core requires non-nullable reference

        public int SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;
    }
}
