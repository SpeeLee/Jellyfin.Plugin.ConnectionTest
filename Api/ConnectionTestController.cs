using System;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using MediaBrowser.Common.Api;
using MediaBrowser.Controller.Library;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.ConnectionTest.Api;

[ApiController]
[Authorize]
[Route("ConnectionTest")]
public class ConnectionTestController : ControllerBase
{
    private readonly IUserManager _userManager;

    public ConnectionTestController(IUserManager userManager)
    {
        _userManager = userManager;
    }

    private static int MaxBytes => (Plugin.Instance?.Configuration.MaxTestMegabytes ?? 50) * 1024 * 1024;

    private static double Safety => Plugin.Instance?.Configuration.SafetyFactor ?? 0.7;

    /// <summary>Incompressible payload for download-speed measurement.</summary>
    [HttpGet("Download")]
    [Produces("application/octet-stream")]
    public ActionResult Download([FromQuery] int bytes = 5 * 1024 * 1024)
    {
        bytes = Math.Clamp(bytes, 1, MaxBytes);
        Response.Headers["Cache-Control"] = "no-store";
        return new FileCallbackResult(bytes, RandomNumberGenerator.GetBytes(Math.Min(bytes, 1024 * 1024)));
    }

    /// <summary>Discards the uploaded body; the client times the request.</summary>
    [HttpPost("Upload")]
    [DisableRequestSizeLimit]
    public async Task<ActionResult> Upload()
    {
        var buf = new byte[81920];
        long total = 0;
        int read;
        while ((read = await Request.Body.ReadAsync(buf).ConfigureAwait(false)) > 0)
        {
            total += read;
            if (total > MaxBytes)
            {
                return BadRequest("Payload too large.");
            }
        }

        return Ok(new { Bytes = total });
    }

    [HttpGet("Recommend")]
    public ActionResult<StreamingRecommendation> Recommend([FromQuery] double mbps)
    {
        if (!double.IsFinite(mbps) || mbps <= 0)
        {
            return BadRequest("Speed must be a positive finite number.");
        }

        var rec = RecommendationEngine.Recommend(mbps, Safety);
        if (rec is null)
        {
            return UnprocessableEntity("Measured speed is below the lowest Jellyfin Web quality preset after applying safety headroom.");
        }

        return rec;
    }

    /// <summary>Sets the calling user's server-enforced remote client bitrate limit.</summary>
    [HttpPost("Apply")]
    [Authorize(Policy = Policies.RequiresElevation)]
    public async Task<ActionResult> Apply([FromQuery] double mbps)
    {
        if (!double.IsFinite(mbps) || mbps <= 0)
        {
            return BadRequest("Speed must be a positive finite number.");
        }

        var rec = RecommendationEngine.Recommend(mbps, Safety);
        if (rec is null)
        {
            return UnprocessableEntity("Measured speed is below the lowest Jellyfin Web quality preset after applying safety headroom.");
        }

        var idClaim = User.Claims.FirstOrDefault(c => c.Type == "Jellyfin-UserId")?.Value;
        if (!Guid.TryParse(idClaim, out var userId))
        {
            return Forbid();
        }

        var user = _userManager.GetUserById(userId);
        if (user is null)
        {
            return NotFound();
        }

        var policy = _userManager.GetUserDto(user).Policy;
        if (policy is null)
        {
            return NotFound();
        }

        policy.RemoteClientBitrateLimit = rec.Bitrate;
        await _userManager.UpdatePolicyAsync(userId, policy).ConfigureAwait(false);
        return Ok(rec);
    }
}
