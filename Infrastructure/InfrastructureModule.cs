using Autofac;
using Infrastructure.Repositories.Accrual;
using Infrastructure.Repositories.Accrual.Interfaces;
using Infrastructure.Repositories.UtilityAccounts;
using Infrastructure.Repositories.UtilityAccounts.Interfaces;
using Infrastructure.Repositories.UtilityReadings;
using Infrastructure.Repositories.UtilityReadings.Interfaces;

namespace Infrastructure
{
    /// <summary>
    /// Регистрация зависимостей.
    /// </summary>
    public class InfrastructureModule : Module
    {
        /// <summary>
        /// Регистрацирует зависимости в контейнер.
        /// </summary>
        protected override void Load(ContainerBuilder builder)
        {
            builder
                .RegisterType<UtilityAccountRepository>()
                .As<IUtilityAccountRepository>()
                .InstancePerLifetimeScope();

            builder
                .RegisterType<UtilityReadingRepository>()
                .As<IUtilityReadingRepository>()
                .InstancePerLifetimeScope();

            builder
                .RegisterType<AccrualRepository>()
                .As<IAccrualRepository>()
                .InstancePerLifetimeScope();
        }
    }
}
