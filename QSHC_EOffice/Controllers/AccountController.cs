using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using QSHC_EOffice.Models.Auth;

namespace QSHC_EOffice.Controllers;

public class AccountController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<AccountController> _logger;

    public AccountController(IHttpClientFactory httpClientFactory, ILogger<AccountController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        var model = new LoginViewModel
        {
            ReturnUrl = returnUrl
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Username))
        {
            ModelState.AddModelError(nameof(model.Username), "กรุณากรอกชื่อผู้ใช้");
        }

        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "กรุณากรอกรหัสผ่าน");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var client = _httpClientFactory.CreateClient("QSHCAuth");
            
            var requestBody = new QSHCAuthRequest
            {
                Username = model.Username.Trim(),
                Password = model.Password
            };

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var jsonContent = new StringContent(
                JsonSerializer.Serialize(requestBody, jsonOptions),
                Encoding.UTF8,
                "application/json");

            _logger.LogInformation("Attempting login for user: {Username}", model.Username);

            var response = await client.PostAsync("api/Account/ADAuthJson", jsonContent);
            var jsonResponse = await response.Content.ReadAsStringAsync();
            
            _logger.LogDebug("Auth API Status: {StatusCode}, Response: {Response}", 
                response.StatusCode, jsonResponse);

            // พยายาม parse response
            QSHCAuthResponse? authResponse = null;
            
            if (!string.IsNullOrWhiteSpace(jsonResponse))
            {
                try
                {
                    authResponse = JsonSerializer.Deserialize<QSHCAuthResponse>(jsonResponse, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
                catch (JsonException jsonEx)
                {
                    _logger.LogWarning(jsonEx, "Failed to parse auth response as QSHCAuthResponse. Raw: {Response}", jsonResponse);
                    
                    // ลอง parse เป็น object ธรรมดา
                    try
                    {
                        using var doc = JsonDocument.Parse(jsonResponse);
                        var root = doc.RootElement;
                        
                        authResponse = new QSHCAuthResponse
                        {
                            IsSuccess = root.TryGetProperty("isSuccess", out var isSuccess) && isSuccess.GetBoolean(),
                            Message = root.TryGetProperty("message", out var msg) ? msg.GetString() : null,
                            Status = root.TryGetProperty("status", out var status) ? status.GetString() : null
                        };

                        if (root.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Object)
                        {
                            authResponse.Data = new QSHCUserData
                            {
                                UserId = data.TryGetProperty("userId", out var userId) 
                                 ? (userId.ValueKind == JsonValueKind.String ? userId.GetString() ?? "" : userId.GetRawText()) 
                                 : "",
                                LoginName = data.TryGetProperty("loginName", out var loginName) ? loginName.GetString() ?? "" : "",
                                FullName = data.TryGetProperty("fullName", out var fullName) ? fullName.GetString() ?? "" : "",
                                Email = data.TryGetProperty("email", out var email) ? email.GetString() : null,
                                Gender = data.TryGetProperty("gender", out var gender) ? gender.GetString() : null,
                                JobPosition = data.TryGetProperty("jobPosition", out var jobPos) ? jobPos.GetString() : null,
                                Division = data.TryGetProperty("division", out var div) ? div.GetString() : null,
                                Roles = new List<string>()
                            };

                            if (data.TryGetProperty("roles", out var roles) && roles.ValueKind == JsonValueKind.Array)
                            {
                                foreach (var role in roles.EnumerateArray())
                                {
                                    var roleStr = role.GetString();
                                    if (!string.IsNullOrEmpty(roleStr))
                                    {
                                        authResponse.Data.Roles.Add(roleStr);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception parseEx)
                    {
                        _logger.LogError(parseEx, "Failed to manually parse auth response");
                    }
                }
            }

            if (authResponse?.IsSuccess == true && authResponse.Data != null)
            {
                var userData = authResponse.Data;

                var claims = new List<Claim>
                {
                    new(ClaimTypes.NameIdentifier, userData.UserId ?? userData.LoginName ?? model.Username),
                    new(ClaimTypes.Name, userData.LoginName ?? model.Username),
                    new("FullName", userData.FullName ?? userData.LoginName ?? model.Username),
                    new(ClaimTypes.Email, userData.Email ?? ""),
                    new("Gender", userData.Gender ?? ""),
                    new("JobPosition", userData.JobPosition ?? ""),
                    new("Division", userData.Division ?? "")
                };

                if (userData.Roles != null && userData.Roles.Count > 0)
                {
                    foreach (var role in userData.Roles)
                    {
                        if (!string.IsNullOrEmpty(role))
                        {
                            claims.Add(new Claim(ClaimTypes.Role, role));
                        }
                    }
                }
                else
                {
                    claims.Add(new Claim(ClaimTypes.Role, "User"));
                }

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe,
                    ExpiresUtc = model.RememberMe 
                        ? DateTimeOffset.UtcNow.AddDays(7) 
                        : DateTimeOffset.UtcNow.AddHours(8),
                    AllowRefresh = true
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    claimsPrincipal,
                    authProperties);

                _logger.LogInformation("User {Username} logged in successfully", model.Username);

                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl);
                }

                return RedirectToAction("Index", "Home");
            }
            else
            {
                var errorMessage = authResponse?.Message ?? "ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง";
                ModelState.AddModelError(string.Empty, errorMessage);
                _logger.LogWarning("Login failed for user {Username}: {Message}", model.Username, errorMessage);
            }
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            ModelState.AddModelError(string.Empty, "การเชื่อมต่อหมดเวลา กรุณาลองใหม่อีกครั้ง");
            _logger.LogError(ex, "Timeout connecting to QSHC Auth API");
        }
        catch (HttpRequestException ex)
        {
            ModelState.AddModelError(string.Empty, "ไม่สามารถเชื่อมต่อเซิร์ฟเวอร์ได้ กรุณาลองใหม่อีกครั้ง");
            _logger.LogError(ex, "Error connecting to QSHC Auth API");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, "เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง");
            _logger.LogError(ex, "Unexpected error during login for user {Username}", model.Username);
        }

        // Clear password for security
        model.Password = string.Empty;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        var userName = User.Identity?.Name;
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        _logger.LogInformation("User {Username} logged out", userName);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
