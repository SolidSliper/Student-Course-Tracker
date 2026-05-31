using Microsoft.AspNetCore.Mvc;
using StudentCourseTracker.Models;

namespace StudentCourseTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private static List<Course> _courses = new();
        private static int _nextId = 1;

        [HttpGet]
        public IActionResult GetAll() => Ok(_courses);

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var c = _courses.FirstOrDefault(x => x.Id == id);
            return c == null ? NotFound() : Ok(c);
        }

        [HttpPost]
        public IActionResult Create(Course course)
        {
            course.Id = _nextId++;
            _courses.Add(course);
            return CreatedAtAction(nameof(Get), new { id = course.Id }, course);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Course updated)
        {
            var c = _courses.FirstOrDefault(x => x.Id == id);
            if (c == null) return NotFound();
            c.Name = updated.Name;
            c.Teacher = updated.Teacher;
            c.Credits = updated.Credits;
            c.Grade = updated.Grade;
            return Ok(c);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var c = _courses.FirstOrDefault(x => x.Id == id);
            if (c == null) return NotFound();
            _courses.Remove(c);
            return NoContent();
        }
    }
}