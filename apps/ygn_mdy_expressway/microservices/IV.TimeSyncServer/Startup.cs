using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace IV.TimeSynchronizer {
    public class Startup {
        public void ConfigureServices(IServiceCollection services) {
            services.AddControllers(); // Adds support for controllers and API endpoints
        }

        public void Configure(IApplicationBuilder app, IHostEnvironment env) {
            if (env.IsDevelopment()) {
                app.UseDeveloperExceptionPage(); // Provides detailed error pages in development
            }

            app.UseRouting();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers(); // Maps attribute-routed controllers
            });
        }
    }
}
