using System.Globalization;
using System.Text;
using BusinessTeir.BusinessObjects;
using BusinessTeir.Framework.Utils;
using EntityModel.Models;
using Newtonsoft.Json.Linq;
using V6.WebApp.Handlers;

namespace V23WebApi;

public static class Program
{
    static void Main(string[] args)
    {
        // Create a CultureInfo object for the Australian locale
        CultureInfo customCulture = new CultureInfo("en-AU");

        // Set the default culture for the application
        CultureInfo.DefaultThreadCurrentCulture = customCulture;
        CultureInfo.DefaultThreadCurrentUICulture = customCulture;

        // Test output with the new culture settings
        Console.WriteLine("Current Culture: " + CultureInfo.CurrentCulture.DisplayName);
        Console.WriteLine("Current UI Culture: " + CultureInfo.CurrentUICulture.DisplayName);


        var MyAllowSpecificOrigins = "_MyAllowSubdomainPolicy";

        var builder = WebApplication.CreateBuilder(args);
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);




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

        // Start Quartz scheduler
      //  StartQuartzScheduler();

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

        // Start timer to run scheduled job every 60 seconds
        //StartScheduledJobTimer();

        //Program.readConfigData(app);

        app.Run();
    }






    // Method to start Quartz scheduler
    //static async Task StartQuartzScheduler()
    //{
    //    // Create scheduler factory
    //    ISchedulerFactory schedulerFactory = new StdSchedulerFactory();

    //    // Get scheduler instance
    //    IScheduler scheduler = await schedulerFactory.GetScheduler();

    //    // Start scheduler
    //    await scheduler.Start();
    //}



    // Method to start timer for running scheduled job
    

    
    private static JObject loadJsonFromTextFile(String fileName)
    {
        StreamReader reader = new StreamReader(fileName);
        StringBuilder rep = new StringBuilder();
        String line;
        while ((line = reader.ReadLine()) != null)
        {
            rep.Append(line);
            rep.Append(Environment.NewLine);
        }
        reader.Close();
        return JObject.Parse(rep.ToString());
    }
}

