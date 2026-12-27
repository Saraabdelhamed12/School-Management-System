using AutoMapper;
using SchoolProject1.Models;
using SchoolProject1.ViewModels.Admin;

namespace SchoolProject1.Mappings
{
    public class AdminProfile : Profile
    {
        public AdminProfile() {
            //Student Mapping
            CreateMap<Student, StudentViewModel>()
                .ForMember(dest => dest.DepartmentName,
                opt => opt.MapFrom(scr => scr.Department.DepartmentName));

            CreateMap<CreateStudViewModel, Student>()
                .ForMember(dest => dest.PasswordHash,
                opt => opt.Ignore())
                .ForMember(dest => dest.Role,
                opt => opt.Ignore());

            CreateMap<Student, EditStudViewModel>();
                
            CreateMap<EditStudViewModel, Student>()
                .ForMember(dest => dest.PasswordHash,
                opt => opt.Ignore())
                .ForMember(dest => dest.Role,
                opt => opt.Ignore());

            //Instructors Mapping
            // Instructor -> ViewModel
            CreateMap<Instructor, InstructorViewModel>()
                .ForMember(
                    dest => dest.DepartmentName,
                    opt => opt.MapFrom(
                        src => src.Department.DepartmentName
                    )
                );

            // Instructor -> Edit ViewModel
            CreateMap<Instructor, EditInstViewModel>()
                .ForMember(
                    dest => dest.Image,
                    opt => opt.Ignore()
                );

            // Create ViewModel -> Instructor
            CreateMap<CreateInstViewModel, Instructor>()
                .ForMember(
                    dest => dest.Image,
                    opt => opt.Ignore()
                )
                .ForMember(
                    dest => dest.PasswordHash,
                    opt => opt.Ignore()
                )
                .ForMember(
                    dest => dest.Role,
                    opt => opt.Ignore()
                );

            // Edit ViewModel -> Instructor
            CreateMap<EditInstViewModel, Instructor>()
                .ForMember(
                    dest => dest.Image,
                    opt => opt.Ignore()
                )
                .ForMember(
                    dest => dest.PasswordHash,
                    opt => opt.Ignore()
                )
                .ForMember(
                    dest => dest.Role,
                    opt => opt.Ignore()
                );
            //======================================
            // Department
            //======================================

            CreateMap<Department, DepartmentViewModel>()
                .ForMember(
                    dest => dest.StudentsCount,
                    opt => opt.MapFrom(src => src.Students.Count)
                )
                .ForMember(
                    dest => dest.InstructorsCount,
                    opt => opt.MapFrom(src => src.Instructors.Count)
                )
                .ForMember(
                    dest => dest.CoursesCount,
                    opt => opt.MapFrom(src => src.Courses.Count)
                );

            CreateMap<CreateDepartmentViewModel, Department>();

            CreateMap<Department, EditDepartmentViewModel>();

            CreateMap<EditDepartmentViewModel, Department>();

            //Course Mapping
            CreateMap<Course, CourseViewModel>()
            .ForMember(
                dest => dest.DepartmentName,
                opt => opt.MapFrom(src => src.Department.DepartmentName)
            );

            CreateMap<CreateCourseViewModel, Course>();

            CreateMap<Course, EditCourseViewModel>();

            CreateMap<EditCourseViewModel, Course>();

            //CourseSection Mapping
            // Course Section

            CreateMap<CourseSection, CourseSectionViewModel>()
                .ForMember(
                    dest => dest.CourseName,
                    opt => opt.MapFrom(src => src.Course.Title)
                )
                .ForMember(
                    dest => dest.CourseCode,
                    opt => opt.MapFrom(src => src.Course.Code)
                )
                .ForMember(
                    dest => dest.InstructorName,
                    opt => opt.MapFrom(src => src.Instructor.Name)
                )
                .ForMember(
                    dest => dest.SemesterName,
                    opt => opt.MapFrom(src => src.Semester.Name)
                )
                .ForMember(
                    dest => dest.AcademicYear,
                    opt => opt.MapFrom(src => src.Semester.AcademicYear)
                )
                .ForMember(
                    dest => dest.ClassroomName,
                    opt => opt.MapFrom(src =>
                        src.Classroom != null
                            ? src.Classroom.Name
                            : "Not Assigned"
                    )
                )
                .ForMember(
                    dest => dest.StudentCount,
                    opt => opt.MapFrom(src =>
                        src.Enrollments.Count(e => !e.IsDeleted)
                    )
                );

            CreateMap<CreateCourseSectionViewModel, CourseSection>();

            CreateMap<CourseSection, EditCourseSectionViewModel>();

            CreateMap<EditCourseSectionViewModel, CourseSection>();

            //Enrollement Mapping
            // Enrollment
            CreateMap<Enrollment, EnrollmentViewModel>()
                .ForMember(
                    dest => dest.StudentName,
                    opt => opt.MapFrom(src => src.Student.Name)
                )
                .ForMember(
                    dest => dest.CourseName,
                    opt => opt.MapFrom(src => src.CourseSection.Course.Title)
                )
                .ForMember(
                    dest => dest.CourseCode,
                    opt => opt.MapFrom(src => src.CourseSection.Course.Code)
                )
                .ForMember(
                    dest => dest.InstructorName,
                    opt => opt.MapFrom(src => src.CourseSection.Instructor.Name)
                )
                .ForMember(
                    dest => dest.SemesterName,
                    opt => opt.MapFrom(src => src.CourseSection.Semester.Name)
                );

            CreateMap<CreateEnrollmentViewModel, Enrollment>();

            CreateMap<Enrollment, EditEnrollmentViewModel>();

            CreateMap<EditEnrollmentViewModel, Enrollment>();

            //Semester Mapping
            CreateMap<Semester, SemesterViewModel>()
            .ForMember(
                dest => dest.TotalSections,
                opt => opt.MapFrom(src =>
                    src.CourseSections.Count(cs => !cs.IsDeleted)
                )
            );

            CreateMap<CreateSemesterViewModel, Semester>();

            CreateMap<Semester, EditSemesterViewModel>();

            CreateMap<EditSemesterViewModel, Semester>();

            //ClassRoom Mapping
            CreateMap<Classroom, ClassroomViewModel>()
            .ForMember(
                dest => dest.TotalSections,
                opt => opt.MapFrom(src =>
                    src.CourseSections.Count(cs => !cs.IsDeleted))
            );

            CreateMap<CreateClassroomViewModel, Classroom>();

            CreateMap<Classroom, EditClassroomViewModel>();

            CreateMap<EditClassroomViewModel, Classroom>();

        }
    }
}
