using AutoMapper;
using com.API.Models.BrandForAdd;
using com.API.Models.ReturnModel;
using com.API.Models.SearchModel;
using Service.DataAccess.Model;

namespace com.Service.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Add as many of these lines as you need to map your objects
            CreateMap<Brand, BrandForReturn>();
            CreateMap<BrandForAdd, Brand>();
            CreateMap<BrandForReturn, Brand>();
            CreateMap<SearchResult<Brand>, SearchResult<BrandForReturn>>();
        }
    }
}
