using Configuration_Task.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Configuration_Task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IOptions<MySettings> _options;

        public ConfigController(IConfiguration configuration, IOptions<MySettings> options)
        {
            _configuration = configuration;
            _options = options;
        }

        [HttpGet]
        public IActionResult Get()
        {
            // Read manually from IConfiguration
            var appNameManual = _configuration["MySettings:ApplicationName"];
            var versionManual = _configuration["MySettings:Version"];
            var maxItemsManual = _configuration["MySettings:MaxItems"];

            var appName = _options.Value.ApplicationName;
            var version = _options.Value.Version;
            var maxItems = _options.Value.MaxItems;
            return Ok(new
            {
                Manual = new
                {
                    ApplicationName = appNameManual,
                    Version = versionManual,
                    MaxItems = maxItemsManual
                },
                OptionsPattern = new
                {
                    ApplicationName = appName,
                    Version = version,
                    MaxItems = maxItems
                }
            });

        }
    }
}
