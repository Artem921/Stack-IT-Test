using Domain.Entites;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    /// <summary>
    /// Контекст базы данных
    /// </summary>
    class DatabaseContext : DbContext
    {
        /// <summary>
        /// Тарифы
        /// </summary>
        public virtual DbSet<Tariff> Tariffs { get; set; }

        /// <summary>
        /// Лицевые счита
        /// </summary>
        public virtual DbSet<UtilityAccount> UtilityAccounts { get; set; }

        /// <summary>
        /// Типы лицевых счетов
        /// </summary>
        public virtual DbSet<UtilityAccountType> UtilityAccountTypes { get; set; }

        /// <summary>
        /// Показания счетчиков коммунальных услуг
        /// </summary>
        public virtual DbSet<UtilityReading> UtilityReadings { get; set; }

        public DatabaseContext(DbContextOptions<DatabaseContext> options)
        : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("testrsch");

            modelBuilder.Entity<UtilityAccountType>(e =>
            {
                e.ToTable("Тип Лицевого");
                e.Property(x => x.Id).HasColumnName("Ид Типа").ValueGeneratedNever();
                e.Property(x => x.MateringLevel).HasColumnName("Тип");
                e.Property(x => x.Description).HasColumnName("Описание");
            });

            modelBuilder.Entity<Tariff>(e =>
            {
                e.ToTable("Тарифы");
                e.Property(x => x.Id).HasColumnName("Ид Тарифа").ValueGeneratedNever();
                e.Property(x => x.TypeTariff).HasColumnName("Тип Тарифа");
                e.Property(x => x.PriceKwh).HasColumnName("Ставка").HasPrecision(12, 2);
                e.Property(x => x.Description).HasColumnName("Описание");
            });

            modelBuilder.Entity<UtilityAccount>(e =>
            {
                e.ToTable("Лицевые Счета");
                e.Property(x => x.Id).HasColumnName("Ид Лицевого");
                e.Property(x => x.UniqueUtilityAccountNumber).HasColumnName("Номер Лицевого");
                e.Property(x => x.Address).HasColumnName("Адрес");
                e.Property(x => x.UtilityAccountTypeId).HasColumnName("Тип Лицевого");
                e.Property(x => x.HouseAccountId).HasColumnName("Ид Лицевого Дома");
                e.Property(x => x.TariffId).HasColumnName("Ид Тарифа");

                e.HasOne(a => a.Tariff)
                 .WithMany(t => t.UtilityAccounts)
                 .HasForeignKey(a => a.TariffId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(a => a.UtilityAccountType)
                 .WithMany(t => t.UtilityAccounts)
                 .HasForeignKey(a => a.UtilityAccountTypeId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne<UtilityAccount>()
                 .WithMany()
                 .HasForeignKey(a => a.HouseAccountId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(a => a.UniqueUtilityAccountNumber).IsUnique();
            });

            modelBuilder.Entity<UtilityReading>(e =>
            {
                e.ToTable("Показания");
                e.Property(x => x.Id).HasColumnName("Ид Показания");
                e.Property(x => x.UtilityAccountId).HasColumnName("Ид Лицевого");
                e.Property(x => x.Date).HasColumnName("Дата");
                e.Property(x => x.ReadingValue).HasColumnName("Показания").HasPrecision(15, 4);

                e.HasOne(r => r.UtilityAccount)
                 .WithMany(a => a.UtilityReadings)
                 .HasForeignKey(r => r.UtilityAccountId)
                 .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
