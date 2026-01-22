using Microsoft.FSharp.Collections;
using System.Linq;
using FsCheck;
using Online_Course_Enrollment_System_Properties.Domain;

namespace Online_Course_Enrollment_System_Properties.Tests.Arbitraries
{
    /// <summary>
    /// Generator for valid Course instances
    /// </summary>
    public static class CourseArbitrary
    {
        public static Arbitrary<Course> Generate()
        {
            // Generate non-empty course IDs
            var courseIdGen = from id in Arb.Default.NonEmptyString().Generator
                             where !string.IsNullOrWhiteSpace(id.Get)
                             select id.Get;

            // Generate positive capacity (1 to 100)
            var capacityGen = Gen.Choose(1, 100);

            // Combine to create Course
            var courseGen = from id in courseIdGen
                           from capacity in capacityGen
                           select new Course(id, capacity);

            return Arb.From(courseGen);
        }

        /// <summary>
        /// Generate Course with some students already enrolled
        /// </summary>
        public static Arbitrary<Course> GenerateWithStudents()
        {
            var courseIdGen = from id in Arb.Default.NonEmptyString().Generator
                             where !string.IsNullOrWhiteSpace(id.Get)
                             select id.Get;

            var capacityGen = Gen.Choose(5, 50);
            var studentGen = StudentArbitrary.Generate().Generator;

            var courseWithStudentsGen = 
                from id in courseIdGen
                from capacity in capacityGen
                from studentCount in Gen.Choose(0, capacity - 1)
                from students in Gen.ListOf(studentCount, studentGen)
                select CreateCourseWithStudents(id, capacity, students.ToList());

            return Arb.From(courseWithStudentsGen);
        }

        private static Course CreateCourseWithStudents(string id, int capacity, List<Student> students)
        {
            var course = new Course(id, capacity);
            foreach (var student in students.Distinct())
            {
                course.Enroll(student);
            }
            return course;
        }
    }
}
