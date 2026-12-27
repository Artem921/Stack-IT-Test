using Application.DTOs;
using AutoMapper;
using Domain.Entites;

namespace Application.Mapping
{
    /// <summary>
    /// Конфигурация маппинга
    /// </summary>
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<UtilityAccount, UtilityAccountDto>().ReverseMap();
            CreateMap<UtilityAccountTypeDto, UtilityAccountType>().ReverseMap();
            CreateMap<UtilityReadingDto, UtilityReading>().ReverseMap();
            CreateMap<Tariff, TariffDto>().ReverseMap();
        }
    
    }
}
