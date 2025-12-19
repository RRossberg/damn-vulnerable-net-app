using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;

namespace Damn_Vulnerable_.NET_Application.Pages
{
    public class NewtonSoftModel : PageModel
    {
        private readonly ILogger<NewtonSoftModel> _logger;

        [BindProperty(SupportsGet = true)]
        public string RawJson { get; set; }
        public string? ParsedJson { get; set; }

        public NewtonSoftModel(ILogger<NewtonSoftModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            if (string.IsNullOrWhiteSpace(RawJson)) return;

            var settings = new JsonSerializerSettings
            {
                //MaxDepth = 5 // set limit to avoid https://github.com/advisories/GHSA-5crp-9r3c-p9vr
            };

            try
            {
                var obj = JsonConvert.DeserializeObject(RawJson, settings);
                ParsedJson = JsonConvert.SerializeObject(obj, Formatting.Indented);
            }
            catch (JsonReaderException ex)
            {
                ParsedJson = $"JSON to deep: {ex.Message}";
            }
        }
    }
}
