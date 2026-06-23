using Microsoft.EntityFrameworkCore;
using TestCqrs.Data;
using TestCqrs.Mapping;
using TestCqrs.Repositories;
using TestCqrs.Repositories.ProfileRepo;
using TestCqrs.Services;
using TestCqrs.Services.ProfileService;


namespace TestCqrs.Extensions;

public static class ServiceCollectionExtensions
{
        public static IServiceCollection AddApplicationServices(this IServiceCollection services , string connectionString)
    {
              // DbContext
              services.AddDbContext<AppDbContext>(Options =>
                  Options.UseSqlServer(connectionString));

               services.AddAutoMapper(typeof(MappingProfile));

               services.AddMediatR(configuration =>
              {
                configuration.RegisterServicesFromAssembly(typeof(Program).Assembly);
              });

               services.AddScoped<IUserService , UserService>();
               services.AddScoped<IUserRepository , UserRepository>();

               services.AddScoped<IProfileService , ProfileService>();
               services.AddScoped<IProfileRepository , ProfileRepository>();
            //    services.AddScoped<   
                  
        return services;
        
    }  
}