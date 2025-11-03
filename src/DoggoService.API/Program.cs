using System.Threading.RateLimiting;
using DoggoService.API.DB;
using DoggoService.API.Endpoints;
using DoggoService.API.Models;
using DoggoService.API.Services;
using DoggoService.API.Utility;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Using MSSQLLocaldb as the database provider.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<IDogsService, DogsService>();
builder.Services.AddScoped<IValidator<DogDto>, DogDtoValidator>();

/* Adding Rate Limiter 
 * values for timespan and requests count are read from appsettings.json
 */
var timespanSeconds = builder.Configuration.GetValue<int>("RateLimit:TimespanSeconds");
var requestCount = builder.Configuration.GetValue<int>("RateLimit:RequestsCount");
builder.Services.AddRateLimiter(options =>
{
	options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
		RateLimitPartition.GetFixedWindowLimiter(
			partitionKey: httpContext.User.Identity?.Name ?? httpContext.Request.Headers.Host.ToString(),
			factory: partition => new FixedWindowRateLimiterOptions
			{
				AutoReplenishment = true,
				PermitLimit = requestCount,
				QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
				QueueLimit = 0,
				Window = TimeSpan.FromSeconds(timespanSeconds)
			}));

	options.OnRejected = async (context, token) =>
	{
		context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
		context.HttpContext.Response.Headers["Retry-After"] = $"{timespanSeconds}";
		await context.HttpContext.Response.WriteAsync("Rate limit exceeded. Please try again later.", token);
	};
});

var app = builder.Build();

// Seeding data.
using (var scope = app.Services.CreateScope())
{
	var ctx = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

	await SeedData.Seed(ctx);
}

// Global Error Handling Middleware
app.UseExceptionHandler(errorApp =>
{
	errorApp.Run(async context =>
	{
		var feature = context.Features.Get<IExceptionHandlerFeature>();
		var ex = feature?.Error;

		/* This will handle the issue with passing invalid JSON body object
		 * like incorrect parameter types.
		 * This check was added to satisfy task condition: "Invalid JSON is passed in a request body."
		 * and to return user friendly response message.
		 * 
		 * If not doing this the request to add new dog will still get the 400 (BadRequest) response,
		 * however the response body will contain stack trace of exception.
		 */
		if (ex is BadHttpRequestException && ex.Message.Contains("Failed to read parameter"))
		{
			context.Response.StatusCode = StatusCodes.Status400BadRequest;
			context.Response.ContentType = "application/json";
			await context.Response.WriteAsJsonAsync(new
			{
				error = "Invalid JSON in request body.",
				example = new { name = "Rex", color = "Brown", tailLength = 10, weight = 20 }
			});
			return;
		}

		// For all other errors handled globally.
		context.Response.StatusCode = 500;
		await context.Response.WriteAsJsonAsync(
			new
			{
				error = "Internal server error"
			});
	});
});

app.UseRateLimiter();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/ping", () => "Dogshouseservice.Version1.0.1");

// Mapping Dog Endpoints.
app.MapGroup("/")
	.MapDogEndpoints();

app.Run();