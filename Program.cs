
namespace school
{
    class Student
    {
        public int StudentId;
        public string Name;
        public int Age;

        public List<Course> Courses = new List<Course>();

        public Student(int id, string name, int age)
        {
            StudentId = id;
            Name = name;
            Age = age;
        }

        public bool Enroll(Course course)
        {
            foreach (Course c in Courses)
            {
                if (c.CourseId == course.CourseId)
                    return false;
            }

            Courses.Add(course);
            return true;
        }

        public string PrintDetails()
        {
            string courseNames = "";

            if (Courses.Count == 0)
                courseNames = "No Courses";
            else
            {
                foreach (Course c in Courses)
                {
                    courseNames += c.Title + " ";
                }
            }

            return "ID: " + StudentId +
                   "\nName: " + Name +
                   "\nAge: " + Age +
                   "\nCourses: " + courseNames;
        }
    }

    class Instructor
    {
        public int InstructorId;
        public string Name;
        public string Specialization;

        public Instructor(int id, string name, string specialization)
        {
            InstructorId = id;
            Name = name;
            Specialization = specialization;
        }

        public string PrintDetails()
        {
            return "Instructor ID: " + InstructorId +
                   "\nName: " + Name +
                   "\nSpecialization: " + Specialization;
        }
    }

    class Course
    {
        public int CourseId;
        public string Title;
        public Instructor Instructor;


        public Course(int id, string title, Instructor instructor)
        {
            CourseId = id;
            Title = title;
            Instructor = instructor;
        }


        public string PrintDetails()
        {
            return "Course ID: " + CourseId +
                   "\nTitle: " + Title +
                   "\nInstructor: " + Instructor.Name;
        }
    }

    class StudentManager
    {
        public List<Student> Students = new List<Student>();
        public List<Course> Courses = new List<Course>();
        public List<Instructor> Instructors = new List<Instructor>();


        public bool AddStudent(Student student)
        {
            Students.Add(student);
            return true;
        }

        public bool AddInstructor(Instructor instructor)
        {
            Instructors.Add(instructor);
            return true;
        }


        public bool AddCourse(Course course)
        {
            Courses.Add(course);
            return true;
        }


        public Student FindStudent(int id)
        {
            foreach (Student s in Students)
            {
                if (s.StudentId == id)
                    return s;
            }

            return null;
        }
        public bool UpdateStudent(int id, string newName, int newAge)
        {
            Student student = FindStudent(id);

            if (student == null)
                return false;

            student.Name = newName;
            student.Age = newAge;

            return true;
        }
        public bool DeleteStudent(int id)
        {
            Student student = FindStudent(id);

            if (student == null)
                return false;

            Students.Remove(student);

            return true;
        }


        public Instructor FindInstructor(int id)
        {
            foreach (Instructor i in Instructors)
            {
                if (i.InstructorId == id)
                    return i;
            }

            return null;
        }


        public Course FindCourse(int id)
        {
            foreach (Course c in Courses)
            {
                if (c.CourseId == id)
                    return c;
            }

            return null;
        }


        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Student student = FindStudent(studentId);
            Course course = FindCourse(courseId);

            if (student == null || course == null)
                return false;

            return student.Enroll(course);
        }
        public Course FindCourse(string title)
        {
            foreach (Course c in Courses)
            {
                if (c.Title.ToLower() == title.ToLower())
                    return c;
            }

            return null;
        }
        public bool IsStudentEnrolled(int studentId, int courseId)
        {
            Student student = FindStudent(studentId);

            if (student == null)
                return false;

            foreach (Course c in student.Courses)
            {
                if (c.CourseId == courseId)
                    return true;
            }

            return false;
        }
        public string GetInstructorName(string courseName)
        {
            Course course = FindCourse(courseName);

            if (course == null)
                return "Course Not Found";

            return course.Instructor.Name;
        }
        public Student FindStudent(string name)
        {
            foreach (Student s in Students)
            {
                if (s.Name.ToLower() == name.ToLower())
                    return s;
            }

            return null;
        }

        internal class Program
        {
            static void AddStudent()
            {
                Console.Write("Enter Student ID: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Student Name: ");
                string name = Console.ReadLine();

                Console.Write("Enter Student Age: ");
                int age = Convert.ToInt32(Console.ReadLine());

                Student student = new Student(id, name, age);

                manager.AddStudent(student);

                Console.WriteLine("Student Added Successfully.");
            }
            static void AddInstructor()
            {
                Console.Write("Enter Instructor ID: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Instructor Name: ");
                string name = Console.ReadLine();

                Console.Write("Enter Specialization: ");
                string specialization = Console.ReadLine();

                Instructor instructor = new Instructor(id, name, specialization);

                manager.AddInstructor(instructor);

                Console.WriteLine("Instructor Added Successfully.");
            }
            static void AddCourse()
            {
                Console.Write("Enter Course ID: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Course Title: ");
                string title = Console.ReadLine();

                Console.Write("Enter Instructor ID: ");
                int instructorId = Convert.ToInt32(Console.ReadLine());

                Instructor instructor = manager.FindInstructor(instructorId);

                if (instructor == null)
                {
                    Console.WriteLine("Instructor Not Found.");
                    return;
                }

                Course course = new Course(id, title, instructor);

                manager.AddCourse(course);

                Console.WriteLine("Course Added Successfully.");
            }
            static void EnrollStudent()
            {
                Console.Write("Enter Student ID: ");
                int studentId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Course ID: ");
                int courseId = Convert.ToInt32(Console.ReadLine());

                if (manager.EnrollStudentInCourse(studentId, courseId))
                    Console.WriteLine("Student Enrolled Successfully.");
                else
                    Console.WriteLine("Failed.");
            }
            static void ShowStudents()
            {
                foreach (Student s in manager.Students)
                {
                    Console.WriteLine(s.PrintDetails());
                    Console.WriteLine();
                }
            }

