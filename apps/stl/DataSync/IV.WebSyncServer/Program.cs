using Dotmim.Sync;
using Dotmim.Sync.MariaDB;
using Dotmim.Sync.MySql;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

services.AddControllers();
services.AddDistributedMemoryCache();
services.AddSession(options => options.IdleTimeout = TimeSpan.FromMinutes(30));

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
services.AddEndpointsApiExplorer();
services.AddSwaggerGen();

var setting = builder.Configuration.GetSection("Settings");
var tableSetting = setting["Tables"];
var activeConnStr = setting["ActiveConnStr"];
if (!string.IsNullOrEmpty(tableSetting) && !string.IsNullOrEmpty(activeConnStr)) {

    var tables = tableSetting.Split(",");
    if (tables.Length > 0 && tables.All(t => t.Length > 0)) {
        var connectionString = builder.Configuration.GetConnectionString(activeConnStr) ?? "Server=localhost;Database=saysaing;Uid=root;Pwd=root;";
        var snapshotsDir = setting["SnapshotsDir"];
        if (!int.TryParse(setting["BatchSize"], out int batchSize))
            batchSize = 2000;
        var options = new SyncOptions {
            SnapshotsDirectory = snapshotsDir,
            BatchSize = batchSize,
        };

        if (connectionString.StartsWith("MariaDb", StringComparison.OrdinalIgnoreCase)) {
            services.AddSyncServer<MariaDBSyncProvider>(connectionString, tables, options);
        }
        else if (connectionString.StartsWith("MySql", StringComparison.OrdinalIgnoreCase)) {
            services.AddSyncServer<MySqlSyncProvider>(connectionString, tables, options);
        }
        else {
            //throw new Exception("Invalid connection string");
        }

        //services.AddSyncServer<MariaDBSyncProvider>(connectionString, tables, options);
    }
}

var app = builder.Build();

//Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.UseSession();
app.UseEndpoints(endpoints => endpoints.MapControllers());
//app.MapControllers();
app.Run();
