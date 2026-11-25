using AdminManagement.Repository;
using AdminManagement.Repository.IRepository;
using CommonLibrary.Constants;
using CommonLibrary.Models;
using CommonLibrary.Repository.IRepository;
using cPointWebService.Data;
using cPointWebService.Middlewares;
using cPointWebService.Services;
using DbConnection;
using LogInManagement.Model;
using LogInManagement.Repository;
using LogInManagement.Repository.IRepository;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RBSManagement.Repository;
using RBSManagement.Repository.IRepository;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection.Metadata;
using System.Text;
using UserManagement.Models;
using UserManagement.Repository;
using UserManagement.Repository.IRepository;

/************************************************************************************************************************/
/*************************************************** Builder Configuration **********************************************/
/************************************************************************************************************************/
    EncryptionDecryption en = new EncryptionDecryption();
    var builder = WebApplication.CreateBuilder(args);
    builder.Configuration.applicationConfiguration();
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<JWTService>();   // be able to inject JWTService class inside our Controllers
    builder.Services.ConfigureCORSpolicyServices();
    builder.Services.ConfigureRoleBasePolicy();
    builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

    /********************************************************************************************************************/
    builder.Services.Configure<LdapConfig>(builder.Configuration.GetSection("Ldap"));   //Adding AD server Configuration
    builder.Services.AddScoped<ILdapAdServerRepository, LdapAdServerRepository>();
   /********************************************************************************************************************/

    builder.Services.ConfigureDomainServices();
    builder.Services.ConfigureApiRateLimiting();

    /************************************************************************************************************************/
    /************************************************* Identity User Configuration ******************************************/
    /************************************************************************************************************************/

    builder.Services.AddIdentityCore<Users>(options =>
    {
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.SignIn.RequireConfirmedEmail = true;

    }).AddRoles<IdentityRole>() // be able to add roles
      .AddRoleManager<RoleManager<IdentityRole>>() // be able to make use of RoleManager
      .AddEntityFrameworkStores<DatabaseContext>() // providing our context
      .AddSignInManager<SignInManager<Users>>() // make use of Signin manager
      .AddUserManager<UserManager<Users>>() // make use of UserManager to create users
      .AddDefaultTokenProviders(); // be able to create tokens for email confirmation                                   


    /************************************************************************************************************************/
    /************************************************* DataBase Configuration ***********************************************/
    /************************************************************************************************************************/

    var oracleVersion = builder.Configuration.GetValue<string>("ConnectionStrings:OracleVersion"); ;   //_configuration.GetValue<string>("Oracleversion");
    string connectionString = en.Decryption(builder.Configuration.GetValue<string>("ConnectionStrings:DatabaseConnection"));
    //string connectionString = builder.Configuration.GetValue<string>("ConnectionStrings:DatabaseConnection");
    string connectionString2 = en.Decryption(builder.Configuration.GetValue<string>("ConnectionStrings:DatabaseConnection2"));
    string connectionString3 = en.Decryption(builder.Configuration.GetValue<string>("ConnectionStrings:DatabaseConnection3"));
    string connectionString4 = en.Decryption(builder.Configuration.GetValue<string>("ConnectionStrings:DatabaseConnection4"));
if (!string.IsNullOrEmpty(oracleVersion))
    {
        builder.Services.AddDbContext<DatabaseContext>(o => o.UseOracle(connectionString, options => options
                                                     .UseOracleSQLCompatibility(oracleVersion)));
    }
    else
    {
        builder.Services.AddDbContext<DatabaseContext>(o => o.UseOracle(connectionString));
    }


    //if (!string.IsNullOrEmpty(oracleVersion))
    //{
    //    builder.Services.AddDbContext<DatabaseContext>(o => o.UseOracle(connectionString2, options => options
    //                                                 .UseOracleSQLCompatibility(oracleVersion)));
    //}
    //else
    //{
    //    builder.Services.AddDbContext<DatabaseContext>(o => o.UseOracle(connectionString2));
    //}

    if (!string.IsNullOrEmpty(oracleVersion))
    {
        builder.Services.AddDbContext<DatabaseContext>(o => o.UseOracle(connectionString3, options => options
                                                     .UseOracleSQLCompatibility(oracleVersion)));
    }
    else
    {
        builder.Services.AddDbContext<DatabaseContext>(o => o.UseOracle(connectionString3));
    }

