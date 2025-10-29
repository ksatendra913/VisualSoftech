using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VisualSoftech.DTO;
using VisualSoftech.Models;

namespace VisualSoftech.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public StudentsController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _db.StudentMasters.Include(s => s.Subjects).ToListAsync();

            var result = students.Select(s => new
            {
                s.Id,
                s.Name,
                s.Age,
                s.Address,
                s.StateName,
                s.Phone,
                PhotoUrl = string.IsNullOrEmpty(s.PhotoPath) ? null : $"/{s.PhotoPath.Replace("\\", "/")}",
                Subjects = s.Subjects.Select(x => x.SubjectName)
            });

            return Ok(result);
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _db.StudentMasters
                .Include(s => s.Subjects)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound();

            return Ok(new
            {
                student.Id,
                student.Name,
                student.Age,
                student.Address,
                student.StateName,
                student.Phone,
                PhotoUrl = string.IsNullOrEmpty(student.PhotoPath) ? null : $"/{student.PhotoPath.Replace("\\", "/")}",
                Subjects = student.Subjects.Select(x => x.SubjectName)
            });
        }

     
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] StudentCreateDto dto)
        {
            if (string.IsNullOrEmpty(dto.Name))
                return BadRequest(new { message = "Name is required" });

            var student = new StudentMaster
            {
                Name = dto.Name,
                Age = dto.Age,
                Address = dto.Address,
                StateName = dto.StateName,
                Phone = dto.Phone,
                CreatedOn = DateTime.UtcNow
            };

            if (dto.Photo != null)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploads))
                    Directory.CreateDirectory(uploads);

                var fileName = Guid.NewGuid() + Path.GetExtension(dto.Photo.FileName);
                var filePath = Path.Combine(uploads, fileName);

                using (var fs = new FileStream(filePath, FileMode.Create))
                {
                    await dto.Photo.CopyToAsync(fs);
                }

                student.PhotoPath = Path.Combine("uploads", fileName);
            }

            _db.StudentMasters.Add(student);
            await _db.SaveChangesAsync();

            if (dto.Subjects != null)
            {
                foreach (var sub in dto.Subjects)
                {
                    _db.StudentDetails.Add(new StudentDetail
                    {
                        StudentId = student.Id,
                        SubjectName = sub
                    });
                }
                await _db.SaveChangesAsync();
            }

            return Ok(new { message = "Student created successfully" });
        }



        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] StudentCreateDto dto)
        {
            var student = await _db.StudentMasters.Include(s => s.Subjects).FirstOrDefaultAsync(s => s.Id == id);
            if (student == null)
                return NotFound();

            student.Name = dto.Name;
            student.Age = dto.Age;
            student.Address = dto.Address;
            student.StateName = dto.StateName;
            student.Phone = dto.Phone;

            if (dto.Photo != null)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploads))
                    Directory.CreateDirectory(uploads);

                var fileName = Guid.NewGuid() + Path.GetExtension(dto.Photo.FileName);
                var filePath = Path.Combine(uploads, fileName);

                using (var fs = new FileStream(filePath, FileMode.Create))
                {
                    await dto.Photo.CopyToAsync(fs);
                }

                student.PhotoPath = Path.Combine("uploads", fileName);
            }

            _db.StudentDetails.RemoveRange(student.Subjects);
            await _db.SaveChangesAsync();

            if (dto.Subjects != null)
            {
                foreach (var sub in dto.Subjects)
                {
                    _db.StudentDetails.Add(new StudentDetail
                    {
                        StudentId = student.Id,
                        SubjectName = sub
                    });

                }
            }

            await _db.SaveChangesAsync();
            return Ok(new { message = "Student updated successfully" });
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _db.StudentMasters.FindAsync(id);
            if (student == null)
                return NotFound();

            _db.StudentMasters.Remove(student);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Student deleted successfully" });
        }
    }
}

    

