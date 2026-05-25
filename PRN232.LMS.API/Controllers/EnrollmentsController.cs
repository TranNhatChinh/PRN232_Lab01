using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.API.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.RequestModels;
using PRN232.LMS.Services.Models.ResponseModels;

namespace PRN232.LMS.API.Controllers
{
    [ApiController]
    [Route("api/enrollments")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _service;
        private readonly IStudentService _studentService;
        private readonly ICourseService _courseService;

        public EnrollmentsController(IEnrollmentService service, IStudentService studentService, ICourseService courseService)
        {
            _service = service;
            _studentService = studentService;
            _courseService = courseService;
        }

        /// <summary>Get enrollment by ID</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound(ApiResponse<EnrollmentResponse>.Fail($"Enrollment {id} not found", new[] { $"No enrollment exists with id {id}." }));
            return Ok(ApiResponse<EnrollmentResponse>.Ok(result));
        }

        /// <summary>Get list enrollments with search, sort, paging</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<EnrollmentResponse>>), 200)]
        public async Task<IActionResult> GetList([FromQuery] PagedQuery query)
        {
            var result = await _service.GetListAsync(query.Search, query.Sort ?? "enrollmentId", query.Page, query.Size);
            result.SetFieldsAndExpand(query.Fields, query.Expand);
            return Ok(ApiResponse<PagedResponse<EnrollmentResponse>>.Ok(result));
        }

        /// <summary>Get enrollments in a semester</summary>
        [HttpGet("/api/semesters/{semesterId:int}/enrollments")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<EnrollmentResponse>>), 200)]
        public async Task<IActionResult> GetBySemester(
            int semesterId,
            [FromQuery] PagedQuery query)
        {
            var result = await _service.GetListAsync(query.Search, query.Sort ?? "studentName", query.Page, query.Size, semesterId);
            result.SetFieldsAndExpand(query.Fields, query.Expand);
            return Ok(ApiResponse<PagedResponse<EnrollmentResponse>>.Ok(result));
        }

        /// <summary>Get enrollments in a course</summary>
        [HttpGet("/api/courses/{id:int}/enrollments")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<EnrollmentResponse>>), 200)]
        public async Task<IActionResult> GetByCourse(
            int id,
            [FromQuery] PagedQuery query)
        {
            var result = await _service.GetListAsync(query.Search, query.Sort ?? "studentName", query.Page, query.Size, null, id);
            result.SetFieldsAndExpand(query.Fields, query.Expand);
            return Ok(ApiResponse<PagedResponse<EnrollmentResponse>>.Ok(result));
        }

        /// <summary>Get enrollments for a course inside a semester</summary>
        [HttpGet("/api/semesters/{semesterId:int}/courses/{courseId:int}/enrollments")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<EnrollmentResponse>>), 200)]
        public async Task<IActionResult> GetBySemesterCourse(
            int semesterId,
            int courseId,
            [FromQuery] PagedQuery query)
        {
            var result = await _service.GetListAsync(query.Search, query.Sort ?? "studentName", query.Page, query.Size, semesterId, courseId);
            result.SetFieldsAndExpand(query.Fields, query.Expand);
            return Ok(ApiResponse<PagedResponse<EnrollmentResponse>>.Ok(result));
        }

        /// <summary>Get enrollments of a student</summary>
        [HttpGet("/api/students/{studentId:int}/enrollments")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<EnrollmentResponse>>), 200)]
        public async Task<IActionResult> GetByStudent(
            int studentId,
            [FromQuery] PagedQuery query)
        {
            var result = await _service.GetListAsync(query.Search, query.Sort ?? "semesterName", query.Page, query.Size, null, null, studentId);
            result.SetFieldsAndExpand(query.Fields, query.Expand);
            return Ok(ApiResponse<PagedResponse<EnrollmentResponse>>.Ok(result));
        }

        /// <summary>Create new enrollment</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] EnrollmentRequest request)
        {
            if (await _studentService.GetByIdAsync(request.StudentId) == null)
            {
                return BadRequest(ApiResponse<EnrollmentResponse>.Fail("Invalid request data", 
                    new Dictionary<string, string[]> { { "StudentId", new[] { $"Student {request.StudentId} does not exist." } } }));
            }
            if (await _courseService.GetByIdAsync(request.CourseId) == null)
            {
                return BadRequest(ApiResponse<EnrollmentResponse>.Fail("Invalid request data", 
                    new Dictionary<string, string[]> { { "CourseId", new[] { $"Course {request.CourseId} does not exist." } } }));
            }

            var existing = await _service.GetListAsync(null, "enrollmentId", 1, 1, null, request.CourseId, request.StudentId);
            if (existing.Items.Any())
            {
                return BadRequest(ApiResponse<EnrollmentResponse>.Fail("Invalid request data", 
                    new Dictionary<string, string[]> { { "Enrollment", new[] { $"Student {request.StudentId} is already enrolled in course {request.CourseId}." } } }));
            }

            var result = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.EnrollmentId },
                ApiResponse<EnrollmentResponse>.Ok(result, "Enrollment created successfully"));
        }

        /// <summary>Update enrollment</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(int id, [FromBody] EnrollmentRequest request)
        {
            var enrollment = await _service.GetByIdAsync(id);
            if (enrollment == null)
                return NotFound(ApiResponse<EnrollmentResponse>.Fail($"Enrollment {id} not found", new[] { $"No enrollment exists with id {id}." }));

            if (await _studentService.GetByIdAsync(request.StudentId) == null)
            {
                return BadRequest(ApiResponse<EnrollmentResponse>.Fail("Invalid request data", 
                    new Dictionary<string, string[]> { { "StudentId", new[] { $"Student {request.StudentId} does not exist." } } }));
            }
            if (await _courseService.GetByIdAsync(request.CourseId) == null)
            {
                return BadRequest(ApiResponse<EnrollmentResponse>.Fail("Invalid request data", 
                    new Dictionary<string, string[]> { { "CourseId", new[] { $"Course {request.CourseId} does not exist." } } }));
            }

            var existing = await _service.GetListAsync(null, "enrollmentId", 1, 1, null, request.CourseId, request.StudentId);
            if (existing.Items.Cast<EnrollmentResponse>().Any(e => e.EnrollmentId != id))
            {
                return BadRequest(ApiResponse<EnrollmentResponse>.Fail("Invalid request data", 
                    new Dictionary<string, string[]> { { "Enrollment", new[] { $"Student {request.StudentId} is already enrolled in course {request.CourseId}." } } }));
            }

            var result = await _service.UpdateAsync(id, request);
            return Ok(ApiResponse<EnrollmentResponse>.Ok(result));
        }

        /// <summary>Delete enrollment</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _service.DeleteAsync(id);
            if (!ok)
                return NotFound(ApiResponse<object>.Fail($"Enrollment {id} not found", new[] { $"No enrollment exists with id {id}." }));
            return Ok(ApiResponse<object>.Ok(null, "Deleted successfully"));
        }
    }
}
