using Hangfire;
using HangfireExample.Authorization;
using HangfireExample.Configuration;
using HangfireExample.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Hangfire
builder.Services.AddHangfireConfiguration(builder.Configuration);

// Add our job service
builder.Services.AddScoped<IJobService, JobService>();

var app = builder.Build();

// Configure the HTTP request pipeline
// Enable Swagger and SwaggerUI in all environments
app.UseSwagger();
app.UseSwaggerUI();

// Only use HTTPS redirection if we have HTTPS configured
if (app.Environment.IsProduction())
{
    app.UseHttpsRedirection();
}

app.UseRouting();

// Configure Hangfire Dashboard
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireAuthorizationFilter() }
});

app.MapControllers();

// Remove all job scheduling in the startup scope and add only the new recurring job
using (var scope = app.Services.CreateScope())
{
    var jobService = scope.ServiceProvider.GetRequiredService<IJobService>();
    // Schedule recurring rollback_hold job every 1 minute with default hold_id = 1
    RecurringJob.AddOrUpdate("rollback-hold-job", () => jobService.RollbackHold(1), Cron.Minutely);
}

app.Run();