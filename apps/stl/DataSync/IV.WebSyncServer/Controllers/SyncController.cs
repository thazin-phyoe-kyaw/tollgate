using Dotmim.Sync;
using Dotmim.Sync.Web.Server;
using IV.WebSyncServer.Helpers;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using System.Data.Common;
using System.Text;

namespace IV.WebSyncServer.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class SyncController : ControllerBase {
        private WebServerAgent _webServerAgent;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;

        public SyncController(WebServerAgent webServerAgent, IWebHostEnvironment env, IConfiguration configuration) {
            this._webServerAgent = webServerAgent;
            this._env = env;
            this._configuration = configuration;
        }

        [HttpPost]
        public Task Post() => _webServerAgent.HandleRequestAsync(this.HttpContext);

        [HttpGet]
        //public Task Get() => this.HttpContext.WriteHelloAsync(_webServerAgent);
        public async Task Get() {
            if (_env.IsDevelopment()) {
                await this.HttpContext.WriteHelloAsync(_webServerAgent);
            }
            else {

                //var builder = new MySqlConnectionStringBuilder {
                //    Server = "10.18.0.3",
                //    //Port = 3306,
                //    UserID = "root",
                //    Password = "clmep1jl3000008mt8h66b6vx",
                //    Database = "saysaing_hlydn",
                //};

                var connectionString = DBHelper.GetConnectionString(this._configuration);
                if(string.IsNullOrEmpty(connectionString)) {
                    connectionString = "Server=localhost;Database=saysaing;Uid=root;Pwd=root;";
                }
                
                var connectionState = await DBHelper.GetDBConnectionStatus(connectionString);
                
                var stringBuilder = new StringBuilder();

                stringBuilder.AppendLine("<!doctype html>");
                stringBuilder.AppendLine("<html>");
                stringBuilder.AppendLine("<title>Web Server properties</title>");
                stringBuilder.AppendLine("<body>");
                stringBuilder.AppendLine(" PRODUCTION. SaySaing WebSync Server ");

                stringBuilder.AppendLine($" Connection state : {connectionState} ");

                // Display settings from appsettings.json
                stringBuilder.AppendLine("<h2>Settings:</h2>");
                stringBuilder.AppendLine($"<p>Logging Level: {_configuration["Logging:LogLevel:Default"]}</p>");
                //stringBuilder.AppendLine($"<p>Connection String: {_configuration["ConnectionStrings:MySqlConnection"]}</p>");
                stringBuilder.AppendLine($"<p>Connection String: {connectionString}</p>");
                stringBuilder.AppendLine($"<p>Allowed Hosts: {_configuration["AllowedHosts"]}</p>");


                stringBuilder.AppendLine("</body>");
                await this.HttpContext.Response.WriteAsync(stringBuilder.ToString());
            }
        }

    }
}
