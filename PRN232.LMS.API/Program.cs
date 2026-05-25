using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Reflection;
using PRN232.LMS.API.Common;
using PRN232.LMS.Repositories.Data;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Repositories.Implementations;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LmsDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IStudentRepository,    StudentRepository>();
builder.Services.AddScoped<IStudentService,       StudentService>();
builder.Services.AddScoped<ICourseRepository,     CourseRepository>();
builder.Services.AddScoped<ICourseService,        CourseService>();
builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
builder.Services.AddScoped<IEnrollmentService,    EnrollmentService>();
builder.Services.AddScoped<ISemesterRepository,   SemesterRepository>();
builder.Services.AddScoped<ISemesterService,      SemesterService>();
builder.Services.AddScoped<ISubjectRepository,    SubjectRepository>();
builder.Services.AddScoped<ISubjectService,       SubjectService>();

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

            return new BadRequestObjectResult(ApiResponse<object>.Fail("Invalid request data", errors));
        };
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "PRN232 LMS API",
        Version     = "v1",
        Description = "Learning Management System REST API"
    });
    c.TagActionsBy(api =>
    {
        var firstResource = api.RelativePath?
            .Split('/', StringSplitOptions.RemoveEmptyEntries)
            .SkipWhile(segment => segment.Equals("api", StringComparison.OrdinalIgnoreCase))
            .FirstOrDefault();

        return new[]
        {
            firstResource?.ToLowerInvariant() switch
            {
                "courses" => "Courses",
                "enrollments" => "Enrollments",
                "semesters" => "Semesters",
                "students" => "Students",
                "subjects" => "Subjects",
                _ => api.ActionDescriptor.RouteValues["controller"] ?? "Default"
            }
        };
    });
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        context.Response.ContentType = "application/json";

        var response = ApiResponse<object>.Fail("Internal server error", new { detail = ex.Message });
        await context.Response.WriteAsJsonAsync(response);
    }
});

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LmsDbContext>();
    db.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI(c =>
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "LMS API v1"));

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
