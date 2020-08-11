using AutoMapper;
using com.API.Models;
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

            CreateMap<Category, CategoryForReturn>();
            CreateMap<CategoryForAdd, Category>();
            CreateMap<CategoryForReturn, Category>();
            CreateMap<SearchResult<Category>, SearchResult<CategoryForReturn>>();

            CreateMap<Product, ProductForReturn>();
            CreateMap<ProductForAdd, Product>();
            CreateMap<ProductForReturn, Product>();
            CreateMap<SearchResult<Product>, SearchResult<ProductForReturn>>();

            CreateMap<User, UserForReturn>();
            CreateMap<UserForAdd, User>();
            CreateMap<UserForReturn, User>();
            CreateMap<UserForUpdate, User>();
            CreateMap<User, UserForUpdate>();

            CreateMap<Link, LinkForAgent>();
            CreateMap<LinkForAgent, Link>();
            CreateMap<SearchResult<Link>, SearchResult<LinkForAgent>>();

            CreateMap<Business, BusinessForReturn>();
            CreateMap<BusinessForAdd, Business>();
            CreateMap<BusinessForReturn, Business>();



            CreateMap<RowPrice, RowPriceForReturn>();
            CreateMap<RowPriceForAdd, RowPrice>();
            CreateMap<RowPriceForReturn, RowPrice>();
            CreateMap<SearchResult<RowPrice>, SearchResult<RowPriceForReturn>>();


            CreateMap<LinkActivity, LinkActivityForReturn>();
            CreateMap<LinkActivityForAdd, LinkActivity>();
            CreateMap<LinkActivityForReturn, LinkActivity>();
            CreateMap<SearchResult<LinkActivity>, SearchResult<LinkActivityForReturn>>();

        }
    }
}
