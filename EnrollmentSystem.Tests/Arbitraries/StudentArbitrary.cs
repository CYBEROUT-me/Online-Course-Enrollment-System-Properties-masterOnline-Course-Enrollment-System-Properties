using FsCheck;
using Online_Course_Enrollment_System_Properties.Domain;

namespace Online_Course_Enrollment_System_Properties.Tests.Arbitraries
{
    /// <summary>
    /// Generator for valid Student instances
    /// </summary>
    public static class StudentArbitrary
    {
        public static Arbitrary<Student> Generate()
        {
            // Generate non-empty, non-whitespace student IDs
            var studentIdGen = from id in Arb.Default.NonEmptyString().Generator
                               where !string.IsNullOrWhiteSpace(id.Get)
                               select id.Get;

            // Map generated ID to Student object
            var studentGen = from id in studentIdGen
                            select new Student(id);

            return Arb.From(studentGen);
        }
    }
}
