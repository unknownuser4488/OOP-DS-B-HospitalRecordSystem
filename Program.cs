var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<HospitalRecordSystem.Services.EmailService>();
builder.Services.AddSingleton<HospitalRecordSystem.Services.OtpService>();
builder.Services.AddSession();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<HospitalRecordSystem.Repositories.IPatientRepository, HospitalRecordSystem.Repositories.PatientRepository>();
builder.Services.AddScoped<HospitalRecordSystem.Repositories.IDoctorRepository, HospitalRecordSystem.Repositories.DoctorRepository>();
builder.Services.AddScoped<HospitalRecordSystem.Repositories.IAppointmentRepository, HospitalRecordSystem.Repositories.AppointmentRepository>();
builder.Services.AddScoped<HospitalRecordSystem.Repositories.IMedicineRepository, HospitalRecordSystem.Repositories.MedicineRepository>();
builder.Services.AddScoped<HospitalRecordSystem.Repositories.IPrescriptionRepository, HospitalRecordSystem.Repositories.PrescriptionRepository>();
builder.Services.AddScoped<HospitalRecordSystem.Repositories.IBillRepository, HospitalRecordSystem.Repositories.BillRepository>();
builder.Services.AddScoped<HospitalRecordSystem.Repositories.IReportRepository, HospitalRecordSystem.Repositories.ReportRepository>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.Use(async (ctx, next) =>
{
    var role = ctx.Session.GetString("Role");
    var path = (ctx.Request.Path.Value ?? "").ToLower();

    var rules = new Dictionary<string, string[]>
    {
        ["/doctor"] = new[] { "Admin" },
        ["/medicine"] = new[] { "Admin" },
        ["/report"] = new[] { "Admin" },
        ["/bill"] = new[] { "Admin", "Receptionist" },
        ["/prescription"] = new[] { "Admin", "Doctor" }
    };

    foreach (var rule in rules)
    {
        if (path.StartsWith(rule.Key) && role != null && !rule.Value.Contains(role))
        {
            ctx.Response.Redirect("/Home/Dashboard");
            return;
        }
    }
    await next();
});

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
