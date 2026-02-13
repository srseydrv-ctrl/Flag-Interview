using Microsoft.AspNetCore.Mvc;
using FeatureFlagEngine.Models;
using FeatureFlagEngine.Services;

namespace FeatureFlagEngine.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlagsController : ControllerBase
    {
        private readonly IFeatureFlagService _service;

        public FlagsController(IFeatureFlagService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllFlagsAsync());
        }

        [HttpGet("{key}")]
        public async Task<IActionResult> Get(string key)
        {
            var flag = await _service.GetFlagAsync(key);
            if (flag == null) return NotFound();
            return Ok(flag);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] FeatureFlag flag)
        {
            await _service.CreateFlagAsync(flag);
            return CreatedAtAction(nameof(Get), new { key = flag.Key }, flag);
        }

        [HttpPut("{key}")]
        public async Task<IActionResult> Update(string key, [FromBody] FeatureFlag flag)
        {
            if (key != flag.Key) return BadRequest();
            await _service.UpdateFlagAsync(flag);
            return NoContent();
        }

        [HttpDelete("{key}")]
        public async Task<IActionResult> Delete(string key)
        {
            await _service.DeleteFlagAsync(key);
            return NoContent();
        }

        [HttpPost("{key}/overrides")]
        public async Task<IActionResult> AddOverride(string key, [FromBody] FlagOverride overrideObj)
        {
            await _service.AddOverrideAsync(key, overrideObj);
            return Ok();
        }

        [HttpDelete("overrides/{id}")]
        public async Task<IActionResult> RemoveOverride(int id)
        {
            await _service.RemoveOverrideAsync(id);
            return NoContent();
        }

        [HttpPost("evaluate")]
        public async Task<IActionResult> Evaluate([FromBody] EvaluateRequest request)
        {
            var context = new EvaluationContext
            {
                UserId = request.UserId,
                GroupId = request.GroupId,
                Region = request.Region
            };
            
            var isEnabled = await _service.IsEnabledAsync(request.Key, context);
            return Ok(new { request.Key, Enabled = isEnabled });
        }
    }

    public class EvaluateRequest
    {
        public string Key { get; set; } = string.Empty;
        public string? UserId { get; set; }
        public string? GroupId { get; set; }
        public string? Region { get; set; }
    }
}