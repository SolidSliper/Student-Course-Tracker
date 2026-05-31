using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentCourseTracker.Data;
using StudentCourseTracker.Models;

namespace StudentCourseTracker.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await db.Courses.ToListAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var c = await db.Courses.FindAsync(id);
        return c == null ? NotFound() : Ok(c);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Course course)
    {
        db.Courses.Add(course);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = course.Id }, course);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Course updated)
    {
        var c = await db.Courses.FindAsync(id);
        if (c == null) return NotFound();
        c.Name = updated.Name;
        c.Teacher = updated.Teacher;
        c.Credits = updated.Credits;
        c.Grade = updated.Grade;
        await db.SaveChangesAsync();
        return Ok(c);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await db.Courses.FindAsync(id);
        if (c == null) return NotFound();
        db.Courses.Remove(c);
        await db.SaveChangesAsync();
        return NoContent();
    }
}