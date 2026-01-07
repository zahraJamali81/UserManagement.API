using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.DTOs;
using UserManagement.Application.DTOs.Common;
using UserManagement.Application.DTOs.Reports;
using UserManagement.Application.Interfaces;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
        {
            var userId = await _userService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = userId },
                new { Id = userId }
            );
        }

        [HttpGet("GetById{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }

        [HttpGet("GetUsers")]
        public async Task<IActionResult> GetUsers([FromQuery] UserQueryDto query)
        {
            return Ok(await _userService.GetUsersAsync(query));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateUserDto dto)
        {
            if (dto == null || dto.Id <= 0)
                return BadRequest("Invalid user data.");

            var updated = await _userService.UpdateAsync(dto);

            if (!updated)
                return NotFound($"User with ID {dto.Id} not found.");

            return NoContent();
        }


        [HttpDelete("Delete{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid user ID.");

            var deleted = await _userService.DeleteAsync(id);

            if (!deleted)
                return NotFound($"User with ID {id} not found.");

            return NoContent(); 
        }



        [HttpDelete("DeleteRange")]
        public async Task<IActionResult> DeleteRange([FromBody] List<int> ids)
        {
            var count = await _userService.DeleteRangeAsync(ids);
            return Ok(new { DeletedCount = count });
        }

        [HttpPost("export/excel")]
        public async Task<IActionResult> ExportExcel([FromBody] UserExcelReportDto columns)
        {
            var file = await _userService.GenerateUsersExcelAsync(columns);

            return File(
                file,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"UsersReport-{DateTime.Now:yyyy-MM-dd-HHmm}.xlsx"
            );
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics([FromQuery] UserStatisticsFilterDto filter)
        {
            return Ok(await _userService.GetUserStatisticsAsync(filter));
        }
    }

}


