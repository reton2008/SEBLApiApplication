using AdminManagement.Repository;
using AdminManagement.Repository.IRepository;
using AuthorizationManagement.Repository;
using AuthorizationManagement.Repository.IRepository;
using CommonLibrary.Repository;
using CommonLibrary.Repository.IRepository;
using cPointWebService.Data;
using DocumentManagement.Repository;
using DocumentManagement.Repository.IRepository;
using LoanDashboard.Repository;
using LoanDashboard.Repository.IRepository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using RBSManagement.Repository;
using RBSManagement.Repository.IRepository;
using System.Threading.RateLimiting;
using UserManagement.Models;
using UserManagement.Repository;
using UserManagement.Repository.IRepository;

namespace cPointWebService.Services
{
    ////******************************************************************************************
    ///     Service Name    : ServiceClassExtension
    ///		Author          : Atikur Rahaman
    ///		Purpose         : Providing API security
    ///		Creation        : 08/23/2023
    ///		====================================================================================
    ///		Modification History
    ///		Author:	 Date:        Description of change:
    ///		
    //******************************************************************************************

    public static class ServiceClassExtension
    {
        /************************************************************************************************************************/
        /************************************************ BUsiness Domain Services **********************************************/
        /************************************************************************************************************************/
        
        public static void ConfigureDomainServices(this IServiceCollection services)
        {
            services.AddSingleton<IGetLogedInUserInfo, GetLogedInUserInfo>();
            services.AddSingleton<IDepartmentRepository, DepartmentRepository>();
            services.AddSingleton<IDesignationRepository, DesignationRepository>();
            services.AddSingleton<IBranchRepository, BranchRepository>();
            services.AddSingleton<IUsersRepository, UsersRepository>();
            services.AddSingleton<IModuleRepository, ModuleRepository>();
            services.AddSingleton<IMenuRepository, MenuRepository>();
            services.AddSingleton<ILoggerManagerRepository, LoggerManagerRepository>();
            services.AddSingleton<IApiSecurityRepository, ApiSecurityRepository>();
            services.AddSingleton<ILogRepository, LogRepository>();
            services.AddSingleton<IProfileRepository, ProfileRepository>();
            services.AddSingleton<IUploadRepository, UploadRepository>();
            services.AddSingleton<IAuthorizationRepository, AuthorizationRepository>();
            //services.AddSingleton<IReportRepository, ReportRepository>();
            //services.AddSingleton<IReportServiceRepository, ReportService>();
            services.AddSingleton<IBankGuaranteeRepository, BankGuaranteeRepository>();
            services.AddSingleton<IIcrrRatingRepository, IcrrRatingRepository>();
            services.AddSingleton<IRbsMainRepository, RbsMainRepository>();
            services.AddScoped<IReportRepository, ReportRepository>();
            services.AddScoped<IReportServiceRepository, ReportService>();
            services.AddScoped<IMultiDbReportExecutor, MultiDbReportExecutor>();
            services.AddScoped<IDynamicDbConnectionFactory, DynamicDbConnectionFactory>();
            services.AddScoped<IReportExecutor, GenericReportExecutor>();
            services.AddScoped<ILoanDashBoard, LoanDashboardRepository>();

        }


        /************************************************************************************************************************/
        /********************************************** CORS Service Configuration **********************************************/
        /************************************************************************************************************************/

        public static void ConfigureCORSpolicyServices(this IServiceCollection services)
        {
            //services.AddCors(p => p.AddPolicy("corsapp", builder =>
            //{
            //    builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();

            //}));  // Adding CORS to remove cores issue 


            services.AddCors(options =>
            {
                options.AddPolicy(name: "corsapp",
                    policy =>
                    {
                        policy.WithOrigins("http://localhost:5173",
                                "http://localhost:5174",
                                "http://localhost:8080", 
                                "http://localhost:8081",
                                "http://localhost:8082",
                                "http://localhost",
                                "http://192.168.104.56:8081",
                                "http://10.140.6.22:8080",
                                "http://10.140.6.22")
                            .WithMethods("OPTIONS", "POST", "PUT", "DELETE", "GET")
                            .AllowAnyHeader() // Allows any headers
                            .SetPreflightMaxAge(TimeSpan.FromMinutes(10)); // Optional: Cache preflight response;
                    });
            });
        }

