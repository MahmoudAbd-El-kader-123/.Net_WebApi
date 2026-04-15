using Day1.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

namespace Day1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        public ITIContext Db { get; }
        public CourseController(ITIContext db)
        {
            Db = db;
        }
        [HttpGet]
        public ActionResult Get()
        {
            if (Db.SD_courses.ToList() == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(Db.SD_courses.ToList());
            }

        }
        [HttpGet("{id}")]
        public ActionResult GetByid(int id)
        {
            SD_course sD = Db.SD_courses.Find(id);
            if (sD == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(sD);
            }

        }
        [HttpGet("getbyname/{name}")]
        public ActionResult GetByname(string name)
        {
            SD_course sD = Db.SD_courses.Where(n => n.Crs_name == name).FirstOrDefault();
            if (sD == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(sD);
            }
        }
        [HttpPost]
        public ActionResult Add(SD_course sD)
        {
            if (sD == null)

                return BadRequest();
            if (ModelState.IsValid)
            {
                Db.SD_courses.Add(sD);
                Db.SaveChanges();
                return CreatedAtAction("GetByid", new { id = sD.ID }, sD);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPut("{id}")]
        public ActionResult Update(SD_course sD_, int id)
        {
            if (sD_ == null) BadRequest();
            if (sD_.ID != id) BadRequest();
            if (ModelState.IsValid)
            {
                Db.Entry(sD_).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                Db.SaveChanges();
                return NoContent();
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpDelete("{id}")]
        public ActionResult Delete(int id) 
        {
            SD_course sD = Db.SD_courses.Find(id);
            if (sD == null)
            {
               return NotFound();
            }
            else {
                
                Db.SD_courses.Remove(sD);
                Db.SaveChanges();
                return Ok(sD);
            }

        }
    }
}
