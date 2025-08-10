using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIMS.BDContext;
using SIMS.BDContext.Entity;
using SIMS.Models;
using SIMS.Service;

namespace SIMS.Controllers
{
    public class TeachingAssignmentController : Controller
    {
        private readonly Service_TeachingAssignment service_TeachingAssignment;
        private readonly Service_Class service_Class;
        private readonly Service_Teacher service_Teacher;
        private readonly Service_Course service_Course;
        private readonly Service_Semester service_Semester;
        private readonly SIMSDBContext sIMSDBContext;
        public TeachingAssignmentController(Service_TeachingAssignment service_TeachingAssignment, Service_Class service_Class, Service_Teacher service_Teacher, Service_Course service_Course, Service_Semester service_Semester, SIMSDBContext sIMSDBContext)
        {
            this.service_TeachingAssignment = service_TeachingAssignment;
            this.service_Class = service_Class;
            this.service_Teacher = service_Teacher;
            this.service_Course = service_Course;
            this.service_Semester = service_Semester;
            this.sIMSDBContext = sIMSDBContext;

        }
        public async Task<IActionResult> Index()
        {

            var Assignment = await service_TeachingAssignment.GetAllAssignmentsAsync();
            ViewBag.Semester = await service_Semester.GetAllSemestersAsync();
            //ViewBag.Classes = await service_Class.GetAllClassesAsync() ?? new List<Class>();
            //ViewBag.Teacher = await service_Teacher.GetAllTeachersAsync() ?? new List<Teacher>();
            //ViewBag.Course = await service_Course.GetAllCoursesAsync() ?? new List<Course>();

            return View(Assignment);
        }
        [HttpPost]
        public async Task<IActionResult> Create(TeachingAssignment model)
        {
            if (ModelState.IsValid)
            {
                var model1 = new TeachingAssignment
                {
                    SemesterID = model.SemesterID,
                    ClassID = model.ClassID,
                    TeacherID = model.TeacherID,
                    CourseID = model.CourseID

                };
                await service_TeachingAssignment.AddTeachingAssignmentAsync(model1);
                return RedirectToAction("Index");
            }
            ViewBag.Semester = await service_Semester.GetAllSemestersAsync() ?? new List<Semester>();
            var assignments = await service_TeachingAssignment.GetAllAssignmentsAsync() ?? new List<TeachingAssignment>();
            return View("Index", assignments);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(TeachingAssignment model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await service_TeachingAssignment.UpdateTeachingAssignmentAsync(model);
            return RedirectToAction("Index");
        }


        [HttpPost]
        public async Task<IActionResult> Delete(TeachingAssignment model)
        {
            await service_TeachingAssignment.DeleteTeachingAssignmentAsync(model.AssignmentID);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> StudentView(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            var assignment = await service_TeachingAssignment.GetTeachingAssignmentByIDAsync(id.Value);
            return View(assignment);
        }

        [HttpGet]
        public async Task<IActionResult> GetTypeBySemester(int semesterId)
        {
            var result = await service_TeachingAssignment.GetTeachingAssignmentByIDAsync(semesterId);

            if (result == null)
                return NotFound();

            return Json(result);
        }
    }
}
