using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.API.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.RequestModels;
using PRN232.LMS.Services.Models.ResponseModels;

namespace PRN232.LMS.API.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;
        public StudentsController(IStudentService service) => _service = service;

        /// <summary>Get student by ID</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<StudentDetailResponse>), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound(ApiResponse<StudentDetailResponse>.Fail($"Student {id} not found", new[] { $"No student exists with id {id}." }));
            return Ok(ApiResponse<StudentDetailResponse>.Ok(result));
        }

        /// <summary>Get list students with search, sort, paging</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<StudentResponse>>), 200)]
        public async Task<IActionResult> GetList([FromQuery] PagedQuery query)
        {
            var result = await _service.GetListAsync(query.Search, query.Sort ?? "studentId", query.Page, query.Size);
            result.SetFieldsAndExpand(query.Fields, query.Expand);
            return Ok(ApiResponse<PagedResponse<StudentResponse>>.Ok(result));
        }

        /// <summary>Get students in a semester</summary>
        [HttpGet("/api/semesters/{semesterId:int}/students")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<StudentResponse>>), 200)]
        public async Task<IActionResult> GetBySemester(int semesterId, [FromQuery] PagedQuery query)
        {
            var result = await _service.GetListAsync(query.Search, query.Sort ?? "studentId", query.Page, query.Size, semesterId);
            result.SetFieldsAndExpand(query.Fields, query.Expand);
            return Ok(ApiResponse<PagedResponse<StudentResponse>>.Ok(result));
        }

        /// <summary>Get students in a course</summary>
        [HttpGet("/api/courses/{courseId:int}/students")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<StudentResponse>>), 200)]
        public async Task<IActionResult> GetByCourse(int courseId, [FromQuery] PagedQuery query)
        {
            var result = await _service.GetListAsync(query.Search, query.Sort ?? "studentId", query.Page, query.Size, null, courseId);
            result.SetFieldsAndExpand(query.Fields, query.Expand);
            return Ok(ApiResponse<PagedResponse<StudentResponse>>.Ok(result));
        }

        /// <summary>Get students in a course inside a semester</summary>
        [HttpGet("/api/semesters/{semesterId:int}/courses/{courseId:int}/students")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<StudentResponse>>), 200)]
        public async Task<IActionResult> GetBySemesterCourse(int semesterId, int courseId, [FromQuery] PagedQuery query)
        {
            var result = await _service.GetListAsync(query.Search, query.Sort ?? "studentId", query.Page, query.Size, semesterId, courseId);
            result.SetFieldsAndExpand(query.Fields, query.Expand);
            return Ok(ApiResponse<PagedResponse<StudentResponse>>.Ok(result));
        }

        /// <summary>Create new student</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<StudentResponse>), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] StudentRequest request)
        {
            var result = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.StudentId },
                ApiResponse<StudentResponse>.Ok(result, "Student created successfully"));
        }

        /// <summary>Update student</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<StudentResponse>), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(int id, [FromBody] StudentRequest request)
        {
            var result = await _service.UpdateAsync(id, request);
            if (result == null)
                return NotFound(ApiResponse<StudentResponse>.Fail($"Student {id} not found", new[] { $"No student exists with id {id}." }));
            return Ok(ApiResponse<StudentResponse>.Ok(result));
        }

        /// <summary>Delete student</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _service.GetByIdAsync(id);
            if (student == null)
                return NotFound(ApiResponse<object>.Fail($"Student {id} not found", new[] { $"No student exists with id {id}." }));

            if (student.EnrollmentCount > 0)
            {
                return Conflict(ApiResponse<object>.Fail("Cannot delete student because related enrollments exist", 
                    new[] { $"Student {id} has existing enrollments." }));
            }

            var ok = await _service.DeleteAsync(id);
            if (!ok)
                return NotFound(ApiResponse<object>.Fail($"Student {id} not found", new[] { $"No student exists with id {id}." }));
            return Ok(ApiResponse<object>.Ok(null, "Deleted successfully"));
        }
    }
}
