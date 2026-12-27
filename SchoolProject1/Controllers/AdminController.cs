using SchoolProject1.Models;
using SchoolProject1.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolProject1.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolProject1.ViewModels.Admin;
using SchoolProject1.Services.Admin;
using SchoolProject1.Mappings;
using AutoMapper;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace SchoolProject1.Controllers
{
    public class AdminController : Controller
    {
        private readonly SchoolContext _context;

        private readonly IAdminCRUD _adminCRUD;
        private readonly IMapper _mapper;
        public AdminController(IAdminCRUD adminCRUD,IMapper mapper, SchoolContext context)
        {
            _adminCRUD = adminCRUD;
            _mapper = mapper;
            _context = context;
        }
        public IActionResult Index()//Admin/Index
        {
            return View();

        }
        public async Task <IActionResult> Student()//Admin/Student done
        {

            var student =await _adminCRUD.GetAllStudentVMAsync();

            ViewBag.PageTitle = "All Students...";
            ViewData["Desc"] = "Manage and view all registered students...";

            return View(student);
        }

        [HttpGet]//by defult
        public async Task<IActionResult> CreateStudent()
        {

            //1.obiect of view model
            CreateStudViewModel model = new CreateStudViewModel();
            //2.take the departments from DB
            var department= await _adminCRUD.GetAllDepartmentAsync();
            SelectList departments = new(department, "Id", "DepartmentName");
            ViewBag.Departments = departments;
            return View(model);

        }
        [HttpPost]
        public async Task<IActionResult> CreateStudentDB(CreateStudViewModel newStud)//done
        {
            if (!ModelState.IsValid)//validation in server side 
            {
                var department = await _adminCRUD.GetAllDepartmentAsync();
                SelectList departments = new(department, "Id", "DepartmentName");
                ViewBag.Departments = departments;
                return View("CreateStudent", newStud);               
            }
            try
            {
                await _adminCRUD.CraeteStudentAsync(newStud);
                TempData["Sucess"] = "Student Created successfully! ";
                return RedirectToAction("Student");
            }
            catch (Exception ex) 
            {
                ModelState.AddModelError("", ex.Message);
                var department = await _adminCRUD.GetAllDepartmentAsync();
                SelectList departments = new(department, "Id", "DepartmentName");
                ViewBag.Departments = departments;
                return View("CreateStudent", newStud);
            
            }
            
        }

        [AcceptVerbs("GET", "POST")]//AJAX call with json//!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
        public async Task<IActionResult> VerifyEmail(string email)
        {
            
            if (await _adminCRUD.IsEmailExist(email))
            {
                return Json($"Email {email} is already in use.");
            }

            return Json(true);
        }
        public async Task<IActionResult> DeleteStudent(int id)//done
        {
            try
            {
                bool isExist = await _adminCRUD.DeleteStudentAsync(id);
                if (isExist)
                {

                    TempData["Sucess"] = "Student Deleted successfully! ";
                    return RedirectToAction("Student");

                }
                else
                {
                    TempData["Error"] = "Error! Student not found. ";
                    return RedirectToAction("Student");
                }

            }
            catch (Exception ex) { 
                ModelState.AddModelError("An Error accurred while deleting the student", ex.Message);
                return RedirectToAction("Student");
            }
            
        }
        [HttpGet]
        public async Task<IActionResult> EditStudent(int id)//done
        {
            var dep = await _adminCRUD.GetAllDepartmentAsync();
            SelectList departments = new(dep, "Id", "DepartmentName");
            ViewBag.Departments = departments;

            var s = await _adminCRUD.GetStudentById(id);
            if (s == null) { return NotFound(); }
            var model = _mapper.Map<EditStudViewModel>(s);
            return View(model);
        }
        public async Task<IActionResult> EditStudentDB(EditStudViewModel s)//done
        {
            if (!ModelState.IsValid)//validation in server side 
            {
                var dep = await _adminCRUD.GetAllDepartmentAsync();
                SelectList departments = new(dep, "Id", "DepartmentName");
                ViewBag.Departments = departments;

                return View("EditStudent", s);
            }
            try
            {
                bool isExit =await _adminCRUD.UpdateStudentAsync(s);
                if (isExit)
                {

                    TempData["Sucess"] = "Student Updated successfully! ";
                    return RedirectToAction("Student");

                }
                else
                {
                    TempData["Error"] = "Error! Student not found. ";
                    return RedirectToAction("Student");
                }


            }
            catch (Exception ex) {

                ModelState.AddModelError("An Error accurred while Updating the student", ex.Message);
                return RedirectToAction("EditStudent", s);
            }
            
        }
        public async Task<IActionResult> StudentDetails(int id)
        {
            var model = await _adminCRUD.GetStudentDetailsAsync(id);

            if (model == null)
            {
                TempData["Error"] = "Student not found!";
                return RedirectToAction("Student");
            }

            return View(model);
        }

        ////Manage Instructor ===============================================================
        public async Task<IActionResult> Instructors()
        {
            var instructors =await _adminCRUD.GetAllInstructorVMAsync();

            return View(instructors);

        }
        [HttpGet]
        public async Task<IActionResult> CreateInstructor()
        {

            var departments = await _adminCRUD.GetAllDepartmentAsync();

            ViewBag.Departments = new SelectList( departments, "Id","DepartmentName");

            return View(new CreateInstViewModel());
        }
        [HttpPost]
        public async Task<IActionResult> CreateinstructorDB(CreateInstViewModel newInstructor)
        {
            if (!ModelState.IsValid)
            {
                var departments =await _adminCRUD.GetAllDepartmentAsync();
                ViewBag.Departments = new SelectList(departments, "Id","DepartmentName" );
                return View("CreateInstructor", newInstructor);
            }
            try
            {
                await _adminCRUD.CreateInstructorAsync(newInstructor);
                TempData["Success"] = "Instructor created successfully!";
                return RedirectToAction("Instructors");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("",ex.InnerException?.Message ?? ex.Message);

                var departments = await _adminCRUD.GetAllDepartmentAsync();
                ViewBag.Departments = new SelectList(departments,"Id","DepartmentName");
                return View("CreateInstructor", newInstructor);
            }

        }
        public async Task<IActionResult> DeleteInstructor(int id)
        {
            try
            {
                var result = await _adminCRUD.DeleteInstructorAsync(id);
                if (!result)
                {
                    TempData["Error"] ="Instructor not found!";
                    return RedirectToAction("Instructors");
                }

                TempData["Success"] ="Instructor deleted successfully!";
                return RedirectToAction("Instructors");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.InnerException?.Message?? ex.Message;
                return RedirectToAction("Instructors");
            }
        }

        public async Task<IActionResult> EditInstructor(int id)
        {
            var instructor =await _adminCRUD.GetInstructorForEditAsync(id);

            if (instructor == null)
            {
                TempData["Error"] ="Instructor not found!";
                return RedirectToAction("Instructors");
            }

            var departments =await _adminCRUD.GetAllDepartmentAsync();
            ViewBag.Departments = new SelectList( departments,"Id","DepartmentName",instructor.DepartmentId);

            return View(instructor);
        }

        public async Task<IActionResult> EditInstructorDB(EditInstViewModel instructor)
        {
            if (!ModelState.IsValid)
            {
                var departments =await _adminCRUD.GetAllDepartmentAsync();
                ViewBag.Departments = new SelectList(departments,"Id","DepartmentName",instructor.DepartmentId);
                return View("EditInstructor",instructor);
            }

            try
            {
                var result =await _adminCRUD.UpdateInstructorAsync(instructor );
                if (!result)
                {
                    TempData["Error"] ="Instructor not found!";
                    return RedirectToAction("Instructors");
                }

                TempData["Success"] ="Instructor updated successfully!";
                return RedirectToAction("Instructors");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.InnerException?.Message?? ex.Message);
                var departments =await _adminCRUD.GetAllDepartmentAsync();
                ViewBag.Departments = new SelectList(departments,"Id", "DepartmentName",instructor.DepartmentId);
                return View("EditInstructor", instructor);
            }

        }

        
       [HttpGet]
        public async Task<IActionResult> InstructorDetails(int id)
        {
            var model = await _adminCRUD.GetInstructorDetailsAsync(id);

                if (model == null)
                {
                    TempData["Error"] = "Instructor not found!";

                    return RedirectToAction("Instructor");
                }

                return View(model);
        }

        //======================================= Departments ==========================================
       
        // =====================================================
        // INDEX
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Departments()
        {
            var departments =await _adminCRUD.GetAllDepartmentVMAsync();
            return View(departments);
        }

        // =====================================================
        // DETAILS
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> DepartmentDetails(int id)
        {
            var department = await _adminCRUD.GetDepartmentDetailsAsync(id);

            if (department == null)
            {
                TempData["Error"] ="Department not found!";
                return RedirectToAction("Departments");
            }

            return View(department);
        }


        // =====================================================
        // CREATE - GET
        // =====================================================

        [HttpGet]
        public IActionResult CreateDepartment()
        {
            return View(new CreateDepartmentViewModel());
        }


        // =====================================================
        // CREATE - POST
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDepartmentDB(CreateDepartmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _adminCRUD.CreateDepartmentAsync(model);

                TempData["Success"] ="Department created successfully!";
                return RedirectToAction("Departments");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("","An error occurred while creating the department.");
                return View("CreateDepartment", model);
            }
        }


        // =====================================================
        // EDIT - GET
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> EditDepartment(int id)
        {
            var departments =await _adminCRUD.GetAllDepartmentVMAsync();
            var department = departments.FirstOrDefault(d => d.Id == id);

            if (department == null)
            {
                TempData["Error"] ="Department not found!";
                return RedirectToAction("Departments");
            }
            var model = new EditDepartmentViewModel
            {
                Id = department.Id,
                DepartmentName =department.DepartmentName,
                Location =department.Location
            };

            return View(model);
        }


        // =====================================================
        // EDIT - POST
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDepartmentDB(EditDepartmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var updated =await _adminCRUD.UpdateDepartmentAsync(model);
                if (!updated)
                {
                    TempData["Error"] ="Department not found!";
                    return RedirectToAction("Departments");
                }

                TempData["Success"] ="Department updated successfully!";

                return RedirectToAction("Departments");
            }
            catch (Exception)
            {
                ModelState.AddModelError("","An error occurred while updating the department.");
                return View(model);
            }
        }


        // =====================================================
        // DELETE
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            try
            {
                var deleted =await _adminCRUD.DeleteDepartmentAsync(id);

                if (!deleted)
                {
                    TempData["Error"] ="Department not found!";
                    return RedirectToAction("Departments");
                }

                TempData["Success"] ="Department deleted successfully!";
                return RedirectToAction("Departments");
            }
            catch (Exception)
            {
                TempData["Error"] ="An error occurred while deleting the department.";
                return RedirectToAction("Departments");
            }
        }


        // =====================================================
        // AJAX - CHECK DEPARTMENT NAME
        // =====================================================

        [AcceptVerbs("GET", "POST")]
        public async Task<IActionResult> VerifyDepartmentName(string departmentName)
        {
            if (await _adminCRUD.IsDepartmentExistAsync(departmentName))
            {
                return Json($"Department {departmentName} already exists.");
            }

            return Json(true);
        }
        //===============================================
        [HttpGet]
        public async Task<IActionResult> Courses()
        {
            var courses = await _adminCRUD.GetAllCoursesAsync();

            return View(courses);
        }
        [HttpGet]
        public async Task<IActionResult> CreateCourse()
        {
            var model = new CreateCourseViewModel();

            var departments = await _adminCRUD.GetAllDepartmentAsync();

            ViewBag.Departments =
                new SelectList(
                    departments,
                    "Id",
                    "DepartmentName"
                );

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> CreateCourseDB(
    CreateCourseViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var departments =
                    await _adminCRUD.GetAllDepartmentAsync();

                ViewBag.Departments =
                    new SelectList(
                        departments,
                        "Id",
                        "DepartmentName"
                    );

                return View("CreateCourse", model);
            }

            try
            {
                if (await _adminCRUD.IsCourseCodeExist(model.Code))
                {
                    ModelState.AddModelError(
                        "Code",
                        "This course code already exists."
                    );

                    var departments =
                        await _adminCRUD.GetAllDepartmentAsync();

                    ViewBag.Departments =
                        new SelectList(
                            departments,
                            "Id",
                            "DepartmentName"
                        );

                    return View("CreateCourse", model);
                }

                await _adminCRUD.CreateCourseAsync(model);

                TempData["Success"] =
                    "Course created successfully!";

                return RedirectToAction("Courses");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    "",
                    "An error occurred while creating the course: "
                    + ex.Message
                );

                var departments =
                    await _adminCRUD.GetAllDepartmentAsync();

                ViewBag.Departments =
                    new SelectList(
                        departments,
                        "Id",
                        "DepartmentName"
                    );

                return View("CreateCourse", model);
            }
        }
        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> CourseDetails(int id)
        {
            var model = await _adminCRUD.GetCourseDetailsAsync(id);

            if (model == null)
            {
                TempData["Error"] = "Course not found!";
                return RedirectToAction("Courses");
            }

            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> EditCourse(int id)
        {
            var course = await _adminCRUD.GetCourseByIdAsync(id);

            if (course == null)
            {
                TempData["Error"] = "Course not found!";

                return RedirectToAction("Courses");
            }

            var model = _mapper.Map<EditCourseViewModel>(course);

            var departments =
                await _adminCRUD.GetAllDepartmentAsync();

            ViewBag.Departments =
                new SelectList(
                    departments,
                    "Id",
                    "DepartmentName",
                    model.DepartmentId
                );

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> EditCourseDB(
    EditCourseViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var departments =
                    await _adminCRUD.GetAllDepartmentAsync();

                ViewBag.Departments =
                    new SelectList(
                        departments,
                        "Id",
                        "DepartmentName",
                        model.DepartmentId
                    );

                return View("EditCourse", model);
            }

            try
            {
                if (await _adminCRUD.IsCourseCodeExist(
                        model.Code,
                        model.Id))
                {
                    ModelState.AddModelError(
                        "Code",
                        "This course code already exists."
                    );

                    var departments =
                        await _adminCRUD.GetAllDepartmentAsync();

                    ViewBag.Departments =
                        new SelectList(
                            departments,
                            "Id",
                            "DepartmentName",
                            model.DepartmentId
                        );

                    return View("EditCourse", model);
                }

                await _adminCRUD.UpdateCourseAsync(model);

                TempData["Success"] =
                    "Course updated successfully!";

                return RedirectToAction("Courses");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    "",
                    "An error occurred while updating the course: "
                    + ex.Message
                );

                var departments =
                    await _adminCRUD.GetAllDepartmentAsync();

                ViewBag.Departments =
                    new SelectList(
                        departments,
                        "Id",
                        "DepartmentName",
                        model.DepartmentId
                    );

                return View("EditCourse", model);
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            try
            {
                await _adminCRUD.DeleteCourseAsync(id);

                TempData["Success"] =
                    "Course deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Courses");
        }
        //=====================================================

        [HttpGet]
        public async Task<IActionResult> CourseSection()
        {
            var sections =
                await _adminCRUD.GetAllCourseSectionsAsync();

            return View(sections);
        }
        private async Task LoadCourseSectionDropdowns()
        {
            var courses =await _adminCRUD.GetAllCoursesAsync();
            var instructors =await _adminCRUD.GetAllInstructorsAsync();
            var semesters =await _adminCRUD.GetAllSemesterAsync();
            var classrooms =await _adminCRUD.GetAllClassroomAsync();


            ViewBag.Courses = new SelectList(
                courses,
                "Id",
                "Title"
            );

            ViewBag.Instructors = new SelectList(
                instructors,
                "Id",
                "Name"
            );

            ViewBag.Semesters = new SelectList(
                semesters,
                "Id",
                "DisplayName"
            );

            ViewBag.Classrooms = new SelectList(
                classrooms,
                "Id",
                "DisplayName"
            );
        }
        [HttpGet]
        public async Task<IActionResult> CreateCourseSection()
        {
            await LoadCourseSectionDropdowns();

            return View(
                new CreateCourseSectionViewModel()
            );
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCourseSection(CreateCourseSectionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCourseSectionDropdowns();

                return View(model);
            }

            try
            {
                await _adminCRUD
                    .CreateCourseSectionAsync(model);

                TempData["Success"] =
                    "Course section created successfully!";

                return RedirectToAction("CourseSection");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    "",
                    ex.Message
                );

                await LoadCourseSectionDropdowns();

                return View(model);
            }
        }
        [HttpGet]
        public async Task<IActionResult> EditCourseSection(int id)
        {
            var section =
                await _adminCRUD.GetCourseSectionByIdAsync(id);

            if (section == null)
            {
                TempData["Error"] ="Course section not found!";
                return RedirectToAction("CourseSection");
            }
            var model =_mapper.Map<EditCourseSectionViewModel>(section);
            await LoadCourseSectionDropdowns();
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCourseSection(EditCourseSectionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCourseSectionDropdowns();

                return View(model);
            }

            try
            {
                await _adminCRUD
                    .UpdateCourseSectionAsync(model);

                TempData["Success"] =
                    "Course section updated successfully!";

                return RedirectToAction("CourseSection");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    "",
                    ex.Message
                );

                await LoadCourseSectionDropdowns();

                return View(model);
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCourseSection(int id)
        {
            try
            {
                await _adminCRUD
                    .DeleteCourseSectionAsync(id);

                TempData["Success"] =
                    "Course section deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("CourseSection");
        }
        [HttpGet]
        public async Task<IActionResult> CourseSectionDetails(int id)
        {
            var section =
                await _adminCRUD.GetCourseSectionByIdAsync(id);

            if (section == null)
            {
                TempData["Error"] =
                    "Course section not found!";

                return RedirectToAction("CourseSection");
            }

            var model = _mapper.Map<CourseSectionViewModel>(
                section
            );

            return View(model);
        }
        //====================================

        public async Task<IActionResult> Enrollment()
        {
            var enrollments = await _adminCRUD.GetAllEnrollmentAsync();

            return View(enrollments);
        }
        private async Task LoadEnrollmentDropdowns()
        {
            var students = await _adminCRUD.GetAllStudentAsync();

            var sections =await _adminCRUD.GetCourseSectionDropdownAsync();

            ViewBag.Students = new SelectList(
                students,
                "Id",
                "Name"
            );

            ViewBag.CourseSections = new SelectList(
                sections,
                "Id",
                "DisplayName"
            );
        }
        [HttpGet]
        public async Task<IActionResult> CreateEnrollment()
        {
            var model = new CreateEnrollmentViewModel();

            var students = await _adminCRUD.GetAllStudentAsync();

            var sections =
                await _adminCRUD.GetCourseSectionDropdownAsync();

            ViewBag.Students = new SelectList(
                students,
                "Id",
                "Name"
            );

            ViewBag.CourseSections = new SelectList(
                sections,
                "Id",
                "DisplayName"
            );

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> CreateEnrollment(CreateEnrollmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadEnrollmentDropdowns();

                return View(model);
            }

            try
            {
                await _adminCRUD.CreateEnrollmentAsync(model);

                TempData["Success"] =
                    "Enrollment created successfully!";

                return RedirectToAction("Enrollment");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                await LoadEnrollmentDropdowns();

                return View(model);
            }
        }
        [HttpGet]
        public async Task<IActionResult> EditEnrollment(int id)
        {
            var enrollment = await _context.Enrollment
                    .FirstOrDefaultAsync(e =>
                        e.Id == id &&
                        !e.IsDeleted
                    );
            if (enrollment == null)
            {
                TempData["Error"] = "Enrollment not found.";

                return RedirectToAction("Enrollment");
            }

            var model = _mapper.Map<EditEnrollmentViewModel>(enrollment);

            await LoadEnrollmentDropdowns();

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> EditEnrollment(EditEnrollmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadEnrollmentDropdowns();

                return View(model);
            }

            try
            {
                await _adminCRUD.UpdateEnrollmentAsync(model);

                TempData["Success"] =
                    "Enrollment updated successfully!";

                return RedirectToAction("Enrollment");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                await LoadEnrollmentDropdowns();

                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            try
            {
                await _adminCRUD.DeleteEnrollmentAsync(id);

                TempData["Success"] =
                    "Enrollment deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Enrollment");
        }
        //===========================================


        public async Task<IActionResult> Semester()
        {
            var semesters =
                await _adminCRUD.GetAllSemesterAsync();

            return View(semesters);
        }
        [HttpGet]
        public IActionResult CreateSemester()
        {
            var model = new CreateSemesterViewModel();

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> CreateSemester(CreateSemesterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _adminCRUD.CreateSemesterAsync(model);

                TempData["Success"] =
                    "Semester created successfully!";

                return RedirectToAction("Semester");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditSemester(int id)
        {
            var model =
                await _adminCRUD.GetSemesterForEditAsync(id);

            if (model == null)
            {
                TempData["Error"] = "Semester not found.";

                return RedirectToAction("Semester");
            }

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> EditSemester(EditSemesterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _adminCRUD.UpdateSemesterAsync(model);

                TempData["Success"] =
                    "Semester updated successfully!";

                return RedirectToAction("Semester");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(model);
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteSemester(int id)
        {
            try
            {
                await _adminCRUD.DeleteSemesterAsync(id);

                TempData["Success"] =
                    "Semester deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Semester");
        }
        //======================================================
        public async Task<IActionResult> Classroom()
        {
            var classrooms = await _adminCRUD.GetAllClassroomAsync();

            return View(classrooms);
        }

        [HttpGet]
        public IActionResult CreateClassroom()
        {
            return View(new CreateClassroomViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> CreateClassroom(CreateClassroomViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                await _adminCRUD.CreateClassroomAsync(model);

                TempData["Success"] = "Classroom created successfully!";

                return RedirectToAction("Classroom");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(model);
            }
        }
        [HttpGet]
        public async Task<IActionResult> EditClassroom(int id)
        {
            var model = await _adminCRUD.GetClassroomForEditAsync(id);

            if (model == null)
            {
                TempData["Error"] = "Classroom not found.";

                return RedirectToAction("Classroom");
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditClassroom(EditClassroomViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                await _adminCRUD.UpdateClassroomAsync(model);

                TempData["Success"] = "Classroom updated successfully!";

                return RedirectToAction("Classroom");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(model);
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteClassroom(int id)
        {
            try
            {
                await _adminCRUD.DeleteClassroomAsync(id);

                TempData["Success"] = "Classroom deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Classroom");
        }
        //==============================================

        public async Task<IActionResult> Dashboard()
        {
            var dashboard = await _adminCRUD.GetDashboardDataAsync();

            return View(dashboard);
        }
        //==================================================
        public async Task<IActionResult> Admins()
        {
            var admins = await _adminCRUD.GetAllAdminsAsync();

            return View(admins);
        }
        public async Task<IActionResult> AdminDetails(int id)
        {
            var admin = await _adminCRUD.GetAdminByIdAsync(id);

            if (admin == null)
            {
                return NotFound();
            }

            return View(admin);
        }
        [HttpGet]
        public IActionResult AddAdmin()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAdmin(CreateAdminViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool result = await _adminCRUD.AddAdminAsync(model);

            if (!result)
            {
                ModelState.AddModelError(
                    "Email",
                    "An admin with this email already exists."
                );

                return View(model);
            }

            return RedirectToAction(nameof(Admins));
        }

        [HttpGet]
        public async Task<IActionResult> EditAdmin(int id)
        {
            var admin = await _adminCRUD.GetAdminByIdAsync(id);

            if (admin == null)
            {
                return NotFound();
            }

            var model = new EditAdminViewModel
            {
                Id = admin.Id,
                Name = admin.Name,
                Email = admin.Email,
                CurrentImage = admin.Image
            };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAdmin(EditAdminViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool result = await _adminCRUD.UpdateAdminAsync(model);

            if (!result)
            {
                ModelState.AddModelError(
                    "Email",
                    "An admin with this email already exists."
                );

                return View(model);
            }

            return RedirectToAction(nameof(Admins));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAdmin(int id)
        {
            bool result = await _adminCRUD.DeleteAdminAsync(id);

            if (!result)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Admins));
        }
        //===============================================
        public async Task<IActionResult> Profile(int id)
        {
            var admin = await _adminCRUD.GetAdminProfileAsync(id);

            if (admin == null)
                return NotFound();

            return View(admin);
        }
        [HttpGet]
        public async Task<IActionResult> EditProfile(int id)
        {
            var admin = await _adminCRUD.GetAdminProfileAsync(id);

            if (admin == null)
                return NotFound();

            var model = new EditAdminProfileViewModel
            {
                Id = admin.Id,
                Name = admin.Name,
                Email = admin.Email,
                CurrentImage = admin.Image
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(EditAdminProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool result =
                await _adminCRUD.UpdateAdminProfileAsync(model);

            if (!result)
            {
                ModelState.AddModelError(
                    "Email",
                    "An admin with this email already exists."
                );

                return View(model);
            }

            return RedirectToAction(
                nameof(Profile),
                new { id = model.Id }
            );
        }


        ////==============================================
        ///
        ////done
        //public async Task<IActionResult> Courses()//Admin/Student
        //{
        //    var course = await _context.Courses.Include(d => d.Department).ToListAsync();

        //    return View(course);
        //}
        //public async Task<IActionResult> CreateCourse()
        //{

        //    CourseViewModel vm = new CourseViewModel();
        //    //2.take the departments from DB
        //    var dep = await _context.Departments.ToListAsync();
        //    SelectList departments = new(dep, "Id", "DepartmentName");
        //    ViewBag.Departments = departments;
        //    return View(vm);
        //}
        //public async Task<IActionResult> CreateCourseDB(CourseViewModel newCource)
        //{

        //    if (!ModelState.IsValid)//validation in server side 
        //    {
        //        var dep = await _context.Departments.ToListAsync();
        //        SelectList departments = new(dep, "Id", "DepartmentName");
        //        ViewBag.Departments = departments;

        //        return View("CreateInstructor", newCource);
        //    }
        //    Course crtCourse = new()
        //    {
        //        Title = newCource.Title,
        //        Code = newCource.Code,
        //        Credits = newCource.Credits,
        //        DepartmentId = newCource.DepartmentId

        //    };
        //    await _context.Courses.AddAsync(crtCourse);
        //    await _context.SaveChangesAsync();
        //    TempData["Sucess"] = "Course Created successfully! ";

        //    return RedirectToAction("Courses");
        //}

        //public async Task<IActionResult> DeleteCourse(int id)
        //{
        //    var delCourse = await _context.Courses.FirstOrDefaultAsync(s => s.Id == id);
        //    if (delCourse != null)
        //    {
        //        _context.Courses.Remove(delCourse);
        //        await _context.SaveChangesAsync();
        //        TempData["Sucess"] = "Course Deleted successfully! ";
        //        return RedirectToAction("Courses");


        //    }
        //    else
        //    {
        //        TempData["Error"] = "Error!!!! ";

        //        return RedirectToAction("Courses");
        //    }
        //}

        //public async Task<IActionResult> EditCourse(int id)
        //{
        //    var dep = await _context.Departments.ToListAsync();
        //    SelectList departments = new(dep, "Id", "DepartmentName");
        //    ViewBag.Departments = departments;
        //    var c = await _context.Courses.FirstOrDefaultAsync(x => x.Id == id);
        //    var model = new CourseViewModel
        //    {
        //        Title = c.Title,
        //        Code = c.Code,
        //        Credits = c.Credits,
        //        DepartmentId = c.DepartmentId
        //    };
        //    return View(model);
        //}
        //public async Task<IActionResult> EditCourseDB(CourseViewModel c)
        //{
        //    if (!ModelState.IsValid)//validation in server side 
        //    {
        //        var dep = await _context.Departments.ToListAsync();
        //        SelectList departments = new(dep, "Id", "DepartmentName");
        //        ViewBag.Departments = departments;

        //        return View("EditInstructor", c);
        //    }
        //    var oldCourse = await _context.Courses.FirstOrDefaultAsync(x => x.Id == c.Id);
        //    if (oldCourse != null)
        //    {


        //        oldCourse.Title = c.Title;
        //        oldCourse.Code = c.Code;
        //        oldCourse.Credits = c.Credits;
        //        oldCourse.DepartmentId = c.DepartmentId;
        //        await _context.SaveChangesAsync();
        //        TempData["Sucess"] = "Course Edited successfully! ";

        //        return RedirectToAction("Courses");



        //    }
        //    else
        //    {
        //        TempData["Error"] = "Error!!!! ";

        //        return RedirectToAction("Courses");

        //    }
        //}

        ////========================================================


        //public async Task<IActionResult> Departments()//Admin/Student
        //{
        //    var Dep = await _context.Departments.ToListAsync();

        //    return View(Dep);
        //}
        //public async Task<IActionResult> CreateDepartment()
        //{

        //    DepartmentViewModel vm = new DepartmentViewModel();

        //    return View(vm);
        //}
        //public async Task<IActionResult> CreateDepartmentDB(DepartmentViewModel newDep)
        //{

        //    if (!ModelState.IsValid)//validation in server side 
        //    {

        //        return View("CreateDepartment", newDep);
        //    }
        //    Department crtDep = new()
        //    {
        //        DepartmentName=newDep.DepartmentName,
        //        Location=newDep.Location

        //    };
        //    await _context.Departments.AddAsync(crtDep);
        //    await _context.SaveChangesAsync();
        //    TempData["Sucess"] = "Department Created successfully! ";

        //    return RedirectToAction("Departments");
        //}

        //public async Task<IActionResult> DeleteDepartment(int id)
        //{
        //    var delDep = await _context.Departments.FirstOrDefaultAsync(s => s.Id == id);
        //    if (delDep != null)
        //    {
        //        _context.Departments.Remove(delDep);
        //        await _context.SaveChangesAsync();
        //        TempData["Sucess"] = "Department Deleted successfully! ";
        //        return RedirectToAction("Departments");


        //    }
        //    else
        //    {
        //        TempData["Error"] = "Error!!!! ";

        //        return RedirectToAction("Departments");
        //    }
        //}

        //public async Task<IActionResult> EditDepartment(int id)
        //{

        //    var d = await _context.Departments.FirstOrDefaultAsync(x => x.Id == id);
        //    var model = new DepartmentViewModel
        //    {
        //        DepartmentName=d.DepartmentName, 
        //        Location=d.Location
        //    };
        //    return View(model);
        //}
        //public async Task<IActionResult> EditDepartmentDB(DepartmentViewModel d)
        //{
        //    if (!ModelState.IsValid)//validation in server side 
        //    {


        //        return View("EditDepartment", d);
        //    }
        //    var oldDep = await _context.Departments.FirstOrDefaultAsync(x => x.Id == d.Id);
        //    if (oldDep != null)
        //    {


        //        oldDep.DepartmentName = d.DepartmentName;
        //        oldDep.Location = d.Location;

        //        await _context.SaveChangesAsync();
        //        TempData["Sucess"] = "Department Edited successfully! ";

        //        return RedirectToAction("Departments");



        //    }
        //    else
        //    {
        //        TempData["Error"] = "Error!!!! ";

        //        return RedirectToAction("Departments");

        //    }
        //}
        ////========================================================

        //public async Task<IActionResult> CourseSection()//Admin/Student
        //{
        //    var courseSection = await _context.CourseSections.Include(x=> x.Course).Include(i=>i.Instructor).ToListAsync();

        //    return View(courseSection);
        //}
        //public async Task<IActionResult> CreateCourseSection()
        //{
        //    CourseSectionViewModel model = new CourseSectionViewModel();
        //    var cour=await _context.Courses.ToListAsync();
        //    var inst= await _context.Instructors.ToListAsync();
        //    SelectList cources = new(cour, "Id", "Title");
        //    ViewBag.Courses= cources;

        //    SelectList instructor = new(inst, "Id", "Name");
        //    ViewBag.Instructors= instructor;

        //    return View(model);
        //}
        //public async Task<IActionResult> CreateCourseSectionDB(CourseSectionViewModel newCource)
        //{

        //    if (!ModelState.IsValid)//validation in server side 
        //    {
        //        var cour = await _context.Courses.ToListAsync();
        //        var inst = await _context.Instructors.ToListAsync();
        //        SelectList cources = new(cour, "Id", "Title");
        //        ViewBag.Courses = cources;

        //        SelectList instructor = new(inst, "Id", "Name");
        //        ViewBag.Instructors = instructor;

        //        return View("CreateCourseSection", newCource);
        //    }
        //    CourseSection crtCourse = new()
        //    {
        //        InstructorId=newCource.InstructorId,
        //        CourseId=newCource.CourseId,
        //        //Semester=newCource.Semester,
        //        //AcademicYear=newCource.AcademicYear,
        //        Capacity=newCource.Capacity


        //    };
        //    await _context.CourseSections.AddAsync(crtCourse);
        //    await _context.SaveChangesAsync();
        //    TempData["Sucess"] = "Course Section Created successfully! ";

        //    return RedirectToAction("CourseSection");
        //}

        //public async Task<IActionResult> DeleteCourseSection(int id)
        //{
        //    var delCourse = await _context.CourseSections.FirstOrDefaultAsync(s => s.Id == id);
        //    if (delCourse != null)
        //    {
        //        _context.CourseSections.Remove(delCourse);
        //        await _context.SaveChangesAsync();
        //        TempData["Sucess"] = "Course Section Deleted successfully! ";
        //        return RedirectToAction("CourseSection");


        //    }
        //    else
        //    {
        //        TempData["Error"] = "Error!!!! ";

        //        return RedirectToAction("CourseSection");
        //    }
        //}

        //public async Task<IActionResult> EditCourseSection(int id)
        //{
        //    var cour = await _context.Courses.ToListAsync();
        //    var inst = await _context.Instructors.ToListAsync();
        //    SelectList cources = new(cour, "Id", "Title");
        //    ViewBag.Courses = cources;

        //    SelectList instructor = new(inst, "Id", "Name");
        //    ViewBag.Instructors = instructor;
        //    var newCource = await _context.CourseSections.FirstOrDefaultAsync(x => x.Id == id);
        //    var model = new CourseSectionViewModel
        //    {
        //        InstructorId = newCource.InstructorId,
        //        CourseId = newCource.CourseId,
        //        //Semester = newCource.Semester,
        //        //AcademicYear = newCource.AcademicYear,
        //        Capacity = newCource.Capacity

        //    };
        //    return View(model);
        //}
        //public async Task<IActionResult> EditCourseSectionDB(CourseSectionViewModel c)
        //{
        //    if (!ModelState.IsValid)//validation in server side 
        //    {
        //        var cour = await _context.Courses.ToListAsync();
        //        var inst = await _context.Instructors.ToListAsync();
        //        SelectList cources = new(cour, "Id", "Title");
        //        ViewBag.Courses = cources;

        //        SelectList instructor = new(inst, "Id", "Name");
        //        ViewBag.Instructors = instructor;

        //        return View("EditCourseSection", c);
        //    }
        //    var oldCourse = await _context.CourseSections.FirstOrDefaultAsync(x => x.Id == c.Id);
        //    if (oldCourse != null)
        //    {


        //        oldCourse.InstructorId = c.InstructorId;
        //        oldCourse.CourseId = c.CourseId;
        //        //oldCourse.Semester = c.Semester;
        //        //oldCourse.AcademicYear = c.AcademicYear;
        //        oldCourse.Capacity = c.Capacity;
        //        await _context.SaveChangesAsync();
        //        TempData["Sucess"] = "Course Section Edited successfully! ";

        //        return RedirectToAction("CourseSection");



        //    }
        //    else
        //    {
        //        TempData["Error"] = "Error!!!! ";

        //        return RedirectToAction("CourseSection");

        //    }
        //}

        ////======================================================

        //public async Task<IActionResult> Enrollments()//Admin/Student
        //{
        //    var Enrollment = await _context.Enrollment.Include(s => s.Student).Include(c => c.CourseSection).ThenInclude(c => c.Course).Include(i => i.CourseSection).ThenInclude(i => i.Instructor).ToListAsync();

        //    return View(Enrollment);
        //}




        //public async Task<IActionResult> DeleteEnrollment(int id)
        //{
        //    var delEnroll = await _context.Enrollment.FirstOrDefaultAsync(s => s.Id == id);
        //    if (delEnroll != null)
        //    {
        //        _context.Enrollment.Remove(delEnroll);
        //        await _context.SaveChangesAsync();
        //        TempData["Sucess"] = "Enrollment  Deleted successfully! ";
        //        return RedirectToAction("Enrollments");


        //    }
        //    else
        //    {
        //        TempData["Error"] = "Error!!!! ";

        //        return RedirectToAction("Enrollments");
        //    }
        //}

        //public async Task<IActionResult> EditEnrollment(int id)
        //{
        //    var enrollment = await _context.Enrollment.Include(s => s.Student).Include(x => x.CourseSection).ThenInclude(c => c.Course).Include(x => x.CourseSection).ThenInclude(i => i.Instructor).FirstOrDefaultAsync(e=>e.Id==id);
        //    if (enrollment == null)
        //    {
        //        TempData["Erorr"] = "Not found enrollment!! ";
        //    }
        //    var model = new EnrollmentViewModel
        //    {
        //        StudentName=enrollment.Student.Name,
        //        InstructorName=enrollment.CourseSection.Instructor.Name,
        //        CourseName=enrollment.CourseSection.Course.Title,
        //        Grade=enrollment.Grade,
        //        Status=enrollment.Status

        //    };

        //    return View(model);
        //}
        //public async Task<IActionResult> EditEnrollmentDB(EnrollmentViewModel c)
        //{
        //    if (!ModelState.IsValid)//validation in server side 
        //    {


        //        return View("EditEnrollment", c);
        //    }
        //    var old=await _context.Enrollment.FirstOrDefaultAsync(x=>x.Id==c.Id);
        //    if (old != null)
        //    {
        //        old.Grade = c.Grade;
        //        old.Status = c.Status;
        //        await _context.SaveChangesAsync();
        //        TempData["Sucess"] = "Enrollment Edited successfully! ";

        //        return RedirectToAction("Enrollments");

        //    }

        //    else
        //    {
        //        TempData["Error"] = "Error!!!! ";

        //        return RedirectToAction("Enrollments");

        //    }
        //}

        ////============================================================

        //public async Task<IActionResult> StudentDetails(int id)
        //{
        //    var student = await _context.Students
        //        .Include(s => s.Department)
        //        .Include(s => s.Enrollments)
        //            .ThenInclude(e => e.CourseSection).ThenInclude(c=>c.Course)
        //        .Include(s => s.Enrollments)
        //            .ThenInclude(e => e.CourseSection).ThenInclude(i=>i.Instructor)
        //        .FirstOrDefaultAsync(s => s.Id == id);

        //    if (student == null)
        //    {
        //        TempData["Error"] = "Student not found!";
        //        return RedirectToAction("Student");
        //    }

        //    var enrollments = student.Enrollments
        //        .Where(e => !e.IsDeleted)
        //        .ToList();

        //    var model = new StudentDetailsViewModel
        //    {
        //        Id = student.Id,
        //        Name = student.Name,
        //        Email = student.Email,
        //        Major = student.Major,
        //        GPA = student.GPA,

        //        DepartmentName = student.Department?.DepartmentName
        //                         ?? "Not Assigned",

        //        TotalCourses = enrollments.Count,

        //        CompletedCourses = enrollments.Count(
        //            e => e.Status == "Completed"
        //        ),

        //        CurrentCourses = enrollments.Count(
        //            e => e.Status == "In Progress"
        //        ),

        //        Enrollments = enrollments
        //    };

        //    return View(model);
        //}
        ////==========================================
        //public async Task<IActionResult> InstructorDetails(int id)
        //{
        //    var instructor = await _context.Instructors
        //        .Include(i => i.Department)
        //        .Include(i => i.CourseSections)
        //            .ThenInclude(cs => cs.Course)
        //        .FirstOrDefaultAsync(i => i.Id == id);

        //    if (instructor == null)
        //    {
        //        TempData["Error"] = "Instructor not found!";
        //        return RedirectToAction("Instructors");
        //    }

        //    var sections = instructor.CourseSections
        //        .Where(cs => !cs.IsDeleted)
        //        .ToList();

        //    var courseIds = sections
        //        .Select(cs => cs.CourseId)
        //        .ToList();

        //    var enrollments = await _context.Enrollment
        //        .Include(e => e.Student)
        //        .Include(e => e.CourseSection).ThenInclude(c=>c.Course)
        //        .Where(e => courseIds.Contains(e.CourseSection.CourseId)
        //                 && !e.IsDeleted)
        //        .ToListAsync();

        //    var model = new InstructorDetailsViewModel
        //    {
        //        Id = instructor.Id,
        //        Name = instructor.Name,
        //        Email = instructor.Email,
        //        OfficeNumber = instructor.OfficeNumber,
        //        HireDate = instructor.HireDate,

        //        DepartmentName = instructor.Department?.DepartmentName
        //                         ?? "Not Assigned",

        //        CoursesTeaching = sections
        //            .Select(s => s.CourseId)
        //            .Distinct()
        //            .Count(),

        //        TotalSections = sections.Count,

        //        TotalStudents = enrollments
        //            .Select(e => e.StudentId)
        //            .Distinct()
        //            .Count(),

        //        Sections = sections,

        //        Enrollments = enrollments
        //    };

        //    return View(model);
        //}
        ////=================================================
        //public async Task<IActionResult> Dashboard()
        //{
        //    var model = new DashboardViewModel
        //    {
        //        TotalStudents = await _context.Students
        //            .CountAsync(s => !s.IsDeleted),

        //        TotalInstructors = await _context.Instructors
        //            .CountAsync(i => !i.IsDeleted),

        //        TotalCourses = await _context.Courses
        //            .CountAsync(c => !c.IsDeleted),

        //        TotalDepartments = await _context.Departments
        //            .CountAsync(d => !d.IsDeleted),

        //        TotalEnrollments = await _context.Enrollment
        //            .CountAsync(e => !e.IsDeleted),

        //        TotalCourseSections = await _context.CourseSections
        //            .CountAsync(cs => !cs.IsDeleted)
        //    };


        //    // Students by Department

        //    model.StudentsByDepartment =
        //        await _context.Students

        //        .Where(s => !s.IsDeleted)

        //        .Include(s => s.Department)

        //        .GroupBy(s => s.Department.DepartmentName)

        //        .Select(g => new DepartmentStatistic
        //        {
        //            DepartmentName = g.Key,

        //            StudentCount = g.Count()
        //        })

        //        .OrderByDescending(x => x.StudentCount)

        //        .ToListAsync();


        //    // Enrollments by Status

        //    model.EnrollmentsByStatus =
        //        await _context.Enrollment

        //        .Where(e => !e.IsDeleted)

        //        .GroupBy(e => e.Status)

        //        .Select(g => new EnrollmentStatistic
        //        {
        //            Status = g.Key,

        //            Count = g.Count()
        //        })

        //        .ToListAsync();


        //    return View(model);
        //}

        //public IActionResult Student()//Admin/Student
        //{
        //    var student=SchoolData.Students;
        //    ViewBag.PageTitle = "All Students...";
        //    ViewData["Desc"] = "Manage and view all registered students...";

        //    ViewBag.PageTotStudent =student.Count;


        //    return View(student);
        //}



        //public IActionResult Instructor()
        //{
        //    var Instructors = SchoolData.Instructors;

        //    return View("Instructors", Instructors);
        //}

        //public IActionResult CreateStudent() { 


        //    return View();
        //}
        //public IActionResult CreateStudentDB(Student newStud)
        //{

        //    newStud.Id =SchoolData.Students.Max(p=>p.Id+1);
        //    SchoolData.Students.Add(newStud);
        //    return RedirectToAction("Student");
        //}
        //public IActionResult DeleteStudent(int id )
        //{
        //    var delStud=SchoolData.GetStudentById(id);
        //    if (delStud != null) { 
        //        SchoolData.Students.Remove(delStud);
        //        return RedirectToAction("Student");


        //    }
        //    else
        //    {
        //        return View("Student");
        //    }
        //}
        //public IActionResult EditStudent(int id)
        //{
        //    var s=SchoolData.GetStudentById(id);
        //    return View(s);
        //}
        //public IActionResult EditStudentDB(Student s)
        //{
        //    SchoolData.UpdateStudent(s);
        //    return RedirectToAction("Student");
        //}

    }
}
