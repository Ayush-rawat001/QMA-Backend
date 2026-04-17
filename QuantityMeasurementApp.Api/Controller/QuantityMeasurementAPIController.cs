using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuantityMeasurementAppBusinessLayer.Interface;
using QuantityMeasurementAppModelLayer.DTOs;
using System.Security.Claims;

namespace QuantityMeasurementApp.Api.Controller
{
    [Authorize]
    
    [Route("api/[controller]")]
    [ApiController]
    public class QuantityMeasurementAPIController : ControllerBase
    {
        private readonly IQuantityMeasurementService _service;

        public QuantityMeasurementAPIController(IQuantityMeasurementService service)
        {
            _service = service;
        }

        // Extracts the authenticated user's Id from the JWT "sub" claim
        private int GetUserId()
        {
            var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
                   ?? User.FindFirstValue("sub");
            if (sub == null || !int.TryParse(sub, out var id))
                throw new UnauthorizedAccessException("User identity not found in token.");
            return id;
        }

        [HttpPost("compare")]
        public IActionResult Compare([FromBody] QuantityInputDTO input)
        {
            if (input.QuantityOne == null || input.QuantityTwo == null ||
                input.QuantityOne.Unit == null || input.QuantityTwo.Unit == null)
                return BadRequest("Invalid input. Please provide valid quantity and units.");

            var result = _service.Compare(input.QuantityOne, input.QuantityTwo, GetUserId());
            return Ok(result);
        }

        [HttpPost("add")]
        public IActionResult Add([FromBody] QuantityInputDTO input)
        {
            if (input.QuantityOne == null || input.QuantityTwo == null ||
                input.QuantityOne.Unit == null || input.QuantityTwo.Unit == null)
                return BadRequest("Invalid input. Please provide valid quantity and units.");

            var result = _service.Add(input.QuantityOne, input.QuantityTwo, GetUserId());
            return Ok(result);
        }

        [HttpPost("subtract")]
        public IActionResult Subtract([FromBody] QuantityInputDTO input)
        {
            if (input.QuantityOne == null || input.QuantityTwo == null ||
                input.QuantityOne.Unit == null || input.QuantityTwo.Unit == null)
                return BadRequest("Invalid input. Please provide valid quantity and units.");

            var result = _service.Subtract(input.QuantityOne, input.QuantityTwo, GetUserId());
            return Ok(result);
        }

     
[HttpPost("divide")]
public IActionResult Divide([FromBody] QuantityInputDTO input)
{
    try
    {
        if (input.QuantityTwo.Value == 0)
            return BadRequest("Divisor cannot be zero.");

        var result = _service.Divide(
            input.QuantityOne,
            input.QuantityTwo.Value,
            GetUserId()
        );

        return Ok(result);
    }
    catch (Exception ex)
    {
        return BadRequest(ex.Message); // ✅ instead of 500
    }
}

        [HttpGet("history")]
        public IActionResult GetHistory()
        {
            var history = _service.GetHistory(GetUserId());
            return Ok(history);
        }
    }
}
