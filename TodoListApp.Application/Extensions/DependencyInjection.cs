using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using TodoListApp.Application.Behaviors;
using FluentValidation;
using FluentValidation.AspNetCore;
namespace TodoListApp.Application
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddApplication(this IServiceCollection services)
		{
            ///<summary>
            ///Configure MediatR to scan the Application layer assembly for all classes
            /// Any class implementing MediatR interfaces will be automatically registered.
            ///</summary>

            services.AddMediatR(cfg =>
				cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

			services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

			services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
			services.AddTransient(typeof(IPipelineBehavior<,>), typeof(UnitOfWorkBehavior<,>));

			return services;
		}
	}
}