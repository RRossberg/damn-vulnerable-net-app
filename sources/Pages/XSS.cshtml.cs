using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Damn_Vulnerable_.NET_Application.Pages
{
    public class XssModel : PageModel
    {
        private readonly ILogger<XssModel> _logger;
        [BindProperty(SupportsGet = true)]
        public string? UserInput { get; set; }

        public XssModel(ILogger<XssModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
        }
    }
}
