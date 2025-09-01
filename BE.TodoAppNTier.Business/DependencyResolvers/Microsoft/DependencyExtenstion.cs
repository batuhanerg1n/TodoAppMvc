using AutoMapper;
using BE.TodoAppNTier.Business.Interfaces;
using BE.TodoAppNTier.Business.Mappings.AutoMapper;
using BE.TodoAppNTier.Business.Services;
using BE.TodoAppNTier.Business.ValidationRules;
using BE.TodoAppNTier.DataAccess.Contexts;
using BE.TodoAppNTier.DataAccess.UnitOfWork;
using BE.TodoAppNTier.Dtos.WorkDtos;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BE.TodoAppNTier.Business.DependencyResolvers.Microsoft
{
    public static class DependencyExtenstion
    {
        public static IServiceCollection AddDependencies(this IServiceCollection services)
        {
            services.AddDbContext<TodoContext>(opt =>
            {
                
                opt.UseSqlServer("server=.\\SQLEXPRESS; database=TodoDb; integrated security=True; TrustServerCertificate=True");
                opt.LogTo(Console.WriteLine,LogLevel.Information);
            });
            services.AddAutoMapper(cfg => cfg.AddProfile<WorkProfile>());
            services.AddScoped<IUow, Uow>();
            services.AddScoped<IWorkService, WorkService>();
            services.AddTransient<IValidator<WorkCreateDto>, WorkCreateDtoValidator>();
            services.AddTransient<IValidator<WorkUpdateDto>, WorkUpdateDtoValidator>();

            return services;
        }
    }
}
