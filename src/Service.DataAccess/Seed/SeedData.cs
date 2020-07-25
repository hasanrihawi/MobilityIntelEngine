using com.Shared.Core.Consts.Attributes;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Seed
{
    internal class SeedData
    {
        internal static readonly Brand[] Brands =
        {
            new Brand() { Id = 1, ReferenceId = Guid.NewGuid(), Name = "Apple", CreateDate=DateTime.UtcNow, UpdateDate=DateTime.UtcNow },
            new Brand() { Id = 2, ReferenceId = Guid.NewGuid(), Name = "Samsung", CreateDate=DateTime.UtcNow, UpdateDate=DateTime.UtcNow },
            new Brand() { Id = 3, ReferenceId = Guid.NewGuid(), Name = "Huawei", CreateDate=DateTime.UtcNow, UpdateDate=DateTime.UtcNow },
        };

        internal static readonly AttributeName[] AttributeNames =
        {
            new AttributeName() { Id = 1, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.Capacity,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 2, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.ChargingType,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 3, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.Color,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 4, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.HeadphonesConnection,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 5, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.CPU,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 6, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.GameEdition,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 7, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.Gen,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 8, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.GPS,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 9, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.Grade,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 10, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.Graphic,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 11, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.HeadphonesType,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 12, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.Memory,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 13, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.MobileNetwork,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 14, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.Network,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 15, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.OS,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeName() { Id = 16, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.RAM,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeName() { Id = 17, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.Resolution,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 18, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.ROM,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeName() { Id = 19, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.LaptopScreen,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 20, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.WatchSize,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeName() { Id = 21, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.Smart,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 22, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.Spec,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 23, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.TouchScreen,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 24, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.HDD,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 25, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.TVSize,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
        };


        internal static readonly AttributeValue[] AttributeValues =
        {
            new AttributeValue() { Id = 1, AttributeNameId = 1, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Capacity_128GB,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 2, AttributeNameId = 1, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Capacity_1TB,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 3, AttributeNameId = 1, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Capacity_256GB,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 4, AttributeNameId = 1, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Capacity_2TB,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 5, AttributeNameId = 1, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Capacity_32GB,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 6, AttributeNameId = 1, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Capacity_512GB,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 7, AttributeNameId = 1, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Capacity_64GB,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 8, AttributeNameId = 2, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.ChargingType_Wired,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 9, AttributeNameId = 2, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.ChargingType_Wireless,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 10, AttributeNameId = 3, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Color_Black,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 11, AttributeNameId = 3, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Color_Blue ,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 12, AttributeNameId = 3, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Color_Coral,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 13, AttributeNameId = 3, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Color_Gold,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 14, AttributeNameId = 3, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Color_Green,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 15, AttributeNameId = 3, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Color_JetBlack,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 16, AttributeNameId = 3, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Color_MattBlack,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 17, AttributeNameId = 3, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Color_Perl,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 18, AttributeNameId = 3, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Color_Red,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 19, AttributeNameId = 3, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Color_RoseGold,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 20, AttributeNameId = 3, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Color_Silver,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 21, AttributeNameId = 3, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Color_Silver,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 22, AttributeNameId = 3, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Color_White,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 23, AttributeNameId = 3, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Color_Yellow,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 24, AttributeNameId = 4, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.HeadphonesConnection_Wired,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 25, AttributeNameId = 4, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.HeadphonesConnection_Wireless,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 26, AttributeNameId = 5, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.CPU_AMDA10,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 27, AttributeNameId = 5, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.CPU_AMDA6,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 28, AttributeNameId = 5, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.CPU_AMDA8,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 29, AttributeNameId = 5, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.CPU_AMDA9,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 30, AttributeNameId = 5, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.CPU_AMDRyzen3,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 31, AttributeNameId = 5, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.CPU_AMDRyzen5,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 32, AttributeNameId = 5, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.CPU_AMDRyzen7,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 33, AttributeNameId = 5, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.CPU_AMDRyzen9,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 34, AttributeNameId = 5, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.CPU_IntelCeleron,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 35, AttributeNameId = 5, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.CPU_IntelCore2Duo,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 36, AttributeNameId = 5, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.CPU_IntelCoreI3,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 37, AttributeNameId = 5, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.CPU_IntelCoreI5,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 38, AttributeNameId = 5, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.CPU_IntelCoreI7,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 39, AttributeNameId = 5, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.CPU_IntelCoreI9,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 40, AttributeNameId = 6, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.GameEdition_LIMITED,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 41, AttributeNameId = 6, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.GameEdition_PRO,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 42, AttributeNameId = 6, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.GameEdition_SLIM,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },


            new AttributeValue() { Id = 43, AttributeNameId = 7, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Gen_1,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 44, AttributeNameId = 7, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Gen_2,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 45, AttributeNameId = 7, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Gen_3,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 46, AttributeNameId = 7, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Gen_4,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 47, AttributeNameId = 7, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Gen_5,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 48, AttributeNameId = 7, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Gen_6,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 49, AttributeNameId = 7, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Gen_7,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 50, AttributeNameId = 7, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Gen_9,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 51, AttributeNameId = 7, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Gen_10,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 52, AttributeNameId = 8, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.GPS_GPS,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 53, AttributeNameId = 9, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Grade_A,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 54, AttributeNameId = 9, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Grade_B,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 55, AttributeNameId = 9, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Grade_C,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 56, AttributeNameId = 9, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Grade_D,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 57, AttributeNameId = 9, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Grade_F,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 58, AttributeNameId = 9, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Grade_New,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 59, AttributeNameId = 10, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Graphic_16GB,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 60, AttributeNameId = 10, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Graphic_1GB,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 61, AttributeNameId = 10, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Graphic_2GB,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 62, AttributeNameId = 10, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Graphic_3GB,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 63, AttributeNameId = 10, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Graphic_4GB,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 64, AttributeNameId = 10, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Graphic_6GB,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 65, AttributeNameId = 10, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Graphic_8GB,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 66, AttributeNameId = 11, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.HeadphonesType_InEar,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 67, AttributeNameId = 11, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.HeadphonesType_OnEar,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 68, AttributeNameId = 12, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Memory_12,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 69, AttributeNameId = 12, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Memory_128,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 70, AttributeNameId = 12, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Memory_16,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 71, AttributeNameId = 12, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Memory_2,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 72, AttributeNameId = 12, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Memory_24,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 73, AttributeNameId = 12, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Memory_3,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 74, AttributeNameId = 12, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Memory_32,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 75, AttributeNameId = 12, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Memory_4,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 76, AttributeNameId = 12, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Memory_6,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 77, AttributeNameId = 12, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Memory_64,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 78, AttributeNameId = 12, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Memory_8,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },


            new AttributeValue() { Id = 79, AttributeNameId = 13, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.MobileNetwork_CDMA,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 80, AttributeNameId = 13, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.MobileNetwork_GSM,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 81, AttributeNameId = 14, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Network_WiFi,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 82, AttributeNameId = 14, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Network_WiFiCellular,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },


            new AttributeValue() { Id = 83, AttributeNameId = 15, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.OS_Windows,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            //new AttributeValue() { Id = 83, AttributeNameId = 16, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.OS_Windows,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 84, AttributeNameId = 17, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Resolution_16K,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 85, AttributeNameId = 17, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Resolution_4K,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 86, AttributeNameId = 17, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Resolution_8K,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 87, AttributeNameId = 17, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Resolution_FULLHD,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 88, AttributeNameId = 17, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Resolution_HD,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 90, AttributeNameId = 19, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.LaptopScreen_11GB,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 91, AttributeNameId = 19, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.LaptopScreen_13GB,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 92, AttributeNameId = 19, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.LaptopScreen_15GB,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 93, AttributeNameId = 19, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.LaptopScreen_17GB,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 94, AttributeNameId = 20, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.WatchSize_38,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 95, AttributeNameId = 20, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.WatchSize_40,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 96, AttributeNameId = 20, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.WatchSize_42,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 97, AttributeNameId = 20, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.WatchSize_44,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 98, AttributeNameId = 21, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Smart_Smart,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 99, AttributeNameId = 22, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.Smart_Smart,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 100, AttributeNameId = 23, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.TouchScreen_TouchScreen,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 101, AttributeNameId = 24, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.HDD_128GBSSD,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 102, AttributeNameId = 24, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.HDD_1TBSATA,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 103, AttributeNameId = 24, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.HDD_1TBSSD,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 104, AttributeNameId = 24, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.HDD_1_5TBSATA,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 105, AttributeNameId = 24, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.HDD_256GBSSD,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 106, AttributeNameId = 24, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.HDD_2TBSATA,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 107, AttributeNameId = 24, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.HDD_320GBSATA,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 108, AttributeNameId = 24, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.HDD_3TBSATA,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 109, AttributeNameId = 24, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.HDD_4TBSATA,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 110, AttributeNameId = 24, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.HDD_500GBSATA,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 111, AttributeNameId = 24, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.HDD_512SSD,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

            new AttributeValue() { Id = 112, AttributeNameId = 25, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.TVSize_24,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 113, AttributeNameId = 25, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.TVSize_32,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 114, AttributeNameId = 25, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.TVSize_40,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 115, AttributeNameId = 25, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.TVSize_42,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 116, AttributeNameId = 25, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.TVSize_49,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 117, AttributeNameId = 25, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.TVSize_50,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 118, AttributeNameId = 25, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.TVSize_60,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 119, AttributeNameId = 25, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.TVSize_65,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 120, AttributeNameId = 25, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.TVSize_70,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 121, AttributeNameId = 25, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.TVSize_75,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 122, AttributeNameId = 25, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.TVSize_82,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 123, AttributeNameId = 25, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.TVSize_85,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeValue() { Id = 124, AttributeNameId = 25, ReferenceId = Guid.NewGuid(), Value = AttributeValueConsts.TVSize_20,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },

        };
    }
}
