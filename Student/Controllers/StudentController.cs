
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using Student.Model;

 

namespace Student.Controllers
{
    [ApiController]
    [Route("Api/[Controller]")]
     
    public class StudentController : ControllerBase
    { 
        private readonly AppDbContext _context;


        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Addtudent(Student.Model.Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return Ok(student);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> editdetails(Student.Model.Student student,int id)
        {
            var data = await _context.Students.FindAsync(id);
            data.Age = student.Age;
            data.Name = student.Name;
            data.Phone = student.Phone;
            data.Email = student.Email;

            await _context.SaveChangesAsync();

            return Ok(data);
        }


        [HttpGet]
        [Route("getdetails/{id}")]
        public async Task<IActionResult> getdetails(Student.Model.Student st,string id)
        {


              var data1 = await _context.Students.FindAsync(id);//get by id

             var data2 = await _context.Students.FirstOrDefaultAsync(s => s.Name == id);//get by name

            var data = await _context.Students.ToListAsync();//get all details

            return Ok(data);
        }


        [HttpDelete]
        [Route("delete/{Id}")]
        public async Task<IActionResult> delete(Student.Model.Student st,int id)
        {

            var dara = await _context.Students.FindAsync(id);

            _context.Students.Remove(dara);

            _context.SaveChangesAsync();

            return Ok("deleted successfully"); ;

        }
        [HttpPost]
        [Route("upload")]
        public async Task<IActionResult> upload(IFormFile file)
        {

            if (file.Length ==0&& file==null)
            {
                return BadRequest("enter the file");
            }

            var FileName = file.FileName;

            var path = "D:\\Deepa\\files";

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            string filePath = Path.Combine(path, FileName);


            using (var stream=new FileStream(filePath, FileMode.Create))
            { 
                await file.CopyToAsync(stream);
            }

            return Ok(new
            {
                message = "File uploaded successfully",
                fileName = FileName
            });
        }




     }
}
