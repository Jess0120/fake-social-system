using FakeSocialWebClean.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/");
    options.Conventions.AllowAnonymousToPage("/Login");
});
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Login";
    });
builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

app.MapGet("/api/cases", () => CaseRepository.GetAll())
    .RequireAuthorization(policy => policy.RequireRole("Admin", "User"));

app.MapGet("/api/cases/{id}", (string id) =>
{
    var caseRecord = CaseRepository.GetById(id);
    return caseRecord is null ? Results.NotFound() : Results.Ok(caseRecord);
}).RequireAuthorization(policy => policy.RequireRole("Admin", "User"));

app.MapPost("/api/cases", (CreateCaseRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.ApplicantName) ||
        string.IsNullOrWhiteSpace(request.ServiceType))
    {
        return Results.BadRequest(new { error = "申請人姓名與服務類型不可空白" });
    }

    var newCase = new CaseRecord
    {
        CaseId = CaseRepository.NextCaseId(),
        ApplicantName = request.ApplicantName.Trim(),
        ServiceType = request.ServiceType.Trim(),
        Status = "待審核",
        CreatedAt = DateTime.Now,
        UpdatedAt = DateTime.Now
    };
    CaseRepository.Add(newCase);
    return Results.Created($"/api/cases/{newCase.CaseId}", newCase);
}).RequireAuthorization(policy => policy.RequireRole("Admin", "User"));

app.Run();

record CreateCaseRequest(string ApplicantName, string ServiceType);