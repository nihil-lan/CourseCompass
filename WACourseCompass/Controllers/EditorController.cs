using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

public record EditorAuthRequest(string Code);

public class EditorController : Controller
{
    private readonly IConfiguration _config;
    public EditorController(IConfiguration config) => _config = config;

    [HttpPost("/editor/authorize")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("editor-auth")]
    public async Task<IActionResult> Authorize([FromBody] EditorAuthRequest req)
    {
        var stored = _config["Editor:AccessCode"];

        if (string.IsNullOrEmpty(stored) || string.IsNullOrEmpty(req?.Code) ||
            !CodeHasher.Verify(req.Code, stored))
            return Unauthorized();

        var identity = new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.Role, "Editor") }, "EditorCookie");
        await HttpContext.SignInAsync("EditorCookie", new ClaimsPrincipal(identity));
        return Ok();
    }

    [HttpPost("/editor/logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("EditorCookie");
        return Ok();
    }
}