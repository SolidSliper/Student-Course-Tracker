using StudentCourseTracker.Models;

namespace StudentCourseTracker.Tests
{
    public class CourseTests
    {
        [Fact]
        public void Course_ShouldHaveCorrectName()
        {
            var course = new Course { Name = "Math", Credits = 4 };
            Assert.Equal("Math", course.Name);
            Assert.Equal(4, course.Credits);
        }

        [Fact]
        public void Course_GradeShouldBeNullByDefault()
        {
            var course = new Course();
            Assert.Null(course.Grade);
        }
    }
}