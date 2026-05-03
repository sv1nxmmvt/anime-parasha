using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AnimeService.Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace AnimeService.Web.Controllers;

[Route("account")]
[IgnoreAntiforgeryToken]
public class AccountController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;

    public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterInput input)
    {
        if (!ModelState.IsValid)
        {
            var errors = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return Redirect($"/identity/register?error={Uri.EscapeDataString(errors)}&email={Uri.EscapeDataString(input.Email ?? "")}&displayName={Uri.EscapeDataString(input.DisplayName ?? "")}");
        }

        var user = new AppUser
        {
            UserName = input.Email,
            Email = input.Email,
            DisplayName = input.DisplayName
        };

        var result = await _userManager.CreateAsync(user, input.Password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "User");
            await _signInManager.SignInAsync(user, isPersistent: false);
            return Redirect("/");
        }

        var errorMsg = string.Join(" ", result.Errors.Select(e => e.Description));
        return Redirect($"/identity/register?error={Uri.EscapeDataString(errorMsg)}&email={Uri.EscapeDataString(input.Email ?? "")}&displayName={Uri.EscapeDataString(input.DisplayName ?? "")}");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginInput input, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            return Redirect($"/identity/login?error={Uri.EscapeDataString("Некорректные данные")}&returnUrl={Uri.EscapeDataString(returnUrl ?? "")}");
        }

        var user = await _userManager.FindByEmailAsync(input.Email);
        if (user == null)
        {
            return Redirect($"/identity/login?error={Uri.EscapeDataString("Неверный email или пароль.")}&returnUrl={Uri.EscapeDataString(returnUrl ?? "")}");
        }

        var result = await _signInManager.PasswordSignInAsync(user.UserName!, input.Password, input.RememberMe, lockoutOnFailure: false);
        if (result.Succeeded)
        {
            return Redirect(returnUrl ?? "/");
        }
        else if (result.IsLockedOut)
        {
            return Redirect($"/identity/login?error={Uri.EscapeDataString("Аккаунт заблокирован.")}&returnUrl={Uri.EscapeDataString(returnUrl ?? "")}");
        }

        return Redirect($"/identity/login?error={Uri.EscapeDataString("Неверный email или пароль.")}&returnUrl={Uri.EscapeDataString(returnUrl ?? "")}");
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return Redirect("/");
    }

    public class RegisterInput
    {
        [Required(ErrorMessage = "Введите отображаемое имя")]
        [StringLength(128, ErrorMessage = "Имя не должно превышать 128 символов")]
        public string DisplayName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите email")]
        [EmailAddress(ErrorMessage = "Некорректный email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите пароль")]
        [StringLength(100, ErrorMessage = "Пароль должен быть не менее {2} символов", MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Подтвердите пароль")]
        [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class LoginInput
    {
        [Required(ErrorMessage = "Введите email")]
        [EmailAddress(ErrorMessage = "Некорректный email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите пароль")]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; } = true;
    }
}