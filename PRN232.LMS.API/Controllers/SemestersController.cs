using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.API.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.RequestModels;
using PRN232.LMS.Services.Models.ResponseModels;

namespace PRN232.LMS.API.Controllers
{
    [ApiController]
    [Route("api/semesters")]
    public class SemestersController : ControllerBase
    {
        private readonly ISemesterService _service;
        public SemestersController(ISemesterService service) => _service = service;

        /// <summary>Get semester by ID</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<SemesterDetailResponse>), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound(ApiResponse<SemesterDetailResponse>.Fail($"Semester {id} not found", new[] { $"No semester exists with id {id}." }));
            return Ok(ApiResponse<SemesterDetailResponse>.Ok(result));
        }

        /// <summary>Get list semesters with search, sort, paging</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<SemesterResponse>>), 200)]
        public async Task<IActionResult> GetList([FromQuery] PagedQuery query)
        {
            var result = await _service.GetListAsync(query.Search, query.Sort ?? "semesterId", query.Page, query.Size);
            result.SetFieldsAndExpand(query.Fields, query.Expand);
            return Ok(ApiResponse<PagedResponse<SemesterResponse>>.Ok(result));
        }

        /// <summary>Create new semester</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] SemesterRequest request)
        {
            var result = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.SemesterId },
                ApiResponse<SemesterResponse>.Ok(result, "Semester created successfully"));
        }

        /// <summary>Update semester</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(int id, [FromBody] SemesterRequest request)
        {
            var result = await _service.UpdateAsync(id, request);
            if (result == null)
                return NotFound(ApiResponse<SemesterResponse>.Fail($"Semester {id} not found", new[] { $"No semester exists with id {id}." }));
            return Ok(ApiResponse<SemesterResponse>.Ok(result));
        }

        /// <summary>Delete semester</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> Delete(int id)
        {
            var sem = await _service.GetByIdAsync(id);
            if (sem == null)
                return NotFound(ApiResponse<object>.Fail($"Semester {id} not found", new[] { $"No semester exists with id {id}." }));

            if (sem.CourseCount > 0)
            {
                return Conflict(ApiResponse<object>.Fail("Cannot delete semester because related courses exist", 
                    new[] { $"Semester {id} has existing courses." }));
            }

            var ok = await _service.DeleteAsync(id);
            if (!ok)
                return NotFound(ApiResponse<object>.Fail($"Semester {id} not found", new[] { $"No semester exists with id {id}." }));
            return Ok(ApiResponse<object>.Ok(null, "Deleted successfully"));
        }
    }
}
