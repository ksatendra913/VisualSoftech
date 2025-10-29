using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VisualSoftech.Models
{
    public class StudentDetail
    {

        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Student")]
        public int StudentId { get; set; }

        [Required]
        [StringLength(200)]
        public string SubjectName { get; set; }

        public StudentMaster Student { get; set; }
    }
}
    

