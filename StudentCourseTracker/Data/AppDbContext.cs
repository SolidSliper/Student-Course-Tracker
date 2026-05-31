using Microsoft.EntityFrameworkCore;
using StudentCourseTracker.Models;

namespace StudentCourseTracker.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Course> Courses => Set<Course>();
}