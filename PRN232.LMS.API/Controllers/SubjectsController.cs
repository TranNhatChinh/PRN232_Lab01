using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.API.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.RequestModels;
using PRN232.LMS.Services.Models.ResponseModels;

namespace PRN232.LMS.API.Controllers
{
    [ApiController]
    [Route("api/subjects")]
    public class SubjectsController : ControllerBase
    {
        private readonly ISubjectService _service;
        public SubjectsController(ISubjectService service) => _service = service;

        /// <summary>Get subject by ID</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<SubjectDetailResponse>), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound(ApiResponse<SubjectDetailResponse>.Fail($"Subject {id} not found", new[] { $"No subject exists with id {id}." }));
            return Ok(ApiResponse<SubjectDetailResponse>.Ok(result));
        }

        /// <summary>Get list subjects with search, sort, paging</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<SubjectResponse>>), 200)]
        public async Task<IActionResult> GetList([FromQuery] PagedQuery query)
        {
            var result = await _service.GetListAsync(query.Search, query.Sort ?? "subjectId", query.Page, query.Size);
            result.SetFieldsAndExpand(query.Fields, query.Expand);
            return Ok(ApiResponse<PagedResponse<SubjectResponse>>.Ok(result));
        }

        /// <summary>Create new subject</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] SubjectRequest request)
        {
            var result = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.SubjectId },
                ApiResponse<SubjectResponse>.Ok(result, "Subject created successfully"));
        }

        /// <summary>Update subject</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(int id, [FromBody] SubjectRequest request)
        {
            var result = await _service.UpdateAsync(id, request);
            if (result == null)
                return NotFound(ApiResponse<SubjectResponse>.Fail($"Subject {id} not found", new[] { $"No subject exists with id {id}." }));
            return Ok(ApiResponse<SubjectResponse>.Ok(result));
        }

        /// <summary>Delete subject</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> Delete(int id)
        {
            var sub = await _service.GetByIdAsync(id);
            if (sub == null)
                return NotFound(ApiResponse<object>.Fail($"Subject {id} not found", new[] { $"No subject exists with id {id}." }));

            if (sub.Courses?.Count > 0)
            {
                return Conflict(ApiResponse<object>.Fail("Cannot delete subject because related courses exist", 
                    new[] { $"Subject {id} has existing courses." }));
            }

            var ok = await _service.DeleteAsync(id);
            if (!ok)
                return NotFound(ApiResponse<object>.Fail($"Subject {id} not found", new[] { $"No subject exists with id {id}." }));
            return Ok(ApiResponse<object>.Ok(null, "Deleted successfully"));
        }
    }
}
