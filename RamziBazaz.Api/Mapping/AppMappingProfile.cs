using AutoMapper;
using RamziBazaz.Api.Helpers;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Entities;

namespace RamziBazaz.Api.Mapping;

public class AppMappingProfile : Profile
{
    public AppMappingProfile()
    {
        // City
        CreateMap<City, CityDto>().ReverseMap();

        // Market
        CreateMap<Market, MarketDto>().ReverseMap();

        // Hotel
        CreateMap<Hotel, HotelDto>().ReverseMap();

        // Review
        CreateMap<Review, ReviewDto>().ReverseMap();

        // EntityImage
        CreateMap<EntityImage, EntityImageDto>();

        // BlogPost
        CreateMap<BlogPost, BlogPostDto>()
            .AfterMap((src, dest) =>
            {
                dest.DisplayTitle = LangHelper.Pick(src.TitleEn, src.TitleAr, src.TitleKu);
                dest.DisplayExcerpt = LangHelper.Pick(src.ExcerptEn, src.ExcerptAr, src.ExcerptKu);
                dest.DisplayContent = LangHelper.Pick(src.ContentEn, src.ContentAr, src.ContentKu);
            }).ReverseMap();

        // ContentPage
        CreateMap<ContentPage, ContentPageDto>()
              .AfterMap((src, dest) =>
              {
                  dest.DisplayTitle = LangHelper.Pick(src.TitleEn, src.TitleAr, src.TitleKu);
                  dest.DisplayBody = LangHelper.Pick(src.BodyEn, src.BodyAr, src.BodyKu);
              }).ReverseMap();

        CreateMap<ContentPage, ContentPageUpsertDto>().ReverseMap();

        CreateMap<ContentBlock, ContentBlockDto>()
                .AfterMap((src, dest) =>
                {
                    dest.DisplayTitle = LangHelper.Pick(src.TitleEn, src.TitleAr, src.TitleKu);
                    dest.DisplayJson = LangHelper.Pick(src.JsonEn, src.JsonAr, src.JsonKu) ?? "{}";
                }).ReverseMap();

        CreateMap<ContentBlock, ContentBlockUpsertDto>().ReverseMap();

        CreateMap<ContentPage, ContentPageWithBlocksDto>().ReverseMap();


    }
}
