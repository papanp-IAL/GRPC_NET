using GRPC.Models;
using Microsoft.AspNetCore.Mvc;
using multicontext_BLL.Services;

namespace GRPC.Controllers
{
    /// <summary>
    /// Talks only to the BLL (IAppLogService). No DAL / DbContext here.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AppLogController : ControllerBase
    {
        private readonly IAppLogService _appLogService;

        public AppLogController(IAppLogService appLogService)
        {
            _appLogService = appLogService;
        }

        [HttpGet("schema1")]
        public async Task<IActionResult> GetSchema1(CancellationToken ct) =>
            Ok(await _appLogService.GetSchema1LogsAsync(ct));

        [HttpPost("schema1")]
        public async Task<IActionResult> AddSchema1([FromBody] CreateAppLogRequest request, CancellationToken ct)
        {
            try { return Ok(await _appLogService.AddSchema1LogAsync(request.Name ?? "", ct)); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        /// <summary>Schema1.TApplicationlog INNER JOIN Schema2.TApplicationlog_1 ON AppId (paged)</summary>
        [HttpGet("joined")]
        public async Task<IActionResult> GetJoined(
            [FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default)
        {
            try { return Ok(await _appLogService.GetJoinedLogsAsync(page, pageSize, ct)); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        /// <summary>Insert into Schema1 and Schema2 with the same AppId; returns the joined row.</summary>
        [HttpPost("joined")]
        public async Task<IActionResult> AddJoined([FromBody] CreateJoinedAppLogRequest request, CancellationToken ct)
        {
            try
            {
                return Ok(await _appLogService.AddJoinedLogAsync(
                    request.Schema1Name ?? "", request.Schema2Name ?? "", ct));
            }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }          // empty name
            catch (InvalidOperationException ex) { return Conflict(ex.Message); }    // AppId already in Schema2
        }

        [HttpGet("schema2")]
        public async Task<IActionResult> GetSchema2(CancellationToken ct) =>
            Ok(await _appLogService.GetSchema2LogsAsync(ct));

        [HttpPost("schema2")]
        public async Task<IActionResult> AddSchema2([FromBody] CreateSchema2LogRequest request, CancellationToken ct)
        {
            try { return Ok(await _appLogService.AddSchema2LogAsync(request.AppId, request.Name ?? "", ct)); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }          // missing name / unknown AppId
            catch (InvalidOperationException ex) { return Conflict(ex.Message); }    // AppId already in Schema2
        }
    }
}
