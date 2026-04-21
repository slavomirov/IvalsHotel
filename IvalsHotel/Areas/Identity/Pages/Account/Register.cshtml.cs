using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using IvalsHotel.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace IvalsHotel.Areas.Identity.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly SignInManager<User> _signInManager;
    private readonly UserManager<User> _userManager;
    private readonly IUserStore<User> _userStore;
    private readonly IUserEmailStore<User> _emailStore;
    private readonly ILogger<RegisterModel> _logger;
    private readonly IEmailSender _emailSender;
    private readonly IConfiguration _configuration;

    public RegisterModel(
        UserManager<User> userManager,
        IUserStore<User> userStore,
        SignInManager<User> signInManager,
        ILogger<RegisterModel> logger,
        IEmailSender emailSender,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _userStore = userStore;
        _emailStore = GetEmailStore();
        _signInManager = signInManager;
        _logger = logger;
        _emailSender = emailSender;
        _configuration = configuration;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public IList<AuthenticationScheme> ExternalLogins { get; set; } = new List<AuthenticationScheme>();

    public class InputModel
    {
        [Required(ErrorMessage = "Email адресът е задължителен")]
        [EmailAddress(ErrorMessage = "Невалиден email адрес")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Паролата е задължителна")]
        [StringLength(100, ErrorMessage = "{0} трябва да е минимум {2} и максимум {1} символа.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Парола")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Потвърдете паролата")]
        [Compare("Password", ErrorMessage = "Паролата и потвърждението не съвпадат.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        // ОПЦИОНАЛНО: Ако искаш да запазиш някаква форма на защита
        // може да използваш invite код от environment variable или configuration
        [Display(Name = "Инвайт код (ако имаш такъв)")]
        public string? InviteCode { get; set; }
    }

    public async Task OnGetAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");
        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

        // ОПЦИОНАЛНО: Проверка за invite код (ако искаш да запазиш някаква защита)
        var requiredInviteCode = _configuration["Registration:InviteCode"];
        if (!string.IsNullOrEmpty(requiredInviteCode))
        {
            if (string.IsNullOrEmpty(Input.InviteCode) || Input.InviteCode != requiredInviteCode)
            {
                ModelState.AddModelError(string.Empty, "Невалиден инвайт код.");
                return Page();
            }
        }

        if (ModelState.IsValid)
        {
            try
            {
                var user = CreateUser();

                await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
                await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);

                var result = await _userManager.CreateAsync(user, Input.Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation("Потребителят {Email} създаде акаунт успешно.", Input.Email);

                    var userId = await _userManager.GetUserIdAsync(user);
                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

                    var callbackUrl = Url.Page(
                        "/Account/ConfirmEmail",
                        pageHandler: null,
                        values: new { area = "Identity", userId = userId, code = code, returnUrl = returnUrl },
                        protocol: Request.Scheme);

                    await _emailSender.SendEmailAsync(Input.Email, "Потвърдете вашия email",
                        $"Моля, потвърдете вашия акаунт като <a href='{HtmlEncoder.Default.Encode(callbackUrl ?? "")}'>натиснете тук</a>.");

                    if (_userManager.Options.SignIn.RequireConfirmedAccount)
                    {
                        return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl = returnUrl });
                    }
                    else
                    {
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        return LocalRedirect(returnUrl);
                    }
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Грешка при регистрация на потребител {Email}", Input.Email);
                ModelState.AddModelError(string.Empty, "Възникна грешка при регистрацията. Моля, опитайте отново.");
            }
        }

        return Page();
    }

    private User CreateUser()
    {
        try
        {
            return Activator.CreateInstance<User>();
        }
        catch
        {
            throw new InvalidOperationException($"Не може да се създаде инстанция на '{nameof(User)}'. " +
                $"Уверете се, че '{nameof(User)}' не е абстрактен клас и има конструктор без параметри.");
        }
    }

    private IUserEmailStore<User> GetEmailStore()
    {
        if (!_userManager.SupportsUserEmail)
        {
            throw new NotSupportedException("UI-то изисква user store с поддръжка на email.");
        }
        return (IUserEmailStore<User>)_userStore;
    }
}

/* 
 * ВАЖНО: За да използваш invite код от configuration:
 * 
 * 1. В appsettings.json добави:
 * {
 *   "Registration": {
 *     "InviteCode": "твоя-секретен-код-тук"
 *   }
 * }
 * 
 * 2. Или използвай Environment Variable:
 *    Registration__InviteCode=твоя-код
 * 
 * 3. Или премахни напълно проверката за InviteCode (изтрий реда с requiredInviteCode)
 */