using AutoMapper;
using Helper.Secuirty;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SalamTech.API.Mail;
using SalamTech.API.SMS;
using SalamTech.API.WhatsApp;
using SalamTech.BLL;
using SalamTech.BLL.Mapping;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Localization.Routing;
using CorePush.Google;
using CorePush.Apple;
using Localization;
using SalamTech.BLL.Interfaces;
using SalamTech.API.Configuration;
using SalamTech.BLL.Services;
using SalamTech.API.Background;
using SalamTech.API.Services;

namespace SalamTech.API
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = Configuration["Jwt:Issuer"],
                        ValidAudience = Configuration["Jwt:Issuer"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Jwt:Key"])),
                        ClockSkew = TimeSpan.Zero
                    };
                });
            services.AddMvc(s => s.EnableEndpointRouting = false).AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = null;
                options.JsonSerializerOptions.DictionaryKeyPolicy = null;
            }
                );

            services.AddControllers();
            services.Configure<FormOptions>(options =>
            {
                options.MultipartBodyLengthLimit = 104857600; // 100 MB
            });
            services.AddHttpClient(); // Add this line for IHttpClientFactory

            // Every IHttpClientFactory.CreateClient() call: retry Zoho API calls once on 401 INVALID_TOKEN with a fresh token
            services.AddTransient<SalamTech.BLL.Services.ZohoInvalidTokenRetryHandler>();
            services.AddHttpClient(Microsoft.Extensions.Options.Options.DefaultName)
                .AddHttpMessageHandler<SalamTech.BLL.Services.ZohoInvalidTokenRetryHandler>();
            services.AddHttpContextAccessor();
            services.AddTransient<INotificationService, NotificationService>();
            services.AddHttpClient<FcmSender>();
            services.AddHttpClient<ApnSender>();

            // Configure strongly typed settings objects
            var appSettingsSection = Configuration.GetSection("FcmNotification");
            services.Configure<FcmNotificationSetting>(appSettingsSection);
            services.AddHostedService<MyScheduler>();

            //var FawrySettingsSection = Configuration.GetSection("Fawry_Setting");
            //services.Configure<Fawry_Setting>(FawrySettingsSection);


            services.Configure<MailSettings>(Configuration.GetSection("MailSettings"));
            services.Configure<SMSSettings>(Configuration.GetSection("SMSSettings"));
            services.Configure<ZohoSettings>(Configuration.GetSection("Zoho"));

            // Register WhatsApp service
            services.Configure<WhatsApp.WhatsAppSettings>(Configuration.GetSection("WhatsAppSettings"));
            services.AddScoped<IWhatsAppService, WhatsAppService>();

            services.Configure<Fawry_SettingP>(Configuration.GetSection("FawryPatientSetting"));
            services.Configure<Fawry_SettingD>(Configuration.GetSection("FawryDoctorSetting"));
            services.Configure<Agoura_Setting>(Configuration.GetSection("AgouraSetting"));
            services.AddTransient<IMailService, MailService>();
            services.AddTransient<ISMSService, SMSService>();
            services.AddScoped<ICityBLL, CityBLL>();
            services.AddScoped<IAreaBLL, AreaBLL>();
            services.AddScoped<IUserBLL, UserBLL>();
            services.AddScoped<IDoctorBLL, DoctorBLL>();
            services.AddScoped<ISpecialistBLL, SpecialistBLL>();
            services.AddScoped<ISeniorityLevelBLL, SeniorityLevelBLL>();
            services.AddScoped<IAppointmentBLL, AppointmentBLL>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<ILookUpBLL, LookUpBLL>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IServicesBLL, ServicesBLL>();
            services.AddScoped<IServicePhase2BLL, ServicePhase2BLL>();
            services.AddScoped<IPatientBLL, PatientBLL>();
            services.AddScoped<IDoctorSearchBLL, DoctorSearchBLL>();
            services.AddScoped<IPhase2, Phase2>();
            services.AddScoped<IHealthEntityBLL, HealthEntityBLL>();
            services.AddScoped<IHospitalBLL, HospitalBLL>();
            services.AddScoped<IDoctorRateBLL, DoctorRateBLL>();
            services.AddScoped<IQueueBLL, QueueBLL>();
            services.AddScoped<IInventoryBLL, InventoryBLL>();
            services.AddScoped<IProcurementBLL, ProcurementBLL>();
            services.AddScoped<IHRBLL, HRBLL>();
            services.AddScoped<IAccountingBLL, AccountingBLL>();
            services.AddScoped<IHealthEntityAccessService, HealthEntityAccessService>();
            services.AddScoped<IErpDashboardBLL, ErpDashboardBLL>();
            services.AddScoped<IServicePriceBLL, ServicePriceBLL>();
            services.AddScoped<IDoctorDashboardBLL, DoctorDashboardBLL>();
            services.AddScoped<IValidationBLL, ValidationBLL>();
            services.AddScoped<IPatientLookUpBLL, PatientLookUpBLL>();
            services.AddScoped<IChangeLogBLL, ChangeLogBLL>();
            services.AddScoped<ICRMBLL, CRMBLL>();
            services.AddScoped<IInsurance_CompaniesBLL, Insurance_CompaniesBLL>();
            services.AddScoped<IDoctorAccountBLL, DoctorAccountBLL>();
            services.AddScoped<IOffersBLL, OffersBLL>();
            services.AddScoped<IPatientRelationshipTypeBLL, PatientRelationshipTypeBLL>();
            services.AddScoped<IRoyalMediaBLL, RoyalMediaBLL>();
            services.AddScoped<IMedicalConsultationFormBLL, MedicalConsultationFormBLL>();
            services.AddScoped<IMobileClinicFormBLL, MobileClinicFormBLL>();
            services.AddScoped<IMobileClinicConfirmationFormBLL, MobileClinicConfirmationFormBLL>();
            services.AddScoped<INursingServiceBLL, NursingServiceBLL>();
            services.AddScoped<INursingConfirmationBLL, NursingConfirmationBLL>();
            services.AddScoped<IMonitoringDeviceLevelBLL, MonitoringDeviceLevelBLL>();
            services.AddScoped<IMonitoringDeviceBLL, MonitoringDeviceBLL>();
            services.AddScoped<IMonitoringDeviceRequestBLL, MonitoringDeviceRequestBLL>();
            services.AddScoped<IMonitoringDeviceConfirmationBLL, MonitoringDeviceConfirmationBLL>();
            services.AddScoped<IDailyInformationBLL, DailyInformationBLL>();
            
            // Register Zoho CRM service with proper configuration
            services.Configure<SalamTech.DTO.ZohoCRM.ZohoSettings>(Configuration.GetSection("Zoho"));
            services.AddSingleton<IZohoTokenService, ZohoTokenService>();
            services.AddScoped<IZohoCrmService, ZohoCrmService>();
            services.AddScoped<IZohoChangeLogService, ZohoChangeLogService>();
            services.AddScoped<IZohoQandAService, ZohoQandAService>();
            services.AddScoped<IZohoRegistrationService, ZohoRegistrationService>();
            services.AddScoped<IZohoPatientService, ZohoPatientService>();
            services.AddScoped<IZohoProductService, ZohoProductService>();
            services.AddScoped<IZohoOffersService, ZohoOffersService>();
            services.AddScoped<IZohoClinicScheduleService, ZohoClinicScheduleService>();
            services.AddScoped<IZohoPatientBookingService, ZohoPatientBookingService>();
            services.AddScoped<IDoctorWebhookService, DoctorWebhookService>();
            services.AddScoped<IPolyClinicService, PolyClinicService>();
            services.AddScoped<IZohoPolyClinicRegistrationService, ZohoPolyClinicRegistrationService>();
            services.AddScoped<IPolyClinic, PolyClinic>();
            
            // Register Zoho Token Refresh Background Service (refreshes token every 23 hours)
            services.AddHostedService<ZohoTokenRefreshWorker>();
            //services.AddHostedService<ZohoUsersImportWorker>();

            // Register Twilio OTP Service
            services.AddScoped<TwilioOtpService>();

            // Configure AutoMapper
            services.AddScoped(provider => new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new EntityToDtoMappingProfile());
                cfg.AddProfile(new DtoToEntityMappingProfile());
            }).CreateMapper());

            // One-time startup connectivity check — NOT per-request. Fails fast on boot
            // if the database is unreachable, without paying a connection round-trip
            // on every HTTP request.
            {
                var startupConnectionString = Configuration.GetConnectionString("Connectionstring");
                using var startupConnection = new SqlConnection(startupConnectionString);
                Console.WriteLine($"Attempting to connect to database at: {startupConnection.DataSource}");
                try
                {
                    startupConnection.Open();
                    Console.WriteLine("Successfully connected to the database.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error connecting to database: {ex.Message}");
                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                    }
                    throw;
                }
            }

            // Configure database connection — a fresh SqlConnection per request scope,
            // opened lazily by EF Core (backed by ADO.NET's connection pool), instead of
            // eagerly opening/closing a throwaway connection on every request.
            services.AddScoped<IDbFactory>(provider =>
            {
                var connectionString = Configuration.GetConnectionString("Connectionstring");
                var connection = new SqlConnection(connectionString) { StatisticsEnabled = true };
                return new DbFactory(connection);
            });

            services.AddScoped(typeof(IRepository<>), typeof(BaseRepository<>));


            services.AddSwaggerGen(setup =>
            {
                setup.SwaggerDoc("v1", new OpenApiInfo { Version = "v1", Title = "SalamTech Api", Description = "Api for doctor app" });
                setup.MapType<DateOnly>(() => new OpenApiSchema { Type = "string", Format = "date", Example = new Microsoft.OpenApi.Any.OpenApiString("2026-04-08") });
                setup.MapType<DateOnly?>(() => new OpenApiSchema { Type = "string", Format = "date", Nullable = true, Example = new Microsoft.OpenApi.Any.OpenApiString("2026-04-08") });
                setup.MapType<TimeOnly>(() => new OpenApiSchema { Type = "string", Format = "time", Example = new Microsoft.OpenApi.Any.OpenApiString("12:38:06.400Z") });
                setup.MapType<TimeOnly?>(() => new OpenApiSchema { Type = "string", Format = "time", Nullable = true, Example = new Microsoft.OpenApi.Any.OpenApiString("12:38:06.400Z") });
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                setup.IncludeXmlComments(xmlPath);
                // Include 'SecurityScheme' to use JWT Authentication
                var jwtSecurityScheme = new OpenApiSecurityScheme
                {
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Name = "JWT Authentication",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Description = "Put **_ONLY_** your JWT Bearer token on textbox below!",

                    Reference = new OpenApiReference
                    {
                        Id = JwtBearerDefaults.AuthenticationScheme,
                        Type = ReferenceType.SecurityScheme
                    }
                };

                setup.AddSecurityDefinition(jwtSecurityScheme.Reference.Id, jwtSecurityScheme);

                setup.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { jwtSecurityScheme, Array.Empty<string>() }

    });

            });


        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler(errorApp =>
                {
                    errorApp.Run(async context =>
                    {
                        var exceptionFeature = context.Features.Get<IExceptionHandlerFeature>();
                        var logger = context.RequestServices.GetRequiredService<ILogger<Startup>>();
                        if (exceptionFeature?.Error != null)
                        {
                            logger.LogError(exceptionFeature.Error, "Unhandled exception on path {Path}", context.Request.Path);
                        }

                        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                        context.Response.ContentType = "application/json";

                        await context.Response.WriteAsync(JsonSerializer.Serialize(new
                        {
                            Success = false,
                            MessageCode = StatusCodes.Status500InternalServerError,
                            Message = "An internal server error occurred"
                        }));
                    });
                });
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles(); 

            var innerWwwroot = Path.Combine(env.WebRootPath ?? env.ContentRootPath, "wwwroot");
            if (Directory.Exists(innerWwwroot))
            {
                app.UseStaticFiles(new StaticFileOptions
                {
                    FileProvider = new PhysicalFileProvider(innerWwwroot),
                    RequestPath = "" // نفس الجذر
                });
            }

            app.UseRouting(); app.UseCors(x => x
                .SetIsOriginAllowed(origin => true)
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials());
            app.UseAuthentication();
            app.UseAuthorization();
            app.Use(next => context =>
            {
                context.Request.EnableBuffering();
                return next(context);
            });
            CultureInfo cultureInfoEn = new CultureInfo("en");
            CultureInfo cultureInfoAr = new CultureInfo("ar");
            cultureInfoAr.DateTimeFormat = new DateTimeFormatInfo
            {
                ShortDatePattern = "dd/MM/yyyy"
            };
            cultureInfoEn.DateTimeFormat = new DateTimeFormatInfo
            {
                ShortDatePattern = "dd/MM/yyyy"
            };

            var requestLocalizationOptions = new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture("en"),
                SupportedCultures = new[] { cultureInfoEn, cultureInfoAr },
                SupportedUICultures = new[] { cultureInfoEn, cultureInfoAr },


            };
            var culture = new RouteDataRequestCultureProvider { RouteDataStringKey = "culture" };
            if (culture.ToString().ToLower().Contains("ar"))
            {
                ErrorMessage.Culture = new System.Globalization.CultureInfo("ar-EG");
                culture.UIRouteDataStringKey = "ar-SA";
            }
            else
            {
                ErrorMessage.Culture = new System.Globalization.CultureInfo("en-US");
                culture.UIRouteDataStringKey = "en-US";
            }
            requestLocalizationOptions.AddInitialRequestCultureProvider(culture);//new RouteDataRequestCultureProvider { RouteDataStringKey = "culture" });

            app.UseRequestLocalization(requestLocalizationOptions);
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "SalamTech API V1");
            });


        }
    }
}
