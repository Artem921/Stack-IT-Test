using Application.Services.Calculations;
using Application.Services.Calculations.Interfaces;
using Application.Services.UtilityAccounts;
using Application.Services.UtilityAccounts.Interfaces;
using Application.Services.UtilityReadings;
using Application.Services.UtilityReadings.Interfaces;
using Autofac;


namespace Application
{
    /// <summary>
    /// Регистрация зависимостей.
    /// </summary>
    public class ApplicationModule : Module
    {
        /// <summary>
        /// Регистрацирует зависимости в контейнер.
        /// </summary>
        protected override void Load(ContainerBuilder builder)
        {
            builder
                .RegisterType<UtilityAccountService>()
                .As<IUtilityAccountService>()
                .InstancePerLifetimeScope();

            builder
                .RegisterType<UtilityReadingService>()
                .As<IUtilityReadingService>()
                .InstancePerLifetimeScope();

            builder
                .RegisterType<CalculationAccruedService>()
                .As<ICalculationAccruedService>()
                .InstancePerLifetimeScope();
        }
    }
}
