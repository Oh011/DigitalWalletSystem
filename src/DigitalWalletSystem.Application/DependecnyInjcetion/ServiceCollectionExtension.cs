using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Application.Common.Behaviors;
using DigitalWalletSystem.Application.Features;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using UrlShortener.Application.Common.Behaviors;

namespace DigitalWalletSystem.Application.DependecnyInjcetion
{
    public static class ServiceCollectionExtension
    {


        public static IServiceCollection AddApplication(
        this IServiceCollection services)
        {



          


            services.AddMediatR(T =>
            {

                T.RegisterServicesFromAssembly(typeof(MediatRAssemblyReference).Assembly);
            });

            services.AddValidatorsFromAssembly(typeof(Application.Common.AssemblyReference).Assembly);




            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));




            return services;



        }


        }
}
