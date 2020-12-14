using Service.DataAccess.Model;
using System;

namespace Service.DataAccess.Extensions
{
    internal class SeedData
    {
        static DateTime dateTime = new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532);

        internal static readonly Business[] Businesses =
        {
            new Business() { Id = 1, ReferenceId = Guid.Parse("d4757a78-0127-4303-bab4-8f65141d915c"), Name = "MobilityIntel", CreatedDate=dateTime, UpdatedDate=dateTime,SubscriptionExpire = dateTime.AddYears(10) },
        };

        internal static readonly User[] Users =
        {
            new User() { Id = 1, BusinessId = 1, ReferenceId = Guid.Parse("c4757a78-9137-4303-bab4-8f65141d915c"), ExternalReferenceId="SeedUser", FullName = "SysUser", UserName="SysUser", CreatedDate=dateTime, UpdatedDate=dateTime },
        };

        internal static readonly Provider[] Providers =
        {
            new Provider() {Id = 1, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("d36474c2-90c7-45bd-8ae9-57bbfd499f37"), Name="Amazon",  IsMixedIterations = true, IterationPeriodByMinutes = 30},
            new Provider() {Id = 2, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("9f9e50af-45d9-43b3-98d8-a29e27c81465"), Name="ebay", IsMixedIterations = false, IterationPeriodByMinutes = 30 },
            new Provider() {Id = 3, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("6929ebed-23e4-4092-8efd-a65069bdd7db"), Name="Backmarket", IsMixedIterations = false, IterationPeriodByMinutes = 30 },
            new Provider() {Id = 4, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("ceb9ee47-b3e4-4c33-8a11-dd697c5688f4"), Name="FusionElectronix",IsMixedIterations = false, IterationPeriodByMinutes = 30 },
            new Provider() {Id = 5, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("153998ff-8ec4-492b-999a-e56137e6ab64"), Name="n1wireless", IsMixedIterations = false, IterationPeriodByMinutes = 30 },
            new Provider() {Id = 6, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("51aa6a53-6e91-4a46-a996-20a0e1ad69f5"), Name="smarter-phone", IsMixedIterations = false, IterationPeriodByMinutes = 30 },
            new Provider() {Id = 7, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("c8571f2b-214c-4045-b14c-a9d9799a7005"), Name="BuybackWorld", IsMixedIterations = false, IterationPeriodByMinutes = 30 },
            new Provider() {Id = 8, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("898659df-034f-4f8e-bc33-72dc890cce51"), Name="Becextech", IsMixedIterations = false, IterationPeriodByMinutes = 30 },
            new Provider() {Id = 9, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("1c2babbd-dbe8-4a6a-88a4-93ae8fdfe3a2"), Name="Ecrater", IsMixedIterations = false, IterationPeriodByMinutes = 30 },
            new Provider() {Id = 10, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("1084c6f8-ddf4-4e0d-acf0-1bab55a117db"), Name="Walmart", IsMixedIterations = false, IterationPeriodByMinutes = 30 },

            new Provider() {Id = 11, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("39b67102-83f1-458b-bb20-284f65ed8391"), Name="Bestbuy", IsMixedIterations = false, IterationPeriodByMinutes = 30 },
            new Provider() {Id = 12, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("f28979fb-9937-4640-a367-5939c619cbca"), Name="Newegg", IsMixedIterations = false, IterationPeriodByMinutes = 30 },
        };

