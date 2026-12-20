using BadmintonCourt.Contracts.Interfaces;
using BadmintonCourt.Contracts.Settings;
using BadmintonCourt.Data;
using BadmintonCourt.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BadmintonCourt.Extensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddEFConfigurtion(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(option =>
        {
            option.UseNpgsql(configuration.GetConnectionString("DataProvider"));
        });

        return services;
    }

    public static IServiceCollection RegisterApiEndpointsFromAssemblyContaining(this IServiceCollection services, Type marker)
    {
        var assembly = marker.Assembly;

        var endpointTypes = assembly.GetTypes()
            .Where(t => t.IsAssignableTo(typeof(IApiEndpoint))
                && t is { IsClass: true, IsAbstract: false, IsInterface: false });

        var serviceDescriptors = endpointTypes
            .Select(type => ServiceDescriptor.Transient(typeof(IApiEndpoint), type))
            .ToArray();

        services.TryAddEnumerable(serviceDescriptors);
        return services;
    }

    public static void MapApiEndpoints(this WebApplication app)
    {
        var endpoints = app.Services.GetRequiredService<IEnumerable<IApiEndpoint>>();
        foreach (var endpoint in endpoints)
        {
            endpoint
               .MapEndpoint(app)
               .AddEndpointFilter<ValidationFilter>()
               .AddEndpointFilter<ApiResponseFilter>();
        }
    }

    public static void AddImplementationsFromAssembly<T>(IServiceCollection services, Type marker)
    {
        var assembly = marker.Assembly;
        var implementationTypes = assembly.GetTypes()
            .Where(t => t.IsAssignableTo(typeof(T))
                && t is { IsClass: true, IsAbstract: false, IsInterface: false });

        foreach (var type in implementationTypes)
        {
            // Register every non-generic interface in the marker family, so a repository is
            // resolvable by its own interface whatever order the interfaces are listed in.
            var interfaceTypes = type.GetInterfaces()
                .Where(i => !i.IsGenericType && i != typeof(T) && i.IsAssignableTo(typeof(T)));

            foreach (var interfaceType in interfaceTypes)
            {
                services.AddScoped(interfaceType, type);
            }
        }
    }

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtSetting = new JwtSetting();
        configuration.GetSection(nameof(JwtSetting)).Bind(jwtSetting);

        if (System.Text.Encoding.UTF8.GetByteCount(jwtSetting.SecretKey ?? string.Empty) < 32)
        {
            throw new InvalidOperationException("JwtSetting:SecretKey must be at least 32 bytes. Set it with: dotnet user-secrets set \"JwtSetting:SecretKey\" <value>");
        }

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSetting.Issuer,
                ValidAudience = jwtSetting.Audience,
                IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwtSetting.SecretKey)),
                NameClaimType = "name",
                RoleClaimType = "role"
            };
        });
        return services;
    }

    public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services)
    {

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "Blog Platform API",
                Version = "v1"
            });

            // Feature classes all nest types called Request/Response, so prefix the
            // schema id with the declaring class: "GetListClub.Request", "CreateBooking.Request".
            options.CustomSchemaIds(GetSchemaId);

            //var securityScheme = new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            //{
            //    Name = "Authorization",
            //    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
            //    Scheme = "bearer",
            //    BearerFormat = "JWT",
            //    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            //    Description = "JWT Authorization header using the Bearer scheme."
            //};

            //options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, securityScheme);
            //var securityRequirement = new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
            //{
            //    {
            //        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            //        {
            //            Reference = new Microsoft.OpenApi.Models.OpenApiReference
            //            {
            //                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
            //                Id = JwtBearerDefaults.AuthenticationScheme
            //            }
            //        },
            //        Array.Empty<string>()
            //    }
            //};
            //options.AddSecurityRequirement(securityRequirement);
        });
        return services;
    }

    private static string GetSchemaId(Type type)
    {
        var name = type.Name;
        if (type.IsGenericType)
        {
            // BaseResponse<GetClubById.Response> -> "BaseResponseOfGetClubById.Response"
            var baseName = name[..name.IndexOf('`')];
            var args = string.Join("And", type.GetGenericArguments().Select(GetSchemaId));
            name = $"{baseName}Of{args}";
        }

        return type.DeclaringType is null ? name : $"{GetSchemaId(type.DeclaringType)}.{name}";
    }

}
