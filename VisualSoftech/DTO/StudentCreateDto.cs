using System.ComponentModel.DataAnnotations;

namespace VisualSoftech.DTO
{
    public class StudentCreateDto
    {


        [Required]
        public string Name { get; set; }

        [Required]
        public int Age { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string StateName { get; set; }

        [Required]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Invalid phone number")]
        public string Phone { get; set; }

        public List<string> Subjects { get; set; } = new List<string>();

        public IFormFile? Photo { get; set; }
    }
}