if (!string.IsNullOrEmpty(oracleVersion))
{
    builder.Services.AddDbContext<DatabaseContext>(o => o.UseOracle(connectionString4, options => options
                                                 .UseOracleSQLCompatibility(oracleVersion)));
}
else
{
    builder.Services.AddDbContext<DatabaseContext>(o => o.UseOracle(connectionString4));
}

var readConnString = new DatabaseContextReadOnly(connectionString);
    builder.Services.AddSingleton<DatabaseContextReadOnly>(provider => readConnString);

var readConnString2 = new DatabaseContextReadOnly2(connectionString2);
builder.Services.AddSingleton<DatabaseContextReadOnly2>(provider => readConnString2);

var readConnString3 = new DatabaseContextReadOnly3(connectionString3);
    builder.Services.AddSingleton<DatabaseContextReadOnly3>(provider => readConnString3);

var readConnString4 = new DatabaseContextReadOnly4(connectionString4);
builder.Services.AddSingleton<DatabaseContextReadOnly4>(provider => readConnString4);

/************************************************************************************************************************/
/******************************************* Coockie Configuration **********************************************************/
/************************************************************************************************************************/

//builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
//.AddCookie(options =>
//{
//    options.Cookie.Name = "CZBAuth";
//    options.Cookie.SameSite = SameSiteMode.None; // Allow cross-site cookie sharing
//    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Require HTTPS
//    options.LoginPath = "/login"; // Path for login
//    options.LogoutPath = "/logout"; // Path for logout
//    options.Cookie.Domain = GlobalConstants.control_center_ui; // Enable cross-domain sharing
//});

/************************************************************************************************************************/
/******************************************* JWT Configuration **********************************************************/
/************************************************************************************************************************/
builder.Services.AddSwaggerGen(options =>
            {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "SEBL API APPLICATION", Version = "v1" });

            // Configure Swagger to use Bearer Token Authentication
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter your JWT token in the format 'Bearer {your token}'"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                // validate the token based on the key we have provided inside appsettings.development.json JWT:Key
                ValidateIssuerSigningKey = true,
                // the issuer singning key based on JWT:Key
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"])),
                // the issuer which in here is the api project url we are using
                ValidIssuer = builder.Configuration["JWT:Issuer"],
                ValidAudiences = new[] { "http://192.168.104.56:8080", "http://localhost:8081", "http://192.168.104.56:8081", "https://192.168.104.56:8081" },
                // validate the issuer (who ever is issuing the JWT)
                ValidateIssuer = false,
                // don't validate audience (angular side)
                ValidateAudience = false,
                ValidateLifetime = true,

                ClockSkew = TimeSpan.Zero
            };
            options.Events = new JwtBearerEvents
            {
                //OnTokenValidated = async context =>
                //{
                //    // Retrieve the token from the context
                //    var token = context.SecurityToken as JwtSecurityToken;
                //    if (token != null)
                //    {
                //        // Append the cookie
                //        context.HttpContext.Response.Cookies.Append("CZBAuth", token.RawData, new CookieOptions
                //        {
                //            HttpOnly = true,
                //            SameSite = SameSiteMode.None,
                //            Secure = true,
                //            Domain = GlobalConstants.control_center_ui,
                //            Expires = DateTime.UtcNow.AddMinutes(15)
                //        });
                //    }
                //},
                OnAuthenticationFailed = context =>
                {
                    if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                    {
                        context.Response.Headers.Add("Token-Expired", "true");
                    }
                    return Task.CompletedTask;
                }
            };
        });

    /************************************************************************************************************************/
    /************************************************* App Builder **********************************************************/
    /************************************************************************************************************************/

    var app = builder.Build();
    app.UseHsts();
    app.UseHttpsRedirection();      // Enforce application to use HTTPS rediection

    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
    }
    else 
    {
        app.UseExceptionHandler("/Error");
    }

    app.UseCors("corsapp");
    // Add this before authentication and authorization
    app.Use(async (context, next) =>
    {
        if (context.Request.Method == HttpMethods.Options)
        {
            context.Response.StatusCode = StatusCodes.Status204NoContent;
            return;
        }
        await next();
    });

    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseAntiXssMiddleware();
    app.ConfigureExceptionMiddleware();
    app.UseRateLimiter();
    app.UseAuthentication();        // Authentication verifies the identity of a user or service, and authorization determines their access rights.
    app.UseAuthorization();
    app.MapControllers();

    app.Run();

/************************************************************************************************************************/
/***************************************************** The End **********************************************************/
/************************************************************************************************************************/
