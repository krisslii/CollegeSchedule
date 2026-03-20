using CollegeSchedule.DTO;
using CollegeSchedule.Services;
using Microsoft.AspNetCore.Mvc;

namespace CollegeSchedule.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleService _scheduleService;

        public ScheduleController(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        [HttpGet("group/{groupName}")]
        public async Task<ActionResult<List<ScheduleByDateDto>>> GetScheduleByGroup(
            string groupName,
            [FromQuery] DateTime start,
            [FromQuery] DateTime end)
        {
            try
            {
                var schedule = await _scheduleService.GetScheduleForGroup(groupName, start, end);
                return Ok(schedule);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("groups")]
        public async Task<ActionResult<List<GroupDto>>> GetAllGroups()
        {
            try
            {
                var groups = await _scheduleService.GetAllGroupsAsync();
                return Ok(groups);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}