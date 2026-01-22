using FsCheck;
using FsCheck.Xunit;
using Online_Course_Enrollment_System_Properties.Domain;
using Online_Course_Enrollment_System_Properties.Tests.Arbitraries;

namespace Online_Course_Enrollment_System_Properties.Tests.Properties
{
    /// <summary>
    /// Property-Based Tests for Online Course Enrollment System
    /// Total: 15 properties
    /// </summary>
    public class EnrollmentSystemProperties
    {
        #region Student Properties

        /// <summary>
        /// Property 1: Student ID is never null or whitespace
        /// </summary>
        [Property(Arbitrary = new[] { typeof(StudentArbitrary) })]
        public bool Student_IdIsNeverNullOrWhitespace(Student student)
        {
            return !string.IsNullOrWhiteSpace(student.Id);
        }

        /// <summary>
        /// Property 2: Creating student with invalid ID throws exception
        /// </summary>
        [Property]
        public bool Student_InvalidIdThrowsException(string invalidId)
        {
            if (string.IsNullOrWhiteSpace(invalidId))
            {
                try
                {
                    var student = new Student(invalidId);
                    return false; // Should have thrown
                }
                catch (ArgumentException)
                {
                    return true; // Expected exception
                }
            }
            return true; // Not testing this case
        }

        #endregion

        #region Course Basic Properties

        /// <summary>
        /// Property 3: Course ID is never null or whitespace
        /// </summary>
        [Property(Arbitrary = new[] { typeof(CourseArbitrary) })]
        public bool Course_IdIsNeverNullOrWhitespace(Course course)
        {
            return !string.IsNullOrWhiteSpace(course.Id);
        }

        /// <summary>
        /// Property 4: Course capacity is always positive
        /// </summary>
        [Property(Arbitrary = new[] { typeof(CourseArbitrary) })]
        public bool Course_CapacityIsAlwaysPositive(Course course)
        {
            return course.Capacity > 0;
        }

        /// <summary>
        /// Property 5: Student count never exceeds capacity (INVARIANT)
        /// </summary>
        [Property(Arbitrary = new[] { typeof(CourseArbitrary) })]
        public bool Course_StudentCountNeverExceedsCapacity(Course course)
        {
            return course.Students.Count <= course.Capacity;
        }

        #endregion

        #region Enrollment Properties

        /// <summary>
        /// Property 6: Successful enrollment adds student to the list
        /// </summary>
        [Property(Arbitrary = new[] { typeof(CourseArbitrary), typeof(StudentArbitrary) })]
        public bool Course_EnrollSucceeds_StudentIsAdded(Course course, Student student)
        {
            // Only test if course has space
            if (course.Students.Count >= course.Capacity)
                return true; // Skip this case

            var initialCount = course.Students.Count;
            var result = course.Enroll(student);

            if (result)
            {
                return course.Students.Contains(student) &&
                       course.Students.Count == initialCount + 1;
            }

            return true;
        }

        /// <summary>
        /// Property 7: Enrolling same student twice fails
        /// </summary>
        [Property(Arbitrary = new[] { typeof(CourseArbitrary), typeof(StudentArbitrary) })]
        public bool Course_EnrollFails_WhenStudentAlreadyEnrolled(Course course, Student student)
        {
            // Skip if course is full
            if (course.Students.Count >= course.Capacity)
                return true;

            var firstEnroll = course.Enroll(student);
            var secondEnroll = course.Enroll(student);

            // Second enrollment should always fail
            return !secondEnroll;
        }

        /// <summary>
        /// Property 8: Enrollment fails when capacity is reached
        /// </summary>
        [Property(Arbitrary = new[] { typeof(CourseArbitrary), typeof(StudentArbitrary) })]
        public bool Course_EnrollFails_WhenCapacityReached(Course course, Student student)
        {
            // Fill course to capacity
            var studentsToAdd = course.Capacity - course.Students.Count;
            
            for (int i = 0; i < studentsToAdd; i++)
            {
                var tempStudent = new Student($"temp_{i}_{Guid.NewGuid()}");
                course.Enroll(tempStudent);
            }

            // Now course should be full
            var result = course.Enroll(student);

            return !result && course.Students.Count == course.Capacity;
        }

        /// <summary>
        /// Property 9: Student list never contains duplicates
        /// </summary>
        [Property(Arbitrary = new[] { typeof(CourseArbitrary) })]
        public bool Course_StudentListNeverContainsDuplicates(Course course)
        {
            var uniqueCount = course.Students.Distinct().Count();
            return uniqueCount == course.Students.Count;
        }

        /// <summary>
        /// Property 10: Failed enrollment doesn't change the list
        /// </summary>
        [Property(Arbitrary = new[] { typeof(CourseArbitrary), typeof(StudentArbitrary) })]
        public bool Course_FailedEnrollDoesNotChangeList(Course course, Student student)
        {
            var initialCount = course.Students.Count;
            var initialStudents = course.Students.ToList();

            var result = course.Enroll(student);

            if (!result)
            {
                // If enrollment failed, count should remain the same
                return course.Students.Count == initialCount;
            }

            return true;
        }

        #endregion

        #region Repository Properties

        /// <summary>
        /// Property 11: Saved courses are not lost
        /// </summary>
        [Property(Arbitrary = new[] { typeof(CourseArbitrary) })]
        public bool Repository_SavedCoursesAreNotLost(List<Course> courses)
        {
            var repository = new EnrollmentRepository();

            foreach (var course in courses)
            {
                repository.Save(course);
            }

            var allCourses = repository.All();

            return allCourses.Count == courses.Count;
        }

        /// <summary>
        /// Property 12: All() returns all saved courses
        /// </summary>
        [Property(Arbitrary = new[] { typeof(CourseArbitrary) })]
        public bool Repository_AllReturnsAllSavedCourses(Course course)
        {
            var repository = new EnrollmentRepository();
            repository.Save(course);

            var allCourses = repository.All();

            return allCourses.Contains(course) && allCourses.Count == 1;
        }

        #endregion

        #region Advanced Properties

        /// <summary>
        /// Property 13: Multiple enrollments are safe (no exceptions)
        /// </summary>
        [Property(Arbitrary = new[] { typeof(CourseArbitrary), typeof(StudentArbitrary) })]
        public bool Course_MultipleEnrollsAreSafe(Course course, List<Student> students)
        {
            try
            {
                foreach (var student in students)
                {
                    course.Enroll(student);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Property 14: Enrollment is idempotent (same result on repeat)
        /// </summary>
        [Property(Arbitrary = new[] { typeof(CourseArbitrary), typeof(StudentArbitrary) })]
        public bool Course_EnrollIsIdempotent(Course course, Student student)
        {
            var result1 = course.Enroll(student);
            var count1 = course.Students.Count;

            var result2 = course.Enroll(student);
            var count2 = course.Students.Count;

            // Second call should return false and not change count
            return !result2 && count1 == count2;
        }

        /// <summary>
        /// Property 15: Student count always matches Students list size
        /// </summary>
        [Property(Arbitrary = new[] { typeof(CourseArbitrary) })]
        public bool Course_StudentCountMatchesListSize(Course course)
        {
            return course.Students.Count == course.Students.ToList().Count;
        }

        #endregion
    }
}
