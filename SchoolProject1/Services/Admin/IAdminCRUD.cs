using SchoolProject1.Models;
using SchoolProject1.ViewModels.Admin;

namespace SchoolProject1.Services.Admin
{
    public interface IAdminCRUD
    {
        //=================================
        //Students
        //=================================
        Task<List<StudentViewModel>> GetAllStudentVMAsync();
        Task<List<Student>> GetAllStudentAsync();
        Task CraeteStudentAsync(CreateStudViewModel newStud);
        Task<bool> DeleteStudentAsync(int Id);
        Task<Student> GetStudentById(int Id);
        Task<bool> UpdateStudentAsync(EditStudViewModel stud);
        Task<bool> IsEmailExist(string email);
        Task<StudentDetailsViewModel?> GetStudentDetailsAsync(int id);
        //=================================
        //Instructors
        //=================================
        Task<List<InstructorViewModel>> GetAllInstructorVMAsync();
        Task<List<Instructor>> GetAllInstructorsAsync();
        Task<EditInstViewModel?>GetInstructorForEditAsync(int id);
        Task CreateInstructorAsync(CreateInstViewModel instructor);
        Task<bool> UpdateInstructorAsync(EditInstViewModel instructor);
        Task<bool> DeleteInstructorAsync(int id);
        Task<InstructorDetailsViewModel?> GetInstructorDetailsAsync(int id);

        
        //=================================
        //Department
        //=================================
        Task<List<Department>> GetAllDepartmentAsync();
        Task<List<DepartmentViewModel>> GetAllDepartmentVMAsync();

        Task<DepartmentDetailsViewModel?> GetDepartmentDetailsAsync(int id);

        Task CreateDepartmentAsync(CreateDepartmentViewModel model);

        Task<bool> UpdateDepartmentAsync(EditDepartmentViewModel model);

        Task<bool> DeleteDepartmentAsync(int id);

        Task<bool> IsDepartmentExistAsync(string departmentName);

        //=================================
        //Courses
        //=================================
        // Course
        Task<List<CourseViewModel>> GetAllCoursesAsync();
        Task<CourseDetailsViewModel?> GetCourseDetailsAsync(int id);

        Task<Course?> GetCourseByIdAsync(int id);

        Task CreateCourseAsync(CreateCourseViewModel model);

        Task UpdateCourseAsync(EditCourseViewModel model);

        Task DeleteCourseAsync(int id);

        Task<bool> IsCourseCodeExist(string code, int? id = null);

        //=================================
        //CourseSection
        //=================================
        Task<List<CourseSectionViewModel>>GetAllCourseSectionsAsync();
        Task<List<CourseSection>> GetAllCourseSectionAsync();

        Task<CourseSection?>GetCourseSectionByIdAsync(int id);
        Task CreateCourseSectionAsync(CreateCourseSectionViewModel model);
        Task UpdateCourseSectionAsync(EditCourseSectionViewModel model);
        Task DeleteCourseSectionAsync(int id);

        //=================================
        //Enrollment
        //=================================
        Task<List<EnrollmentViewModel>> GetAllEnrollmentAsync();

        Task<EnrollmentViewModel?> GetEnrollmentByIdAsync(int id);
       Task<Enrollment?> GetEnrollmentById1Async(int id);

        Task CreateEnrollmentAsync(CreateEnrollmentViewModel model);

        Task UpdateEnrollmentAsync(EditEnrollmentViewModel model);

        Task DeleteEnrollmentAsync(int id);

        Task<List<CourseSectionDropdownViewModel>> GetCourseSectionDropdownAsync();
        //=================================
        //Semester
        //=================================
        Task<List<Semester>> GetAllSemestersAsync();
        Task<List<SemesterViewModel>> GetAllSemesterAsync();

        Task<SemesterViewModel?> GetSemesterByIdAsync(int id);

        Task CreateSemesterAsync(CreateSemesterViewModel model);

        Task UpdateSemesterAsync(EditSemesterViewModel model);

        Task DeleteSemesterAsync(int id);
        Task<EditSemesterViewModel?> GetSemesterForEditAsync(int id);

        //=================================
        //ClassRoom
        //=================================
        Task<List<Classroom>> GetAllClassroomsAsync();

        Task<List<ClassroomViewModel>> GetAllClassroomAsync();

        Task<EditClassroomViewModel?> GetClassroomForEditAsync(int id);

        Task CreateClassroomAsync(CreateClassroomViewModel model);

        Task UpdateClassroomAsync(EditClassroomViewModel model);

        Task DeleteClassroomAsync(int id);

        //=====================================

        Task<DashboardViewModel> GetDashboardDataAsync();
        //======================================
        Task<List<AdminViewModel>> GetAllAdminsAsync();

        Task<AdminViewModel?> GetAdminByIdAsync(int id);

        Task<bool> AddAdminAsync(CreateAdminViewModel model);

        Task<bool> UpdateAdminAsync(EditAdminViewModel model);

        Task<bool> DeleteAdminAsync(int id);
        //==========================================

        Task<AdminProfileViewModel?> GetAdminProfileAsync(int id);

        Task<bool> UpdateAdminProfileAsync(EditAdminProfileViewModel model);

    }
}
