using System.ComponentModel.DataAnnotations;

namespace VisualSoftech.Models
{
    public class StudentMaster
    {


        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        [Required]
        public int Age { get; set; }

        [StringLength(500)]
        public string Address { get; set; }

        [Required]
        public string StateName { get; set; }


        [Required]
        [StringLength(15)]
        public string Phone { get; set; }

        [StringLength(500)]
        public string PhotoPath { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public ICollection<StudentDetail> Subjects { get; set; }
    }
}
    

