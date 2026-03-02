using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cabral_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        StudentServices ss = new StudentServices();

        [HttpPost]
        public bool AddStudent(ss student)
        {
            return ss.AddStudent(student);
        }
    }
}
