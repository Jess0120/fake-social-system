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

app.MapPut("/api/cases/{id}", (string id, UpdateCaseRequest request) =>
{
    var existing = CaseRepository.GetById(id);
    if (existing is null)
    {
        return Results.NotFound();
    }

    if (string.IsNullOrWhiteSpace(request.ApplicantName) ||
        string.IsNullOrWhiteSpace(request.ServiceType))
    {
        return Results.BadRequest(new { error = "申請人姓名與服務類型不可空白" });
    }

    string[] allowedStatuses = { "待審核", "審核中", "已核准", "已駁回" };
    if (!allowedStatuses.Contains(request.Status))
    {
        return Results.BadRequest(new { error = "狀態不正確" });
    }

    existing.ApplicantName = request.ApplicantName.Trim();
    existing.ServiceType = request.ServiceType.Trim();
    existing.Status = request.Status;
    existing.UpdatedAt = DateTime.Now;
    CaseRepository.Update(existing);
    return Results.Ok(existing);
}).RequireAuthorization(policy => policy.RequireRole("Admin", "User"));

app.Run();

record CreateCaseRequest(string ApplicantName, string ServiceType);
record UpdateCaseRequest(string ApplicantName, string ServiceType, string Status);