        /************************************************************************************************************************/
        /*********************************************** API Request Rate Limit *************************************************/
        /************************************************************************************************************************/

        public static void ConfigureApiRateLimiting(this IServiceCollection services) 
        {
            /************ Name: fixed, 20 reqest in 5 seconds and waiting queu 5 **************************************************/   
            services.AddRateLimiter(_ =>
            _.AddFixedWindowLimiter(policyName: "fixed", options =>
            {
                options.PermitLimit = 20;
                options.Window = TimeSpan.FromSeconds(5);
                options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                options.QueueLimit = 15;
            }));
            /**********************************************************************************************************************/



            /************ Name: sliding, 10 reqest in 5 seconds and waiting queu 0 ************************************************/
            services.AddRateLimiter(_ =>
            _.AddSlidingWindowLimiter(policyName: "sliding", options =>
            {
                options.PermitLimit = 10;
                options.Window = TimeSpan.FromSeconds(5);
                options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                options.QueueLimit = 10;
            }));
            /************************************************************************************************************************/


            /************ Name: sliding, 100 reqest in 10 seconds and waiting queu 5 ************************************************/
            services.AddRateLimiter(_ =>
            _.AddTokenBucketLimiter(policyName: "token", options =>
            {
                options.TokenLimit = 100;
                options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                options.QueueLimit = 15;
                options.ReplenishmentPeriod = TimeSpan.FromSeconds(10);
                options.TokensPerPeriod = 20;
                options.AutoReplenishment = true;
            }));
            /************************************************************************************************************************/


            /************ Name: sliding, 100 reqest in 10 seconds and waiting queu 5 ************************************************/
            services.AddRateLimiter(_ =>
            _.AddConcurrencyLimiter(policyName: "concurrency", options =>
            {
                options.PermitLimit = 20;
                options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                options.QueueLimit = 15;
            }));
            /********************************************************************************************************************/


            /************ Global policy execute for all api call, 10 reqest in 5 seconds and waiting queu 2 *********************/
            services.AddRateLimiter(_ =>
            {
                _.OnRejected = (context, _) =>
                {
                    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                    {
                        context.HttpContext.Response.Headers.RetryAfter =
                            ((int)retryAfter.TotalSeconds).ToString("5");
                    }

                    context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    context.HttpContext.Response.WriteAsync("Too many requests. Please try again later.");

                    return new ValueTask();
                };
                _.GlobalLimiter = PartitionedRateLimiter.CreateChained(
                    PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                    {
                        var userAgent = httpContext.Request.Headers.UserAgent.ToString();

                        return RateLimitPartition.GetFixedWindowLimiter
                        (userAgent, _ =>
                            new FixedWindowRateLimiterOptions
                            {
                                PermitLimit =20,
                                Window = TimeSpan.FromSeconds(5),
                                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                                QueueLimit = 15
                            });
                    }),
                    PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                    {
                        var userAgent = httpContext.Request.Headers.UserAgent.ToString();

                        return RateLimitPartition.GetFixedWindowLimiter
                        (userAgent, _ =>
                            new FixedWindowRateLimiterOptions
                            {
                                PermitLimit = 20,
                                Window = TimeSpan.FromSeconds(5),
                                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                                QueueLimit = 15
                            });
                    }));
            });
            /********************************************************************************************************************/
        }


        /************************************************************************************************************************/
        /************************************************** Role Base Policy ****************************************************/
        /************************************************************************************************************************/

        public static void ConfigureRoleBasePolicy(this IServiceCollection services) 
        {
            services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminAccess", policy => policy.RequireRole("Admin"));

                options.AddPolicy("AdminManagerAccess", policy =>
                    policy.RequireAssertion(context =>
                                context.User.IsInRole("Admin")
                                || context.User.IsInRole("Manager")));

                options.AddPolicy("UserAccess", policy =>
                    policy.RequireAssertion(context =>
                                context.User.IsInRole("Admin")
                                || context.User.IsInRole("Manager")
                                || context.User.IsInRole("User")));
            });
        }
    }
}
