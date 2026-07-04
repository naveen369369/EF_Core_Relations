using Crud_Using_EF_Core.Data;
using Crud_Using_EF_Core.Data.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Crud_Using_EF_Core.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private  ApplicationDBContext _dbContext { get; set; }
        public StudentController(ApplicationDBContext db)
        { 
            _dbContext = db;
        }

        [HttpPost]
        public IActionResult GetSudentDetails(StudentDetails student)
        {
            _dbContext.StudentDetails.Add(student);
            _dbContext.SaveChanges();

            return Ok(student);
        }
    }
}
