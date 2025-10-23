using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using LS_MI_Service.Classes;
using LS_MI_Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace LS_MI_Service.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class XmlController: ControllerBase
    {
        private MiContext MiContext { get; }
        private IConfiguration Configuration { get; }
        private ILogger<XmlController> Logger;

        public XmlController(MiContext miContext, IConfiguration configuration, ILogger<XmlController> logger)
        {
            MiContext = miContext;
            Configuration = configuration;
            Logger = logger;
        }

        [HttpPost]
        [ActionName("Save")]
        public string Save()
        {
            string requestBody;

            using (var bodyStream = new StreamReader(Request.Body, Encoding.UTF8))
            {
                requestBody = bodyStream.ReadToEndAsync().Result;
            }

            bool.TryParse(Configuration["LogException"], out var logException);

            int newId= new Process(MiContext, logException).Route(requestBody);

            Logger.LogInformation($"Success with id {newId}");

            return $"Ok, new id {newId}";
        }

        [HttpPost]
        [ActionName("SaveAsync")]
        public async Task<string> SaveAsync()
        {
            Logger.LogTrace("HTTP Post called for endpoint 'Save' with {reqBody}");
            string requestBody;

            using (var bodyStream = new StreamReader(Request.Body, Encoding.UTF8))
            {
                requestBody = await bodyStream.ReadToEndAsync();

                Console.WriteLine(requestBody);
            }

            bool.TryParse(Configuration["LogException"], out var logException);

            int newId = await new Process(MiContext, logException).RouteAsync(requestBody);

            Logger.LogInformation($"Success with id {newId}");

            return $"Ok, new id {newId}";
        }
    }
}
