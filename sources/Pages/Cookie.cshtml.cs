using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Damn_Vulnerable_.NET_Application.Pages
{
    public class CookieModel : PageModel
    {
        private readonly ILogger<CookieModel> _logger;

        public CookieModel(ILogger<CookieModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            Response.Cookies.Append("SessionId", "12345", new CookieOptions
            {
                Secure = false,
                HttpOnly = false,
                SameSite = SameSiteMode.None,
                Expires = DateTimeOffset.UtcNow.AddDays(30)
            });
        }
    }
}
