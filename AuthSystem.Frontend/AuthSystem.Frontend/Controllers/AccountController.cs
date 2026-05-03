using AuthSystem.Frontend.Models;
using AuthSystem.Frontend.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

public class AccountController : Controller
{
    private readonly ApiService _api;

    public AccountController(ApiService api)
    {
        _api = api;
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginModel model)
    {
        var result = await _api.Login(model);

        if (result.Contains("token"))
        {
            var json = JsonDocument.Parse(result);
            var token = json.RootElement.GetProperty("token").GetString();

            HttpContext.Session.SetString("token", token);
            HttpContext.Session.SetString("username", model.Username);

            return RedirectToAction("Index", "Home");
        }

        ViewBag.Error = "Login failed";
        return View();
    }

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterModel model)
    {
        var result = await _api.Register(model);
        ViewBag.Msg = result;
        return View();
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}