using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using SchoolProject1.Models;

namespace SchoolProject1.Data
{
    public class SchoolContext : DbContext
    {
        public SchoolContext(DbContextOptions<SchoolContext> options)
            : base(options)
        { }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<CourseSection> CourseSections { get; set; }
        public DbSet<Enrollment> Enrollment { get; set; }
        public DbSet<Semester> Semester { get; set; }
        public DbSet<Classroom> Classrooms { get; set; }
        public DbSet<Adminn>Adminns { get; set; }

        
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //=> optionsBuilder.UseSqlServer("Data Source=DESKTOP-69KLUIO;database=SchoolDB;Integrated Security=True;Connect Timeout=30;Trust Server Certificate=True");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasDiscriminator<string>("UserType")
                .HasValue<Student>("Student")
                .HasValue<Instructor>("Instructor")
                .HasValue<Adminn>("Admin");
            // =========================================
            // Department -> Students
            // =========================================

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Department)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);


            // =========================================
            // Department -> Instructors
            // =========================================

            modelBuilder.Entity<Instructor>()
                .HasOne(i => i.Department)
                .WithMany(d => d.Instructors)
                .HasForeignKey(i => i.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);


            // =========================================
            // Department -> Courses
            // =========================================

            modelBuilder.Entity<Course>()
                .HasOne(c => c.Department)
                .WithMany(d => d.Courses)
                .HasForeignKey(c => c.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);


            // =========================================
            // Course -> CourseSections
            // =========================================

            modelBuilder.Entity<CourseSection>()
                .HasOne(cs => cs.Course)
                .WithMany(c => c.CourseSections)
                .HasForeignKey(cs => cs.CourseId)
                .OnDelete(DeleteBehavior.Restrict);


            // =========================================
            // Instructor -> CourseSections
            // =========================================

            modelBuilder.Entity<CourseSection>()
                .HasOne(cs => cs.Instructor)
                .WithMany(i => i.CourseSections)
                .HasForeignKey(cs => cs.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CourseSection>()
                .HasOne(c => c.Semester)
                .WithMany(c => c.CourseSections)
                .HasForeignKey(cs=> cs.SemesterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CourseSection>()
                .HasOne(c => c.Classroom) 
                .WithMany(c => c.CourseSections)
                .HasForeignKey(c => c.ClassroomId)
                .OnDelete(DeleteBehavior.Restrict);
            // =========================================
            // Student -> Enrollments
            // =========================================

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);


            // =========================================
            // CourseSection -> Enrollments
            // =========================================

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.CourseSection)
                .WithMany(cs => cs.Enrollments)
                .HasForeignKey(e => e.CourseSectionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Enrollment>()
                .HasIndex(e=> new
                {
                    e.StudentId,
                    e.CourseSectionId
                }).IsUnique();
            // =========================================
            // Soft Delete Filters
            // =========================================

            modelBuilder.Entity<User>()
                .HasQueryFilter(s => !s.IsDeleted);

            modelBuilder.Entity<Course>()
                .HasQueryFilter(c => !c.IsDeleted);

            modelBuilder.Entity<CourseSection>()
                .HasQueryFilter(cs => !cs.IsDeleted);

            modelBuilder.Entity<Enrollment>()
                .HasQueryFilter(e => !e.IsDeleted);

            modelBuilder.Entity<Department>()
                .HasQueryFilter(d => !d.IsDeleted);


            // ============================================================
            // SEEDING

            modelBuilder.Entity<Department>().HasData(
            new Department
            {
                Id = 1,
                DepartmentName = "Computer Science",
                Location = "Building A",
                CreatedAt = new DateTime(2026, 1, 1),
                IsDeleted = false
            },
            new Department
            {
                Id = 2,
                DepartmentName = "Information Systems",
                Location = "Building B",
                CreatedAt = new DateTime(2026, 1, 1),
                IsDeleted = false
            },
            new Department
            {
                Id = 3,
                DepartmentName = "Artificial Intelligence",
                Location = "Building C",
                CreatedAt = new DateTime(2026, 1, 1),
                IsDeleted = false
            }
        );

            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    Id = 1,
                    Name = "Sara Abdelhameed",
                    Email = "sarah@gmail.com",
                    PasswordHash = "123456",
                    Role = "Student",
                    Image = null,

                    Major = "Information Systems",
                    GPA = 3.5,
                    DepartmentId = 2,

                    CreatedAt = new DateTime(2026, 1, 1),
                    IsDeleted = false
                },
                new Student
                {
                    Id = 2,
                    Name = "Mona Ali",
                    Email = "mona@gmail.com",
                    PasswordHash = "123456",
                    Role = "Student",
                    Image = null,

                    Major = "Computer Science",
                    GPA = 3.2,
                    DepartmentId = 1,

                    CreatedAt = new DateTime(2026, 1, 1),
                    IsDeleted = false
                },
                new Student
                {
                    Id = 3,
                    Name = "Ahmed Hassan",
                    Email = "ahmed@gmail.com",
                    PasswordHash = "123456",
                    Role = "Student",
                    Image = null,

                    Major = "Computer Science",
                    GPA = 3.8,
                    DepartmentId = 1,

                    CreatedAt = new DateTime(2026, 1, 1),
                    IsDeleted = false
                },
                new Student
                {
                    Id = 4,
                    Name = "Omar Mohamed",
                    Email = "omar@gmail.com",
                    PasswordHash = "123456",
                    Role = "Student",
                    Image = null,

                    Major = "Artificial Intelligence",
                    GPA = 3.6,
                    DepartmentId = 3,

                    CreatedAt = new DateTime(2026, 1, 1),
                    IsDeleted = false
                },
                new Student
                {
                    Id = 5,
                    Name = "Nour Ahmed",
                    Email = "nour@gmail.com",
                    PasswordHash = "123456",
                    Role = "Student",
                    Image = null,

                    Major = "Computer Science",
                    GPA = 3.9,
                    DepartmentId = 1,

                    CreatedAt = new DateTime(2026, 1, 1),
                    IsDeleted = false
                }
            );

            modelBuilder.Entity<Instructor>().HasData(
                new Instructor
                {
                    Id = 6,
                    Name = "Dr. Ahmed Samir",
                    Email = "ahmed.samir@school.com",
                    PasswordHash = "123456",
                    Role = "Instructor",
                    Image = null,
                    Specialization="Math",

                    OfficeNumber = "A101",
                    HireDate = new DateTime(2020, 9, 1),
                    DepartmentId = 1,

                    CreatedAt = new DateTime(2026, 1, 1),
                    IsDeleted = false
                },
                new Instructor
                {
                    Id = 7,
                    Name = "Dr. Mona Hassan",
                    Email = "mona.hassan@school.com",
                    PasswordHash = "123456",
                    Role = "Instructor",
                    Image = null,
                    Specialization = "Math",

                    OfficeNumber = "B202",
                    HireDate = new DateTime(2021, 2, 15),
                    DepartmentId = 2,

                    CreatedAt = new DateTime(2026, 1, 1),
                    IsDeleted = false
                },
                new Instructor
                {
                    Id = 8,
                    Name = "Dr. Omar Khaled",
                    Email = "omar.khaled@school.com",
                    PasswordHash = "123456",
                    Role = "Instructor",
                    Image = null,
                    Specialization = "Math",

                    OfficeNumber = "C303",
                    HireDate = new DateTime(2019, 8, 20),
                    DepartmentId = 3,

                    CreatedAt = new DateTime(2026, 1, 1),
                    IsDeleted = false
                }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course
                {
                    Id = 1,
                    Code = "CS101",
                    Title = "Introduction to Programming",
                    Credits = 3,
                    DepartmentId = 1,
                    CreatedAt = new DateTime(2026, 1, 1),
                    IsDeleted = false
                },
                new Course
                {
                    Id = 2,
                    Code = "CS202",
                    Title = "Data Structures",
                    Credits = 3,
                    DepartmentId = 1,
                    CreatedAt = new DateTime(2026, 1, 1),
                    IsDeleted = false
                },
                new Course
                {
                    Id = 3,
                    Code = "IS201",
                    Title = "Database Systems",
                    Credits = 3,
                    DepartmentId = 2,
                    CreatedAt = new DateTime(2026, 1, 1),
                    IsDeleted = false
                },
                new Course
                {
                    Id = 4,
                    Code = "IS301",
                    Title = "Web Development",
                    Credits = 3,
                    DepartmentId = 2,
                    CreatedAt = new DateTime(2026, 1, 1),
                    IsDeleted = false
                },
                new Course
                {
                    Id = 5,
                    Code = "AI101",
                    Title = "Artificial Intelligence",
                    Credits = 3,
                    DepartmentId = 3,
                    CreatedAt = new DateTime(2026, 1, 1),
                    IsDeleted = false
                }
            );

            modelBuilder.Entity<Semester>().HasData(
                new Semester
                {
                    Id = 1,
                    Name = "Fall",
                    AcademicYear = 2026,
                    StartDate = new DateTime(2026, 9, 20),
                    EndDate = new DateTime(2027, 1, 30),
                    CreatedAt = new DateTime(2026, 1, 10),
                    IsDeleted = false
                },
                new Semester
                {
                    Id = 2,
                    Name = "Spring",
                    AcademicYear = 2027,
                    StartDate = new DateTime(2027, 2, 10),
                    EndDate = new DateTime(2027, 6, 20),
                    CreatedAt = new DateTime(2026, 1, 10),
                    IsDeleted = false
                }
            );

            modelBuilder.Entity<CourseSection>().HasData(
                new CourseSection
                {
                    Id = 1,
                    CourseId = 1,
                    InstructorId = 6,
                    SemesterId = 1,
                    Day = "Sunday",
                    Capacity = 30,
                    CreatedAt = new DateTime(2026, 1, 1),
                    IsDeleted = false
                },
                new CourseSection
                {
                    Id = 2,
                    CourseId = 2,
                    InstructorId = 6,
                    SemesterId = 1,
                    Day = "Monday",
                    Capacity = 25,
                    CreatedAt = new DateTime(2026, 1, 1),
                    IsDeleted = false
                },
                new CourseSection
                {
                    Id = 3,
                    CourseId = 3,
                    InstructorId = 7,
                    SemesterId = 1,
                    Day = "Tuesday",
                    Capacity = 30,
                    CreatedAt = new DateTime(2026, 1, 1),
                    IsDeleted = false
                },
                new CourseSection
                {
                    Id = 4,
                    CourseId = 4,
                    InstructorId = 7,
                    SemesterId = 1,
                    Day = "Wednesday",
                    Capacity = 25,
                    CreatedAt = new DateTime(2026, 1, 1),
                    IsDeleted = false
                },
                new CourseSection
                {
                    Id = 5,
                    CourseId = 5,
                    InstructorId = 8,
                    SemesterId = 1,
                    Day = "Thursday",
                    Capacity = 20,
                    CreatedAt = new DateTime(2026, 1, 1),
                    IsDeleted = false
                }
            );

            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment
                {
                    Id = 1,
                    StudentId = 1,
                    CourseSectionId = 1,
                    Grade = "A",
                    Status = "Completed",
                    CreatedAt = new DateTime(2026, 9, 25),
                    IsDeleted = false
                },
                new Enrollment
                {
                    Id = 2,
                    StudentId = 1,
                    CourseSectionId = 3,
                    Grade = "A-",
                    Status = "Completed",
                    CreatedAt = new DateTime(2026, 9, 25),
                    IsDeleted = false
                },
                new Enrollment
                {
                    Id = 3,
                    StudentId = 2,
                    CourseSectionId = 3,
                    Grade = "B+",
                    Status = "Completed",
                    CreatedAt = new DateTime(2026, 9, 26),
                    IsDeleted = false
                },
                new Enrollment
                {
                    Id = 4,
                    StudentId = 3,
                    CourseSectionId = 1,
                    Grade = "A",
                    Status = "Completed",
                    CreatedAt = new DateTime(2026, 9, 26),
                    IsDeleted = false
                },
                new Enrollment
                {
                    Id = 5,
                    StudentId = 3,
                    CourseSectionId = 2,
                    Grade = "A-",
                    Status = "Completed",
                    CreatedAt = new DateTime(2026, 9, 27),
                    IsDeleted = false
                },
                new Enrollment
                {
                    Id = 6,
                    StudentId = 4,
                    CourseSectionId = 5,
                    Grade = "B",
                    Status = "Completed",
                    CreatedAt = new DateTime(2026, 9, 27),
                    IsDeleted = false
                },
                new Enrollment
                {
                    Id = 7,
                    StudentId = 5,
                    CourseSectionId = 1,
                    Grade = "A",
                    Status = "Completed",
                    CreatedAt = new DateTime(2026, 9, 28),
                    IsDeleted = false
                }
            );
        }

        public override Task <int> SaveChangesAsync(CancellationToken cancellationToken = default)  // call DB)//to update date of craete,modify and delete when saveChanges();
        {
            var entries = ChangeTracker.Entries<BaseEntity>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;

                    entry.Entity.IsDeleted = false;
                }

                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }
                else if (entry.State == EntityState.Deleted)
                {
                    entry.State = EntityState.Modified;

                    entry.Entity.IsDeleted = true;

                    entry.Entity.DeletedAt = DateTime.UtcNow;

                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}