            static void ShowCourses()
            {
                foreach (Course c in manager.Courses)
                {
                    Console.WriteLine(c.PrintDetails());
                    Console.WriteLine();
                }
            }
            static void ShowInstructors()
            {
                foreach (Instructor i in manager.Instructors)
                {
                    Console.WriteLine(i.PrintDetails());
                    Console.WriteLine();
                }
            }
            static void SearchStudent()
            {
                Console.Write("Search By (1-ID / 2-Name): ");
                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 1)
                {
                    Console.Write("Enter Student ID: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    Student student = manager.FindStudent(id);

                    if (student != null)
                        Console.WriteLine(student.PrintDetails());
                    else
                        Console.WriteLine("Student Not Found.");
                }
                else if (choice == 2)
                {
                    Console.Write("Enter Student Name: ");
                    string name = Console.ReadLine();

                    Student student = manager.FindStudent(name);

                    if (student != null)
                        Console.WriteLine(student.PrintDetails());
                    else
                        Console.WriteLine("Student Not Found.");
                }
            }
            static void UpdateStudent()
            {
                Console.Write("Enter Student ID: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter New Name: ");
                string name = Console.ReadLine();

                Console.Write("Enter New Age: ");
                int age = Convert.ToInt32(Console.ReadLine());

                if (manager.UpdateStudent(id, name, age))
                    Console.WriteLine("Student Updated Successfully.");
                else
                    Console.WriteLine("Student Not Found.");
            }
            static void DeleteStudent()
            {
                Console.Write("Enter Student ID: ");
                int id = Convert.ToInt32(Console.ReadLine());

                if (manager.DeleteStudent(id))
                    Console.WriteLine("Student Deleted Successfully.");
                else
                    Console.WriteLine("Student Not Found.");
            }
            static void SearchCourse()
            {
                Console.Write("Search By (1-ID / 2-Name): ");
                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 1)
                {
                    Console.Write("Enter Course ID: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    Course course = manager.FindCourse(id);

                    if (course != null)
                        Console.WriteLine(course.PrintDetails());
                    else
                        Console.WriteLine("Course Not Found.");
                }
                else if (choice == 2)
                {
                    Console.Write("Enter Course Name: ");
                    string title = Console.ReadLine();

                    Course course = manager.FindCourse(title);

                    if (course != null)
                        Console.WriteLine(course.PrintDetails());
                    else
                        Console.WriteLine("Course Not Found.");
                }
            }
            static void CheckEnrollment()
            {
                Console.Write("Enter Student ID: ");
                int studentId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Course ID: ");
                int courseId = Convert.ToInt32(Console.ReadLine());

                if (manager.IsStudentEnrolled(studentId, courseId))
                    Console.WriteLine("Student is Enrolled in this Course.");
                else
                    Console.WriteLine("Student is NOT Enrolled.");
            }
            static void GetInstructorName()
            {
                Console.Write("Enter Course Name: ");
                string courseName = Console.ReadLine();

                Console.WriteLine("Instructor Name: " +
                    manager.GetInstructorName(courseName));
            }
            static StudentManager manager = new StudentManager();

            static void Main(string[] args)


            {
                while (true)
                {
                    Console.WriteLine("========== Student Management System ==========");
                    Console.WriteLine("1. Add Student");
                    Console.WriteLine("2. Add Instructor");
                    Console.WriteLine("3. Add Course");
                    Console.WriteLine("4. Enroll Student in Course");
                    Console.WriteLine("5. Show All Students");
                    Console.WriteLine("6. Show All Courses");
                    Console.WriteLine("7. Show All Instructors");
                    Console.WriteLine("8. Find Student By ID Or Name");
                    Console.WriteLine("9. Find Course By ID Or Name");
                    Console.WriteLine("10. Exit");
                    Console.WriteLine("************** Bonus **************");
                    Console.WriteLine("11. Check if Student Enrolled in Specific Course");
                    Console.WriteLine("12. Return Instructor Name By Course Name");
                    Console.Write("Choose: ");
                    int choice = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            AddStudent();
                            break;

                        case 2:
                            AddInstructor();
                            break;

                        case 3:
                            AddCourse();
                            break;

                        case 4:
                            EnrollStudent();
                            break;

                        case 5:
                            ShowStudents();
                            break;

                        case 6:
                            ShowCourses();
                            break;

                        case 7:
                            ShowInstructors();
                            break;

                        case 8:
                            SearchStudent();      
                            break;

                        case 9:
                            SearchCourse();       
                            break;

                        case 10:
                            CheckEnrollment();
                            break;

                        case 11:
                            GetInstructorName();
                            break;

                        case 12:
                            return;

                        default:
                            Console.WriteLine("Invalid Choice.");
                            break;
                    }
                }
            }
        }
    }
}
            


         
        
    

    