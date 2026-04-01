using Microsoft.AspNetCore.Mvc;
using api.Models;
using api.Services;

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class markscontroller : ControllerBase
    {
        private readonly markservice _markservice;

        public markscontroller(markservice markservice)
        {
            _markservice = markservice;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var marks = _markservice.GetAllMarks();
            return Ok(marks);
        }

        [HttpGet("{id}")]
        public IActionResult GetbyId(int id)
        {
            var marks = _markservice.Getmarksbyid(id);

            if (marks == null)
            {
                return NotFound(new { message = "marks not found" });
            }

            return Ok(marks);
        }

        [HttpPost]
        public IActionResult Create(student marks)
        {
            if (!ModelState.IsValid) //data validation hariyata wada karanne controller eken check karoth witharai
            {
                return BadRequest(ModelState);
            }

            var newmarks = _markservice.Addmarks(marks);
            return Ok(newmarks);
        }
    }
}