using Serilog;
using V6.WebApp.Handlers;

using Microsoft.Extensions.Hosting;


var MyAllowSpecificOrigins = "_MyAllowSubdomainPolicy";

var builder = WebApplication.CreateBuilder(args);
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var logger = new LoggerConfiguration()
  .ReadFrom.Configuration(builder.Configuration)
  .Enrich.FromLogContext()
  .CreateLogger();

builder.Logging.ClearProviders();
builder.Logging.AddSerilog(logger);


builder.Services.AddCors(options =>
{
        options.AddPolicy(name: MyAllowSpecificOrigins,
        policy =>
        {
            policy.WithOrigins("*", "http://localhost:1000", "http://localhost:4200", "https://esmart-crm.cope.com.au", "https://cope-crm.v6.omnix.com.au")
                   .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();
        });
});
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<ResponseHandlerFilter>();
});
builder.Services.AddMvc().AddSessionStateTempDataProvider();
//builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

// Add services to the container.
builder.Services.AddControllers(options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();


//builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSession();

app.UseMiddleware<AuthTokenMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.UseSwagger();
    //app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(MyAllowSpecificOrigins);

app.UseAuthorization();

app.MapControllers();

app.Run();
