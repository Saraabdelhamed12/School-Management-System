using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolProject1.Data;
using SchoolProject1.Models;
using SchoolProject1.ViewModels.Admin;

namespace SchoolProject1.Services.Admin
{
    public class AdminCRUD : IAdminCRUD
    {
        private readonly SchoolContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _environment;
        private readonly IPasswordHasher<Adminn> _passwordHasher;

        public AdminCRUD(SchoolContext context, IMapper mapper, IWebHostEnvironment environment, IPasswordHasher<Adminn> passwordHasher)
        {
            _context = context;
            _mapper = mapper;
            _environment = environment;
            _passwordHasher = passwordHasher;
        }

        //=================================
        //Students
        //=================================
        public async Task<List<StudentViewModel>> GetAllStudentVMAsync()
        {
            return await _context.Students.AsNoTracking()//readonly
                .Select(s => new StudentViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    Email = s.Email,
                    Image = s.Image,
                    Major = s.Major,
                    DepartmentName = s.Department.DepartmentName,
                    GPA = s.GPA,

                })
                .ToListAsync();


        }
        public async Task<List<Student>> GetAllStudentAsync()
        {
            return await _context.Students.ToListAsync();
        }
        public async Task CraeteStudentAsync(CreateStudViewModel newStud)
        {
            var addStud = new Student
            {
                Name = newStud.Name,
                Email = newStud.Email,
                Major = newStud.Major,
                GPA = newStud.GPA,
                DepartmentId = newStud.DepartmentId,
                Role = "Student",
                PasswordHash=newStud.Password

            };

            if (newStud.Image != null)
            {
                var uploadsFolder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "students");

                Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid().ToString()
                               + Path.GetExtension(newStud.Image.FileName);

                var filePath = Path.Combine(
                    uploadsFolder,
                    fileName);

                using var stream = new FileStream(
                    filePath,
                    FileMode.Create);

                await newStud.Image.CopyToAsync(stream);

                addStud.Image = "/uploads/students/" + fileName;
            }
            //var addStud = _mapper.Map<Student>(newStud);
            await _context.Students.AddAsync(addStud);
            await _context.SaveChangesAsync();

        }
        public async Task<bool> DeleteStudentAsync(int Id)
        {
            var delstud = await _context.Students.FirstOrDefaultAsync(s => s.Id == Id);
            if (delstud != null)
            {
                _context.Students.Remove(delstud);
                await _context.SaveChangesAsync();
                return true;
            }
            else return false;
        }
        public async Task<Student> GetStudentById(int Id)
        {
            return await _context.Students.FirstOrDefaultAsync(s=>s.Id==Id);
        }
        public async Task<bool> IsEmailExist(string email)
        {
            return await _context.Students.AnyAsync(s => s.Email == email);
        }

        public async Task<bool> UpdateStudentAsync(EditStudViewModel stud)
        {
            var oldstud = await _context.Students.FirstOrDefaultAsync(s => s.Id == stud.Id);
            if (oldstud != null)
            {
                _mapper.Map(stud, oldstud);
                await _context.SaveChangesAsync();
                return true;
            }
            else return false;
        }
        public async Task<StudentDetailsViewModel?> GetStudentDetailsAsync(int id)
        {
            var student = await _context.Students
                .AsNoTracking()
                .Include(s => s.Department)
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.CourseSection)
                        .ThenInclude(cs => cs.Course)
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.CourseSection)
                        .ThenInclude(cs => cs.Instructor)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return null;

            var enrollments = student.Enrollments
                .Where(e => !e.IsDeleted)
                .ToList();

            var model = new StudentDetailsViewModel
            {
                Id = student.Id,

                Name = student.Name,

                Email = student.Email,

                Image = student.Image,

                Major = student.Major,

                GPA = student.GPA,

                DepartmentName =
                    student.Department?.DepartmentName
                    ?? "Not Assigned",

                TotalCourses = enrollments.Count,

                CompletedCourses = enrollments.Count(
                    e => e.Status == "Completed"),

                CurrentCourses = enrollments.Count(
                    e => e.Status == "In Progress"),

                Enrollments = enrollments
            };

            return model;
        }
        //========================
        //instructors
        //========================
        public async Task<List<InstructorViewModel>>GetAllInstructorVMAsync()
        {
            return await _context.Instructors
                .AsNoTracking()
                .Include(i => i.Department)
                .Select(i => new InstructorViewModel
                {
                    Id = i.Id,
                    Name = i.Name,
                    Email = i.Email,
                    Image = i.Image,
                    Specialization = i.Specialization,
                    HireDate = i.HireDate,
                    DepartmentId = i.DepartmentId,
                    DepartmentName = i.Department.DepartmentName,
                    OfficeNumber= i.OfficeNumber
                    
                })
                .ToListAsync();
        }

        public async Task<List<Instructor>> GetAllInstructorsAsync()
        {
            return await _context.Instructors.ToListAsync();
        }
        public async Task<EditInstViewModel?>GetInstructorForEditAsync(int id)
        {
            var instructor = await _context.Instructors
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null)
                return null;

            return _mapper.Map<EditInstViewModel>(instructor);
        }
        
        public async Task CreateInstructorAsync(CreateInstViewModel newInstructor)
        {
            var instructor =
                _mapper.Map<Instructor>(newInstructor);

            instructor.PasswordHash =
                newInstructor.Password;

            instructor.Role = "Instructor";

            if (newInstructor.Image != null)
            {
                var uploadsFolder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "instructors"
                );

                Directory.CreateDirectory(uploadsFolder);

                var fileName =
                    Guid.NewGuid().ToString()
                    + Path.GetExtension(
                        newInstructor.Image.FileName
                    );

                var filePath = Path.Combine(
                    uploadsFolder,
                    fileName
                );

                using var stream = new FileStream(
                    filePath,
                    FileMode.Create
                );

                await newInstructor.Image.CopyToAsync(
                    stream
                );

                instructor.Image =
                    "/uploads/instructors/" + fileName;
            }

            await _context.Instructors.AddAsync(instructor);

            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteInstructorAsync(int id)
        {
            var instructor =
                await _context.Instructors
                    .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null)
                return false;

            _context.Instructors.Remove(instructor);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateInstructorAsync(EditInstViewModel instructor)
        {
            var oldInstructor = await _context.Instructors
                .FirstOrDefaultAsync(i => i.Id == instructor.Id);

            if (oldInstructor == null)
                return false;

            // Map normal properties
            _mapper.Map(instructor, oldInstructor);

            // Handle image separately
            if (instructor.Image != null)
            {
                var uploadsFolder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "instructors"
                );

                Directory.CreateDirectory(uploadsFolder);

                var fileName =
                    Guid.NewGuid().ToString()
                    + Path.GetExtension(
                        instructor.Image.FileName
                    );

                var filePath = Path.Combine(
                    uploadsFolder,
                    fileName
                );

                using var stream = new FileStream(
                    filePath,
                    FileMode.Create
                );

                await instructor.Image.CopyToAsync(stream);

                oldInstructor.Image =
                    "/uploads/instructors/" + fileName;
            }

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<Instructor> GetInstructorById(int Id)
        {
            return await _context.Instructors.FirstOrDefaultAsync(s => s.Id == Id);
        }
        public async Task<InstructorDetailsViewModel?> GetInstructorDetailsAsync(int id)
        {
            // Get instructor with his department and course sections
            var instructor = await _context.Instructors
                .Include(i => i.Department)
                .Include(i => i.CourseSections)
                    .ThenInclude(cs => cs.Course)
                .Include(i => i.CourseSections)
                    .ThenInclude(cs => cs.Semester)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null)
                return null;

            // Get only active sections
            var sections = instructor.CourseSections
                .Where(cs => !cs.IsDeleted)
                .ToList();

            // Get IDs of the sections taught by this instructor
            var sectionIds = sections
                .Select(cs => cs.Id)
                .ToList();

            // Get enrollments for these sections
            var enrollments = await _context.Enrollment
                .AsNoTracking()
                .Include(e => e.Student)
                .Include(e => e.CourseSection)
                    .ThenInclude(cs => cs.Course)
                .Where(e =>
                    sectionIds.Contains(e.CourseSectionId)
                    && !e.IsDeleted)
                .ToListAsync();

            // Build ViewModel
            var model = new InstructorDetailsViewModel
            {
                Id = instructor.Id,

                Name = instructor.Name,

                Email = instructor.Email,

                Image = instructor.Image,

                OfficeNumber = instructor.OfficeNumber,
                Specialization=instructor.Specialization,

                HireDate = instructor.HireDate,

                DepartmentName =
                    instructor.Department?.DepartmentName
                    ?? "Not Assigned",

                CoursesTeaching = sections
                    .Select(s => s.CourseId)
                    .Distinct()
                    .Count(),

                TotalSections = sections.Count,

                TotalStudents = enrollments
                    .Select(e => e.StudentId)
                    .Distinct()
                    .Count(),

                Sections = sections,

                Enrollments = enrollments
            };

            return model;
        }
        //=============================
        //Department
        //=============================
        
        public async Task<List<Department>> GetAllDepartmentAsync()
        {
            return await _context.Departments.ToListAsync();
        }

        //public async Task CraeteDepartmentAsync(DepartmentViewModel Dep)
        //{
        //    var newDep = _mapper.Map<Department>(Dep);
        //    await _context.Departments.AddAsync(newDep);
        //    await _context.SaveChangesAsync();
        //}

        //public async Task DeleteDepartmentAsync(int Id)
        //{
        //    var delDep=await _context.Departments.FirstOrDefaultAsync(d=> d.Id == Id);
        //    _context.Departments.Remove(delDep);
        //    await _context.SaveChangesAsync();
        //}

        //public async Task UpdateDepartmentAsync(DepartmentViewModel dep)
        //{
        //    var updatedDep=await _context.Departments.FirstOrDefaultAsync(d=>d.Id== dep.Id);
        //    _mapper.Map(dep,updatedDep);
        //    await _context.SaveChangesAsync();
        //}
        // =====================================================
        // GET ALL DEPARTMENTS
        // =====================================================

        public async Task<List<DepartmentViewModel>> GetAllDepartmentVMAsync()
        {
            var departments = await _context.Departments
                .AsNoTracking()
                .Include(d => d.Students)
                .Include(d => d.Instructors)
                .Include(d => d.Courses)
                .Where(d => !d.IsDeleted)
                .ToListAsync();

            return _mapper.Map<List<DepartmentViewModel>>(departments);
        }


        // =====================================================
        // GET DEPARTMENT DETAILS
        // =====================================================

        public async Task<DepartmentDetailsViewModel?> GetDepartmentDetailsAsync(int id)
        {
            var department = await _context.Departments
                .AsNoTracking()

                .Include(d => d.Students)
                .Include(d => d.Instructors)
                .Include(d => d.Courses)

                .FirstOrDefaultAsync(d =>
                    d.Id == id &&
                    !d.IsDeleted);

            if (department == null)
            {
                return null;
            }

            var model = new DepartmentDetailsViewModel
            {
                Id = department.Id,

                DepartmentName = department.DepartmentName,

                Location = department.Location,

                StudentsCount = department.Students
                    .Count(s => !s.IsDeleted),

                InstructorsCount = department.Instructors
                    .Count(i => !i.IsDeleted),

                CoursesCount = department.Courses
                    .Count(c => !c.IsDeleted),

                Students = department.Students
                    .Where(s => !s.IsDeleted)
                    .ToList(),

                Instructors = department.Instructors
                    .Where(i => !i.IsDeleted)
                    .ToList(),

                Courses = department.Courses
                    .Where(c => !c.IsDeleted)
                    .ToList()
            };

            return model;
        }


        // =====================================================
        // CREATE
        // =====================================================

        public async Task CreateDepartmentAsync(
            CreateDepartmentViewModel model)
        {
            var department =
                _mapper.Map<Department>(model);

            department.CreatedAt = DateTime.UtcNow;

            department.IsDeleted = false;

            await _context.Departments.AddAsync(department);

            await _context.SaveChangesAsync();
        }


        // =====================================================
        // UPDATE
        // =====================================================

        public async Task<bool> UpdateDepartmentAsync(
            EditDepartmentViewModel model)
        {
            var department =
                await _context.Departments
                    .FirstOrDefaultAsync(d =>
                        d.Id == model.Id &&
                        !d.IsDeleted);

            if (department == null)
            {
                return false;
            }

            _mapper.Map(model, department);

            department.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }


        // =====================================================
        // DELETE
        // =====================================================

        public async Task<bool> DeleteDepartmentAsync(int id)
        {
            var department =
                await _context.Departments
                    .FirstOrDefaultAsync(d =>
                        d.Id == id &&
                        !d.IsDeleted);

            if (department == null)
            {
                return false;
            }

            department.IsDeleted = true;

            department.DeletedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }


        // =====================================================
        // CHECK DEPARTMENT NAME
        // =====================================================

        public async Task<bool> IsDepartmentExistAsync(
            string departmentName)
        {
            return await _context.Departments
                .AnyAsync(d =>
                    d.DepartmentName == departmentName &&
                    !d.IsDeleted);
        }
        //================================
        //Course
        //================================
        // =========================
        // GET ALL COURSES
        // =========================

        public async Task<List<CourseViewModel>> GetAllCoursesAsync()
        {
            var courses = await _context.Courses
                .AsNoTracking()
                .Include(c => c.Department)
                .Where(c => !c.IsDeleted)
                .ToListAsync();

            return _mapper.Map<List<CourseViewModel>>(courses);
        }

        public async Task<Course?> GetCourseByIdAsync(int id)
        {
            return await _context.Courses
                .Include(c => c.Department)

                .Include(c => c.CourseSections)
                    .ThenInclude(cs => cs.Instructor)

                .Include(c => c.CourseSections)
                    .ThenInclude(cs => cs.Semester)

                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    !c.IsDeleted);
        }
        public async Task<CourseDetailsViewModel?> GetCourseDetailsAsync(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Department)
                .Include(c => c.CourseSections)
                    .ThenInclude(cs => cs.Instructor)
                .Include(c => c.CourseSections)
                    .ThenInclude(cs => cs.Semester)
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    !c.IsDeleted);

            if (course == null)
            {
                return null;
            }

            var sections = course.CourseSections
                .Where(cs => !cs.IsDeleted)
                .ToList();

            var sectionIds = sections
                .Select(cs => cs.Id)
                .ToList();

            var totalStudents = await _context.Enrollment
                .Where(e =>
                    sectionIds.Contains(e.CourseSectionId) &&
                    !e.IsDeleted)
                .Select(e => e.StudentId)
                .Distinct()
                .CountAsync();

            var model = new CourseDetailsViewModel
            {
                Id = course.Id,
                Code = course.Code,
                Title = course.Title,
                Credits = course.Credits,

                DepartmentName = course.Department?.DepartmentName
                                 ?? "Not Assigned",

                TotalSections = sections.Count,

                TotalStudents = totalStudents,

                CourseSections = sections
            };

            return model;
        }
        public async Task CreateCourseAsync(CreateCourseViewModel model)
        {
            var course = _mapper.Map<Course>(model);

            course.CreatedAt = DateTime.Now;
            course.IsDeleted = false;

            await _context.Courses.AddAsync(course);

            await _context.SaveChangesAsync();
        }
        public async Task UpdateCourseAsync(EditCourseViewModel model)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c =>
                    c.Id == model.Id &&
                    !c.IsDeleted);

            if (course == null)
            {
                throw new Exception("Course not found.");
            }

            _mapper.Map(model, course);

            course.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }
        public async Task DeleteCourseAsync(int id)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    !c.IsDeleted);

            if (course == null)
            {
                throw new Exception("Course not found.");
            }

            course.IsDeleted = true;
            course.DeletedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }
        public async Task<bool> IsCourseCodeExist(string code, int? id = null)
        {
            return await _context.Courses
                .AnyAsync(c =>
                    c.Code == code &&
                    !c.IsDeleted &&
                    (id == null || c.Id != id));
        }


        //========================
        public async Task<List<CourseSectionViewModel>>GetAllCourseSectionsAsync()
        {
            var sections = await _context.CourseSections
                .AsNoTracking()
                .Include(cs => cs.Course)
                .Include(cs => cs.Instructor)
                .Include(cs => cs.Semester)
                .Include(cs => cs.Classroom)
                .Include(cs => cs.Enrollments)
                .Where(cs => !cs.IsDeleted)
                .ToListAsync();

            return _mapper.Map<List<CourseSectionViewModel>>(sections);
        }

        public async Task<CourseSection?>GetCourseSectionByIdAsync(int id)
        {
            return await _context.CourseSections
                .Include(cs => cs.Course)
                .Include(cs => cs.Instructor)
                .Include(cs => cs.Semester)
                .Include(cs => cs.Classroom)
                .Include(cs => cs.Enrollments)
                .FirstOrDefaultAsync(cs =>
                    cs.Id == id &&
                    !cs.IsDeleted);
        }
        public async Task CreateCourseSectionAsync(CreateCourseSectionViewModel model)
        {
            if (model.EndTime <= model.StartTime)
            {
                throw new Exception("End time must be after start time.");
            }

            var section =_mapper.Map<CourseSection>(model);

            await _context.CourseSections.AddAsync(section);

            await _context.SaveChangesAsync();
        }
        public async Task UpdateCourseSectionAsync(EditCourseSectionViewModel model)
        {
            if (model.EndTime <= model.StartTime)
            {
                throw new Exception("End time must be after start time."
                );
            }

            var section = await _context.CourseSections
                .FirstOrDefaultAsync(cs =>
                    cs.Id == model.Id &&
                    !cs.IsDeleted);

            if (section == null)
            {
                throw new Exception(
                    "Course section not found."
                );
            }

            _mapper.Map(model, section);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteCourseSectionAsync(int id)
        {
            var section = await _context.CourseSections
                .FirstOrDefaultAsync(cs =>
                    cs.Id == id &&
                    !cs.IsDeleted);

            if (section == null)
            {
                throw new Exception(
                    "Course section not found."
                );
            }

            section.IsDeleted = true;

            await _context.SaveChangesAsync();
        }
        //============================================================
        public async Task<List<Semester>> GetAllSemestersAsync()
        {
            return await _context.Semester.AsNoTracking().Where(s => !s.IsDeleted).ToListAsync();
        }
        public async Task<List<Classroom>> GetAllClassroomsAsync()
        {
            return await _context.Classrooms.AsNoTracking().Where(s => !s.IsDeleted).ToListAsync();
        }
        
        public async Task<List<CourseSection>> GetAllCourseSectionAsync()
        {
            return await _context.CourseSections.AsNoTracking().Where(s => !s.IsDeleted).ToListAsync();
        }
    


        //=======================================

        public async Task<List<EnrollmentViewModel>> GetAllEnrollmentAsync()
        {
            var enrollments = await _context.Enrollment
                .AsNoTracking()
                .Include(e => e.Student)
                .Include(e => e.CourseSection)
                    .ThenInclude(cs => cs.Course)
                .Include(e => e.CourseSection)
                    .ThenInclude(cs => cs.Instructor)
                .Include(e => e.CourseSection)
                    .ThenInclude(cs => cs.Semester)
                .Where(e => !e.IsDeleted)
                .ToListAsync();

            return _mapper.Map<List<EnrollmentViewModel>>(enrollments);
        }
        public async Task<EnrollmentViewModel?> GetEnrollmentByIdAsync(int id)
        {
            var enrollment = await _context.Enrollment
                .AsNoTracking()
                .Include(e => e.Student)
                .Include(e => e.CourseSection)
                    .ThenInclude(cs => cs.Course)
                .Include(e => e.CourseSection)
                    .ThenInclude(cs => cs.Instructor)
                .Include(e => e.CourseSection)
                    .ThenInclude(cs => cs.Semester)
                .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);

            if (enrollment == null)
                return null;

            return _mapper.Map<EnrollmentViewModel>(enrollment);
        }
        public async Task<Enrollment?> GetEnrollmentById1Async(int id)
        {
            return await _context.Enrollment.FirstOrDefaultAsync(e=>e.Id==id && !e.IsDeleted);
        }



        public async Task CreateEnrollmentAsync(CreateEnrollmentViewModel model)
        {
            var exists = await _context.Enrollment
                .AnyAsync(e =>
                    e.StudentId == model.StudentId &&
                    e.CourseSectionId == model.CourseSectionId &&
                    !e.IsDeleted
                );

            if (exists)
            {
                throw new Exception(
                    "This student is already enrolled in this course section."
                );
            }

            var enrollment = _mapper.Map<Enrollment>(model);

            await _context.Enrollment.AddAsync(enrollment);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateEnrollmentAsync(EditEnrollmentViewModel model)
        {
            var enrollment = await _context.Enrollment
                .FirstOrDefaultAsync(e =>
                    e.Id == model.Id &&
                    !e.IsDeleted
                );

            if (enrollment == null)
            {
                throw new Exception("Enrollment not found.");
            }

            var duplicate = await _context.Enrollment
                .AnyAsync(e =>
                    e.Id != model.Id &&
                    e.StudentId == model.StudentId &&
                    e.CourseSectionId == model.CourseSectionId &&
                    !e.IsDeleted
                );

            if (duplicate)
            {
                throw new Exception(
                    "This student is already enrolled in this course section."
                );
            }

            _mapper.Map(model, enrollment);

            await _context.SaveChangesAsync();
        }
        public async Task DeleteEnrollmentAsync(int id)
        {
            var enrollment = await _context.Enrollment
                .FirstOrDefaultAsync(e => e.Id == id);

            if (enrollment == null)
            {
                throw new Exception("Enrollment not found.");
            }

            enrollment.IsDeleted = true;

            await _context.SaveChangesAsync();
        }

        public async Task<List<CourseSectionDropdownViewModel>>GetCourseSectionDropdownAsync()
        {
            var sections = await _context.CourseSections
                .Include(cs => cs.Course)
                .Include(cs => cs.Instructor)
                .Include(cs => cs.Semester)
                .Where(cs => !cs.IsDeleted)
                .ToListAsync();

            return sections.Select(cs => new CourseSectionDropdownViewModel
            {
                Id = cs.Id,

                DisplayName =
                    $"{cs.Course.Code} - {cs.Course.Title} | " +
                    $"{cs.Instructor.Name} | " +
                    $"{cs.Semester.Name}"
            }).ToList();
        }
        //============================
        public async Task<List<SemesterViewModel>>GetAllSemesterAsync()
        {
            var semesters = await _context.Semester
                .AsNoTracking()
                .Include(s => s.CourseSections)
                .Where(s => !s.IsDeleted)
                .ToListAsync();

            return _mapper.Map<List<SemesterViewModel>>(semesters);
        }
        public async Task<SemesterViewModel?> GetSemesterByIdAsync(int id)
        {
            var semester = await _context.Semester
                .AsNoTracking()
                .Include(s => s.CourseSections)
                .FirstOrDefaultAsync(s =>
                    s.Id == id &&
                    !s.IsDeleted);

            if (semester == null)
                return null;

            return _mapper.Map<SemesterViewModel>(semester);
        }
        public async Task CreateSemesterAsync(CreateSemesterViewModel model)
        {
            if (model.StartDate >= model.EndDate)
            {
                throw new Exception(
                    "Start date must be before end date."
                );
            }

            var exists = await _context.Semester
                .AnyAsync(s =>
                    s.Name == model.Name &&
                    s.AcademicYear == model.AcademicYear &&
                    !s.IsDeleted);

            if (exists)
            {
                throw new Exception(
                    "This semester already exists."
                );
            }

            var semester = _mapper.Map<Semester>(model);

            await _context.Semester.AddAsync(semester);

            await _context.SaveChangesAsync();
        }
        public async Task UpdateSemesterAsync(EditSemesterViewModel model)
        {
            if (model.StartDate >= model.EndDate)
            {
                throw new Exception(
                    "Start date must be before end date."
                );
            }

            var semester = await _context.Semester
                .FirstOrDefaultAsync(s =>
                    s.Id == model.Id &&
                    !s.IsDeleted);

            if (semester == null)
            {
                throw new Exception("Semester not found.");
            }

            var exists = await _context.Semester
                .AnyAsync(s =>
                    s.Id != model.Id &&
                    s.Name == model.Name &&
                    s.AcademicYear == model.AcademicYear &&
                    !s.IsDeleted);

            if (exists)
            {
                throw new Exception(
                    "This semester already exists."
                );
            }

            _mapper.Map(model, semester);

            await _context.SaveChangesAsync();
        }
        public async Task DeleteSemesterAsync(int id)
        {
            var semester = await _context.Semester
                .Include(s => s.CourseSections)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (semester == null)
            {
                throw new Exception("Semester not found.");
            }

            var hasSections = semester.CourseSections
                .Any(cs => !cs.IsDeleted);

            if (hasSections)
            {
                throw new Exception(
                    "Cannot delete this semester because it has course sections."
                );
            }

            semester.IsDeleted = true;

            await _context.SaveChangesAsync();
        }

        public async Task<EditSemesterViewModel?>GetSemesterForEditAsync(int id)
        {
            var semester = await _context.Semester
                .AsNoTracking()
                .FirstOrDefaultAsync(s =>
                    s.Id == id &&
                    !s.IsDeleted);

            if (semester == null)
                return null;

            return _mapper.Map<EditSemesterViewModel>(
                semester);
        }
        //========================================
        public async Task<List<ClassroomViewModel>> GetAllClassroomAsync()
        {
            var classrooms = await _context.Classrooms
                .AsNoTracking()
                .Include(c => c.CourseSections)
                .Where(c => !c.IsDeleted)
                .ToListAsync();

            return _mapper.Map<List<ClassroomViewModel>>(classrooms);
        }
        public async Task<EditClassroomViewModel?> GetClassroomForEditAsync(int id)
        {
            var classroom = await _context.Classrooms
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    !c.IsDeleted);

            if (classroom == null)
                return null;

            return _mapper.Map<EditClassroomViewModel>(classroom);
        }
        public async Task CreateClassroomAsync(CreateClassroomViewModel model)
        {
            var exists = await _context.Classrooms
                .AnyAsync(c =>
                    c.Name == model.Name &&
                    c.Building == model.Building &&
                    !c.IsDeleted);

            if (exists)
                throw new Exception("This classroom already exists.");

            var classroom = _mapper.Map<Classroom>(model);

            await _context.Classrooms.AddAsync(classroom);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateClassroomAsync(EditClassroomViewModel model)
        {
            var classroom = await _context.Classrooms
                .FirstOrDefaultAsync(c =>
                    c.Id == model.Id &&
                    !c.IsDeleted);

            if (classroom == null)
                throw new Exception("Classroom not found.");

            var exists = await _context.Classrooms
                .AnyAsync(c =>
                    c.Id != model.Id &&
                    c.Name == model.Name &&
                    c.Building == model.Building &&
                    !c.IsDeleted);

            if (exists)
                throw new Exception("This classroom already exists.");

            _mapper.Map(model, classroom);

            await _context.SaveChangesAsync();
        }
        public async Task DeleteClassroomAsync(int id)
        {
            var classroom = await _context.Classrooms
                .Include(c => c.CourseSections)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (classroom == null)
                throw new Exception("Classroom not found.");

            var hasSections = classroom.CourseSections
                .Any(cs => !cs.IsDeleted);

            if (hasSections)
            {
                throw new Exception(
                    "Cannot delete this classroom because it is assigned to course sections.");
            }

            classroom.IsDeleted = true;

            await _context.SaveChangesAsync();
        }
        //=========================================
        public async Task<DashboardViewModel> GetDashboardDataAsync()
        {
            var dashboard = new DashboardViewModel();

            dashboard.TotalStudents = await _context.Students
                .CountAsync(s => !s.IsDeleted);

            dashboard.TotalInstructors = await _context.Instructors
                .CountAsync(i => !i.IsDeleted);

            dashboard.TotalCourses = await _context.Courses
                .CountAsync(c => !c.IsDeleted);

            dashboard.TotalDepartments = await _context.Departments
                .CountAsync(d => !d.IsDeleted);

            dashboard.TotalCourseSections = await _context.CourseSections
                .CountAsync(cs => !cs.IsDeleted);

            dashboard.TotalEnrollments = await _context.Enrollment
                .CountAsync(e => !e.IsDeleted);

            dashboard.TotalClassrooms = await _context.Classrooms
                .CountAsync(c => !c.IsDeleted);

            dashboard.TotalSemesters = await _context.Semester
                .CountAsync(s => !s.IsDeleted);


            dashboard.DepartmentStatistics = await _context.Departments
                .Where(d => !d.IsDeleted)
                .Select(d => new DepartmentStatisticsViewModel
                {
                    DepartmentName = d.DepartmentName,

                    StudentCount = d.Students
                        .Count(s => !s.IsDeleted)
                })
                .OrderByDescending(d => d.StudentCount)
                .ToListAsync();


            dashboard.RecentEnrollments = await _context.Enrollment
                .Where(e => !e.IsDeleted)
                .Include(e => e.Student)
                .Include(e => e.CourseSection)
                    .ThenInclude(cs => cs.Course)
                .Include(e => e.CourseSection)
                    .ThenInclude(cs => cs.Instructor)
                .OrderByDescending(e => e.CreatedAt)
                .Take(5)
                .Select(e => new RecentEnrollmentViewModel
                {
                    Id = e.Id,

                    StudentName = e.Student.Name,

                    CourseName = e.CourseSection.Course.Title,

                    InstructorName = e.CourseSection.Instructor.Name,

                    Status = e.Status,

                    EnrollmentDate = e.CreatedAt
                })
                .ToListAsync();
            dashboard.EnrollmentStatistics = await _context.Enrollment
                .Where(e => !e.IsDeleted)
                .GroupBy(e => e.Status)
                .Select(g => new EnrollmentStatusViewModel
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            return dashboard;
        }
        //=============================================
        private async Task<string?> SaveImageAsync(IFormFile? image)
        {
            if (image == null || image.Length == 0)
                return null;

            var uploadsFolder = Path.Combine(
                _environment.WebRootPath,
                "images",
                "admins"
            );

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var extension = Path.GetExtension(image.FileName);

            var fileName = $"{Guid.NewGuid()}{extension}";

            var filePath = Path.Combine(
                uploadsFolder,
                fileName
            );

            using (var stream = new FileStream(
                filePath,
                FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            return $"/images/admins/{fileName}";
        }
        public async Task<List<AdminViewModel>> GetAllAdminsAsync()
        {
            return await _context.Adminns
                .Select(a => new AdminViewModel
                {
                    Id = a.Id,
                    Name = a.Name,
                    Email = a.Email,
                    Image = a.Image,
                    Role = a.Role
                })
                .ToListAsync();
        }
        public async Task<AdminViewModel?> GetAdminByIdAsync(int id)
        {
            return await _context.Adminns
                .Where(a => a.Id == id)
                .Select(a => new AdminViewModel
                {
                    Id = a.Id,
                    Name = a.Name,
                    Email = a.Email,
                    Image = a.Image,
                    Role = a.Role
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> AddAdminAsync(CreateAdminViewModel model)
        {
            bool emailExists = await _context.Adminns
                .AnyAsync(a => a.Email == model.Email);

            if (emailExists)
            {
                return false;
            }

            var imagePath = await SaveImageAsync(model.Image);

            var admin = new Adminn
            {
                Name = model.Name,
                Email = model.Email,
                Image = imagePath,
                Role = "Admin"
            };

            admin.PasswordHash = _passwordHasher.HashPassword(
                admin,
                model.Password
            );

            await _context.Adminns.AddAsync(admin);

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> UpdateAdminAsync(EditAdminViewModel model)
        {
            var admin = await _context.Adminns
                .FirstOrDefaultAsync(a => a.Id == model.Id);

            if (admin == null)
                return false;

            bool emailExists = await _context.Adminns
                .AnyAsync(a => a.Email == model.Email && a.Id != model.Id);

            if (emailExists)
                return false;

            admin.Name = model.Name;
            admin.Email = model.Email;

            if (model.Image != null)
            {
                var newImagePath = await SaveImageAsync(model.Image);

                if (!string.IsNullOrEmpty(newImagePath))
                {
                    admin.Image = newImagePath;
                }
            }

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> DeleteAdminAsync(int id)
        {
            var admin = await _context.Adminns
                .FirstOrDefaultAsync(a => a.Id == id);

            if (admin == null)
            {
                return false;
            }

            _context.Adminns.Remove(admin);

            await _context.SaveChangesAsync();

            return true;
        }

        //==============================================
        public async Task<AdminProfileViewModel?> GetAdminProfileAsync(int id)
        {
            return await _context.Adminns
                .Where(a => a.Id == id)
                .Select(a => new AdminProfileViewModel
                {
                    Id = a.Id,
                    Name = a.Name,
                    Email = a.Email,
                    Image = a.Image,
                    Role = a.Role
                })
                .FirstOrDefaultAsync();
        }
        public async Task<bool> UpdateAdminProfileAsync(EditAdminProfileViewModel model)
        {
            var admin = await _context.Adminns
                .FirstOrDefaultAsync(a => a.Id == model.Id);

            if (admin == null)
                return false;


            bool emailExists = await _context.Adminns
                .AnyAsync(a =>
                    a.Email == model.Email &&
                    a.Id != model.Id);

            if (emailExists)
                return false;


            admin.Name = model.Name;
            admin.Email = model.Email;


            // Change image only if a new image was selected
            if (model.Image != null)
            {
                var newImagePath = await SaveImageAsync(model.Image);

                if (!string.IsNullOrEmpty(newImagePath))
                {
                    admin.Image = newImagePath;
                }
            }


            await _context.SaveChangesAsync();

            return true;
        }


    }


}
