using etrakbe.Model.Entities;
using etrakbe.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace etrakbenet.Controllers
{
    [Authorize]
    [Route("api/merge-user")]
    [ApiController]
    public class MergeUserController : ControllerBase
    {
        private readonly IMergeUserService _mergeUserService;

        public MergeUserController(IMergeUserService mergeUserService)
        {
            _mergeUserService = mergeUserService;
        }

        [HttpGet("candidates")]
        public async Task<IActionResult> GetCandidates([FromQuery] string orgId)
        {
            if (string.IsNullOrEmpty(orgId))
            {
                return BadRequest(new { isSuccess = false, message = "Organization ID is required." });
            }

            try
            {
                var result = await _mergeUserService.GetCandidatesAsync(orgId);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { isSuccess = false, message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { isSuccess = false, message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { isSuccess = false, message = "An unexpected error occurred while fetching candidate list." });
            }
        }

        [HttpGet("details/{userId}")]
        public async Task<IActionResult> GetDetails(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return BadRequest(new { isSuccess = false, message = "User ID is required." });
            }

            try
            {
                var result = await _mergeUserService.GetUserDetailsAsync(userId);
                if (result == null)
                {
                    return NotFound(new { isSuccess = false, message = "User not found." });
                }
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { isSuccess = false, message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { isSuccess = false, message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { isSuccess = false, message = "An unexpected error occurred while fetching user details." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ExecuteMerge([FromBody] ExecuteMergeRequestDto request)
        {
            if (request == null || request.MergedData == null)
            {
                return BadRequest(new { isSuccess = false, message = "Invalid merge request payload." });
            }

            if (string.IsNullOrEmpty(request.UserOneId) || string.IsNullOrEmpty(request.UserTwoId))
            {
                return BadRequest(new { isSuccess = false, message = "Source User IDs are required." });
            }

            try
            {
                var isSuccess = await _mergeUserService.ExecuteMergeAsync(request);
                if (isSuccess)
                {
                    return Ok(new { isSuccess = true, message = "Accounts merged successfully." });
                }
                return BadRequest(new { isSuccess = false, message = "Failed to merge user accounts." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { isSuccess = false, message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { isSuccess = false, message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { isSuccess = false, message = "An unexpected error occurred during user merge operation." });
            }
        }
    }
}