        internal static readonly ProcessingTemplate[] Templates =
        {
            new ProcessingTemplate() {Id = 1, ProviderId = 1, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("d36474c2-90c7-45bd-8ae9-57bbfd499f37"), StartText="a-size-medium a-color-price priceBlockBuyingPriceString" ,EndText ="ourprice_shippingmessage", PriceExpressions = "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b" },
            new ProcessingTemplate() {Id = 2, ProviderId = 2, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("9f9e50af-45d9-43b3-98d8-a29e27c81465"), StartText="u-flL w29 vi-price" ,EndText ="isum-shipCostDiv", PriceExpressions = "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b" },
            new ProcessingTemplate() {Id = 3, ProviderId = 3, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("6929ebed-23e4-4092-8efd-a65069bdd7db"), StartText="data-test=\"price" ,EndText ="</div>", PriceExpressions = "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b" },
            new ProcessingTemplate() {Id = 4, ProviderId = 4, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("ceb9ee47-b3e4-4c33-8a11-dd697c5688f4"), StartText="data-product-price-without-tax" ,EndText ="</span>", PriceExpressions = "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b" },
            new ProcessingTemplate() {Id = 5, ProviderId = 5, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("153998ff-8ec4-492b-999a-e56137e6ab64"), StartText="product-options-bottom" ,EndText ="</span>", PriceExpressions = "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b" },
            new ProcessingTemplate() {Id = 6, ProviderId = 6, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("51aa6a53-6e91-4a46-a996-20a0e1ad69f5"), StartText="class=\"price\"" ,EndText ="</span>", PriceExpressions = "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b" },
            new ProcessingTemplate() {Id = 7, ProviderId = 7, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("c8571f2b-214c-4045-b14c-a9d9799a7005"), StartText="VariationProductPrice" ,EndText ="</span>", PriceExpressions = "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b" },
            new ProcessingTemplate() {Id = 8, ProviderId = 8, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("898659df-034f-4f8e-bc33-72dc890cce51"), StartText="itemprop=\"price\"" ,EndText ="</span>", PriceExpressions = "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b" },
            new ProcessingTemplate() {Id = 9, ProviderId = 9, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("1c2babbd-dbe8-4a6a-88a4-93ae8fdfe3a2"), StartText="class=\"btn btn-inverse\"" ,EndText ="</span>", PriceExpressions = "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b" },

            /// ebay new template (SAVE UP TO )
            new ProcessingTemplate() {Id = 10, ProviderId = 2, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("8f3ebafc-056f-11eb-adc1-0242ac120002"), StartText="mm-saleDscPrc" ,EndText ="isum-shipCostDiv", PriceExpressions = "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b", Sort = 1 },

            /// amazon new template
            new ProcessingTemplate() {Id = 11, ProviderId = 1, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("cab8910b-7b97-47dd-ac48-189eb36bdfcd"), StartText="qa-price-block-our-price" ,EndText ="</span>", PriceExpressions = "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b", Sort = 1 },

            /// Walmart
            new ProcessingTemplate() {Id = 12, ProviderId = 10, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("ec1c8472-5374-4473-a416-3332dafdaeac"), StartText="price display-inline-block arrange-fit price price--stylized" ,EndText ="</span>", PriceExpressions = "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b" },

            /// amazon
            new ProcessingTemplate() {Id = 13, ProviderId = 1, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("0af414b3-b281-46cd-8ef5-573fa00dbc4a"), StartText="a-size-medium a-color-price priceBlockDealPriceString" ,EndText ="</span>", PriceExpressions = "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b", Sort = 2 },
            new ProcessingTemplate() {Id = 14, ProviderId = 1, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("d67fade6-bac4-434f-be4e-78e2c90baebd"), StartText="a-size-base a-color-price offer-price a-text-normal" ,EndText ="</span>", PriceExpressions = "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b", Sort = 3 },

            /// ebay new template Pre-owned: Lowest price
            new ProcessingTemplate() {Id = 15, ProviderId = 2, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("be203c94-16bd-40f6-a670-de3f2a3e3f37"), StartText="display-price" ,EndText ="</span>", PriceExpressions = "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b", Sort = 2 },
            new ProcessingTemplate() {Id = 16, ProviderId = 2, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("cc9818d1-123a-4973-845c-36bde7e0c434"), StartText="notranslate" ,EndText ="</span>", PriceExpressions = "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b", Sort = 3 },

            ///amazon
            new ProcessingTemplate() {Id = 17, ProviderId = 1, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("fd9855b3-bbd9-45a9-87ef-38afea8f8882"), StartText="a-size-medium a-color-price priceBlockBuyingPriceString" ,EndText ="</span>", PriceExpressions = "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b",Sort = 4 },

            /// Bestbuy
            new ProcessingTemplate() {Id = 18, ProviderId = 11, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("2c3909b8-c292-4cb7-8c9d-1558e09af3f5"), StartText="pricing-price pricing-lib-price-8-2043-12 priceView-price" ,EndText ="Your price for this item is", PriceExpressions = "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b",Sort = 1 },

            /// Newegg
            new ProcessingTemplate() {Id = 19, ProviderId = 12, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("45df68dc-2cf1-4bf0-8c5b-e68fe5c9ec13"), StartText="product-price" ,EndText ="</strong>", PriceExpressions = "\\b(\\d{0,3},)*\\d+", Sort = 1 },
        };


        internal static readonly Market[] Markets =
        {
            new Market() {Id  = 1, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("7282f9f0-9aff-41d0-b5cb-acdf55bcd000"), Name = "US", OpenAt = new TimeSpan(12,0,0), CloseAt = new TimeSpan(20,0,0)   },
        };
    }
}
