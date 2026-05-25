using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.API.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.RequestModels;
using PRN232.LMS.Services.Models.ResponseModels;

namespace PRN232.LMS.API.Controllers
{
    [ApiController]
    [Route("api/courses")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _service;
        private readonly ISemesterService _semesterService;
        private readonly ISubjectService _subjectService;

        public CoursesController(ICourseService service, ISemesterService semesterService, ISubjectService subjectService)
        {
            _service = service;
            _semesterService = semesterService;
            _subjectService = subjectService;
        }

        /// <summary>Get course by ID</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CourseDetailResponse>), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound(ApiResponse<CourseDetailResponse>.Fail($"Course {id} not found", new[] { $"No course exists with id {id}." }));
            return Ok(ApiResponse<CourseDetailResponse>.Ok(result));
        }

        /// <summary>Get list courses with search, sort, paging</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<CourseResponse>>), 200)]
        public async Task<IActionResult> GetList([FromQuery] PagedQuery query)
        {
            var result = await _service.GetListAsync(query.Search, query.Sort ?? "courseId", query.Page, query.Size);
            result.SetFieldsAndExpand(query.Fields, query.Expand);
            return Ok(ApiResponse<PagedResponse<CourseResponse>>.Ok(result));
        }

        /// <summary>Get courses in a semester</summary>
        [HttpGet("/api/semesters/{semesterId:int}/courses")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<CourseResponse>>), 200)]
        public async Task<IActionResult> GetBySemester(
            int semesterId,
            [FromQuery] PagedQuery query)
        {
            var result = await _service.GetListAsync(query.Search, query.Sort ?? "courseId", query.Page, query.Size, semesterId);
            result.SetFieldsAndExpand(query.Fields, query.Expand);
            return Ok(ApiResponse<PagedResponse<CourseResponse>>.Ok(result));
        }

        /// <summary>Get courses for a subject</summary>
        [HttpGet("/api/subjects/{subjectId:int}/courses")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<CourseResponse>>), 200)]
        public async Task<IActionResult> GetBySubject(int subjectId, [FromQuery] PagedQuery query)
        {
            var result = await _service.GetListAsync(query.Search, query.Sort ?? "courseId", query.Page, query.Size, null, subjectId);
            result.SetFieldsAndExpand(query.Fields, query.Expand);
            return Ok(ApiResponse<PagedResponse<CourseResponse>>.Ok(result));
        }

        /// <summary>Create new course</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CourseResponse>), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] CourseRequest request)
        {
            if (await _semesterService.GetByIdAsync(request.SemesterId) == null)
            {
                return BadRequest(ApiResponse<CourseResponse>.Fail("Invalid request data", 
                    new Dictionary<string, string[]> { { "SemesterId", new[] { $"Semester {request.SemesterId} does not exist." } } }));
            }
            if (await _subjectService.GetByIdAsync(request.SubjectId) == null)
            {
                return BadRequest(ApiResponse<CourseResponse>.Fail("Invalid request data", 
                    new Dictionary<string, string[]> { { "SubjectId", new[] { $"Subject {request.SubjectId} does not exist." } } }));
            }
            var result = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.CourseId },
                ApiResponse<CourseResponse>.Ok(result, "Course created successfully"));
        }

        /// <summary>Update course</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CourseResponse>), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(int id, [FromBody] CourseRequest request)
        {
            var course = await _service.GetByIdAsync(id);
            if (course == null)
                return NotFound(ApiResponse<CourseResponse>.Fail($"Course {id} not found", new[] { $"No course exists with id {id}." }));

            if (await _semesterService.GetByIdAsync(request.SemesterId) == null)
            {
                return BadRequest(ApiResponse<CourseResponse>.Fail("Invalid request data", 
                    new Dictionary<string, string[]> { { "SemesterId", new[] { $"Semester {request.SemesterId} does not exist." } } }));
            }
            if (await _subjectService.GetByIdAsync(request.SubjectId) == null)
            {
                return BadRequest(ApiResponse<CourseResponse>.Fail("Invalid request data", 
                    new Dictionary<string, string[]> { { "SubjectId", new[] { $"Subject {request.SubjectId} does not exist." } } }));
            }

            var result = await _service.UpdateAsync(id, request);
            return Ok(ApiResponse<CourseResponse>.Ok(result));
        }

        /// <summary>Delete course</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _service.GetByIdAsync(id);
            if (course == null)
                return NotFound(ApiResponse<object>.Fail($"Course {id} not found", new[] { $"No course exists with id {id}." }));

            if (course.EnrollmentCount > 0)
            {
                return Conflict(ApiResponse<object>.Fail("Cannot delete course because related enrollments exist", 
                    new[] { $"Course {id} has existing enrollments." }));
            }

            var ok = await _service.DeleteAsync(id);
            if (!ok)
                return NotFound(ApiResponse<object>.Fail($"Course {id} not found", new[] { $"No course exists with id {id}." }));
            return Ok(ApiResponse<object>.Ok(null, "Deleted successfully"));
        }
    }
}
