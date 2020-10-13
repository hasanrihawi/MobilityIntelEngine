using com.Shared.Core.Consts.Attributes;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;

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

        internal static readonly Brand[] Brands =
        {
            new Brand() { Id = 1, ReferenceId = Guid.Parse("d4737a77-0127-4303-bab4-8f65141d910a"), Name = "Apple", CreatedDate=dateTime, UpdatedDate=dateTime , CreatedById = 1},
            new Brand() { Id = 2, ReferenceId = Guid.Parse("783c33a8-93d1-49f6-bd29-d3c59e54d4ee"), Name = "Samsung", CreatedDate=dateTime, UpdatedDate=dateTime, CreatedById = 1 },
            new Brand() { Id = 3, ReferenceId = Guid.Parse("bcfc699a-9e9d-4340-98ad-ffb3743eedd7"), Name = "Huawei", CreatedDate=dateTime, UpdatedDate=dateTime, CreatedById = 1 },

            new Brand() { Id = 4, ReferenceId = Guid.Parse("70994218-bf89-4238-a24c-c1dd67323651"), Name = "Nokia", CreatedDate=dateTime, UpdatedDate=dateTime, CreatedById = 1 },
            new Brand() { Id = 5, ReferenceId = Guid.Parse("4e09b818-f95c-4b3b-9854-5a4c33516acd"), Name = "Sony", CreatedDate=dateTime, UpdatedDate=dateTime, CreatedById = 1 },
            new Brand() { Id = 6, ReferenceId = Guid.Parse("5d4ef3a4-593b-41fa-ba87-ff266ce0f65a"), Name = "LG", CreatedDate=dateTime, UpdatedDate=dateTime, CreatedById = 1 },
            new Brand() { Id = 7, ReferenceId = Guid.Parse("9fd6b27c-ef11-47ce-86b9-1359ba64b5a3"), Name = "Google", CreatedDate=dateTime, UpdatedDate=dateTime, CreatedById = 1 },
            new Brand() { Id = 8, ReferenceId = Guid.Parse("5a55de2b-e24f-49f6-958a-c3471b136bf8"), Name = "HTC", CreatedDate=dateTime, UpdatedDate=dateTime, CreatedById = 1 },
            new Brand() { Id = 9, ReferenceId = Guid.Parse("62ea00d5-da26-4a12-9cf5-6133320933d2"), Name = "Motorola", CreatedDate=dateTime, UpdatedDate=dateTime, CreatedById = 1 },
            new Brand() { Id = 10, ReferenceId = Guid.Parse("6204fe18-1155-4a08-80ea-182accf9e23e"), Name = "Xiaomi", CreatedDate=dateTime, UpdatedDate=dateTime, CreatedById = 1 },
            new Brand() { Id = 11, ReferenceId = Guid.Parse("18e52173-68f5-461c-9b69-49e636d3b6e3"), Name = "Lenovo", CreatedDate=dateTime, UpdatedDate=dateTime, CreatedById = 1 },
            new Brand() { Id = 12, ReferenceId = Guid.Parse("a9a9ad15-8259-43f6-8e29-6c165d75b63c"), Name = "Oppo", CreatedDate=dateTime, UpdatedDate=dateTime, CreatedById = 1 },
        };

        internal static readonly AttributeName[] AttributeNames =
        {
            new AttributeName() { Id = 1, ReferenceId = Guid.Parse("f254397d-dbb6-4215-95ec-272296740fd9"), Name = AttributeNameConsts.Capacity, CreatedDate=dateTime, UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 2, ReferenceId = Guid.Parse("d2b7c05c-872d-4639-a0fc-d2119fdf0506"), Name = AttributeNameConsts.ChargingType,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 3, ReferenceId = Guid.Parse("d91f0b7d-a85b-459a-9971-46125b41e9ec"), Name = AttributeNameConsts.Color,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 4, ReferenceId = Guid.Parse("2dac6ae2-6303-4c08-88c8-e54ec9b54bfe"), Name = AttributeNameConsts.HeadphonesConnection,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 5, ReferenceId = Guid.Parse("3dc5a293-89ee-411e-9378-e94f3042da41"), Name = AttributeNameConsts.CPU,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 6, ReferenceId = Guid.Parse("d737c9a6-7c62-4b8b-ab63-2797b5889b01"), Name = AttributeNameConsts.GameEdition,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 7, ReferenceId = Guid.Parse("728b3256-701d-4c8f-a479-6911da0aceed"), Name = AttributeNameConsts.Gen,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 8, ReferenceId = Guid.Parse("2eff042c-bfd3-47d5-b4c5-e3c9d53d1816"), Name = AttributeNameConsts.GPS,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 9, ReferenceId = Guid.Parse("e4380fd5-fddf-4447-95d2-f0a2be98d738"), Name = AttributeNameConsts.Grade,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 10, ReferenceId = Guid.Parse("4accfc10-5ee7-4b0c-930b-70b3e5963ec6"), Name = AttributeNameConsts.Graphic,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 11, ReferenceId = Guid.Parse("2770e614-ba0b-4b62-8cd0-77fe68cea2ed"), Name = AttributeNameConsts.HeadphonesType,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 12, ReferenceId = Guid.Parse("33126803-83be-4326-8b93-e932d6a9eb99"), Name = AttributeNameConsts.Memory,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 13, ReferenceId = Guid.Parse("6a8ff825-6970-48d7-89a0-aa4ca04cc312"), Name = AttributeNameConsts.MobileNetwork,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 14, ReferenceId = Guid.Parse("84b576e6-a669-4954-807e-8c0c76c3a87b"), Name = AttributeNameConsts.Network,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 15, ReferenceId = Guid.Parse("5a8428c6-dd7f-448d-9e14-3c3367be11e7"), Name = AttributeNameConsts.OS,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },

            new AttributeName() { Id = 16, ReferenceId = Guid.Parse("e3c19376-91f5-499b-8dea-ace149a2bb87"), Name = AttributeNameConsts.RAM,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },

            new AttributeName() { Id = 17, ReferenceId = Guid.Parse("c35e9664-4c4b-4bb0-873e-5e0b8762f4dc"), Name = AttributeNameConsts.Resolution,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 18, ReferenceId = Guid.Parse("d6c0e801-7861-47c5-8717-f2efcda76259"), Name = AttributeNameConsts.ROM,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },

            new AttributeName() { Id = 19, ReferenceId = Guid.Parse("b8cd0c4e-09e3-4d75-b79e-ae8b7a44db45"), Name = AttributeNameConsts.LaptopScreen,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 20, ReferenceId = Guid.Parse("9546c645-79bf-4e92-b6f4-d6edbaa94708"), Name = AttributeNameConsts.WatchSize,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },

            new AttributeName() { Id = 21, ReferenceId = Guid.Parse("edad5c06-3f57-48f1-8011-f5c3937913cd"), Name = AttributeNameConsts.Smart,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 22, ReferenceId = Guid.Parse("fce59a92-33f7-417f-b312-30d65e4e1a8d"), Name = AttributeNameConsts.Spec,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 23, ReferenceId = Guid.Parse("977bf73f-a93b-447e-9fcc-2b394c04a108"), Name = AttributeNameConsts.TouchScreen,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 24, ReferenceId = Guid.Parse("475ce9b9-3018-41a2-8e89-45a5ed2e3e8f"), Name = AttributeNameConsts.HDD,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeName() { Id = 25, ReferenceId = Guid.Parse("ae48f551-af17-4983-9163-de0b6881f7a5"), Name = AttributeNameConsts.TVSize,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
        };

        internal static readonly AttributeValue[] AttributeValues =
        {
            new AttributeValue() { Id = 5, AttributeNameId = 1, ReferenceId = Guid.Parse("246d40e7-735c-497c-9eea-e0e9e735987b"), Value = AttributeValueConsts.Capacity_32GB,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },
            new AttributeValue() { Id = 7, AttributeNameId = 1, ReferenceId = Guid.Parse("c872001c-1c22-4b73-8af4-df3bf78b6a7b"), Value = AttributeValueConsts.Capacity_64GB,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 1 },
            new AttributeValue() { Id = 1, AttributeNameId = 1, ReferenceId = Guid.Parse("01ee0d37-bf7e-4f1b-b7ba-9e45a01ab6dd"), Value = AttributeValueConsts.Capacity_128GB,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 2 },
            new AttributeValue() { Id = 3, AttributeNameId = 1, ReferenceId = Guid.Parse("9e8716d8-ae12-4931-a586-bad2ac49e5da"), Value = AttributeValueConsts.Capacity_256GB,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 3 },
            new AttributeValue() { Id = 6, AttributeNameId = 1, ReferenceId = Guid.Parse("888ed4f5-ce02-4c5e-a651-3a3689d22336"), Value = AttributeValueConsts.Capacity_512GB,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 4 },
            new AttributeValue() { Id = 2, AttributeNameId = 1, ReferenceId = Guid.Parse("878dd510-e4dd-40af-ac15-cedd4d965ff4"), Value = AttributeValueConsts.Capacity_1TB,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 5 },
            new AttributeValue() { Id = 4, AttributeNameId = 1, ReferenceId = Guid.Parse("b01a3b22-70b8-4bc7-881c-cb7c8afe8363"), Value = AttributeValueConsts.Capacity_2TB,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 6 },

            new AttributeValue() { Id = 8, AttributeNameId = 2, ReferenceId = Guid.Parse("a67b07f2-3e26-4cdd-97d9-7a78e8033728"), Value = AttributeValueConsts.ChargingType_Wired,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },
            new AttributeValue() { Id = 9, AttributeNameId = 2, ReferenceId = Guid.Parse("4bb4ab86-b506-45bc-be7c-3ee0d7a8fa0a"), Value = AttributeValueConsts.ChargingType_Wireless,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 1 },

            new AttributeValue() { Id = 10, AttributeNameId = 3, ReferenceId = Guid.Parse("f9c29f18-f5ba-473f-9b22-7debae001592"), Value = AttributeValueConsts.Color_Black,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0  },
            new AttributeValue() { Id = 11, AttributeNameId = 3, ReferenceId = Guid.Parse("3b41b238-3afd-442b-a128-057007ad0735"), Value = AttributeValueConsts.Color_Blue ,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 1  },
            new AttributeValue() { Id = 12, AttributeNameId = 3, ReferenceId = Guid.Parse("bccb0952-79a2-4bc6-8243-bc84471d0ab6"), Value = AttributeValueConsts.Color_Coral,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 2  },
            new AttributeValue() { Id = 13, AttributeNameId = 3, ReferenceId = Guid.Parse("4d8985d1-d4df-4d4c-b6c7-d0e2a7ea43b8"), Value = AttributeValueConsts.Color_Gold,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 3  },
            new AttributeValue() { Id = 14, AttributeNameId = 3, ReferenceId = Guid.Parse("2917ca08-91af-4dee-8fbf-e65a60152a10"), Value = AttributeValueConsts.Color_Green,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 4  },
            new AttributeValue() { Id = 15, AttributeNameId = 3, ReferenceId = Guid.Parse("127a1f68-bf72-47b2-922f-327f717cebdd"), Value = AttributeValueConsts.Color_JetBlack,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 5  },
            new AttributeValue() { Id = 16, AttributeNameId = 3, ReferenceId = Guid.Parse("0cfe800d-03f1-4cf7-af47-5d8302135015"), Value = AttributeValueConsts.Color_MattBlack,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 6  },
            new AttributeValue() { Id = 17, AttributeNameId = 3, ReferenceId = Guid.Parse("55e23737-653d-4873-94b4-15b324c8b600"), Value = AttributeValueConsts.Color_Perl,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 7  },
            new AttributeValue() { Id = 18, AttributeNameId = 3, ReferenceId = Guid.Parse("feb2d609-20de-4ba7-a890-2bcffc3a495e"), Value = AttributeValueConsts.Color_Red,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 8  },
            new AttributeValue() { Id = 19, AttributeNameId = 3, ReferenceId = Guid.Parse("b41f5167-cb97-49c0-9737-2cfbd858292a"), Value = AttributeValueConsts.Color_RoseGold,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 9  },
            new AttributeValue() { Id = 20, AttributeNameId = 3, ReferenceId = Guid.Parse("df1afad1-5cd8-4102-aeed-0b0089c366c7"), Value = AttributeValueConsts.Color_Silver,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 10  },
            //new AttributeValue() { Id = 21, AttributeNameId = 3, ReferenceId = Guid.Parse("a7db5fc4-7122-49d1-9fc3-bdd34bcc1fb4"), Value = AttributeValueConsts.Color_Silver,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1 },
            new AttributeValue() { Id = 22, AttributeNameId = 3, ReferenceId = Guid.Parse("e9293c48-23b6-46ee-85f0-e96ac21d2dca"), Value = AttributeValueConsts.Color_White,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 11  },
            new AttributeValue() { Id = 23, AttributeNameId = 3, ReferenceId = Guid.Parse("f25a4ebc-1cf9-4d73-b681-34ca85dc47d4"), Value = AttributeValueConsts.Color_Yellow,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 12  },

            new AttributeValue() { Id = 24, AttributeNameId = 4, ReferenceId = Guid.Parse("c0b3920a-22a2-41ef-9f8c-63ea6a92b996"), Value = AttributeValueConsts.HeadphonesConnection_Wired,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },
            new AttributeValue() { Id = 25, AttributeNameId = 4, ReferenceId = Guid.Parse("06343d34-3282-4fe1-9ba8-615f5decfc56"), Value = AttributeValueConsts.HeadphonesConnection_Wireless,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 1 },

            new AttributeValue() { Id = 27, AttributeNameId = 5, ReferenceId = Guid.Parse("02341cf5-ff68-4db4-8029-f11638717e30"), Value = AttributeValueConsts.CPU_AMDA6,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },
            new AttributeValue() { Id = 28, AttributeNameId = 5, ReferenceId = Guid.Parse("112ee7a1-f882-40de-ade0-3c34c65d5a5e"), Value = AttributeValueConsts.CPU_AMDA8,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 1 },
            new AttributeValue() { Id = 29, AttributeNameId = 5, ReferenceId = Guid.Parse("a354d9b0-5a70-7671-f9b6-48d54090a5d9"), Value = AttributeValueConsts.CPU_AMDA9,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 2 },
            new AttributeValue() { Id = 26, AttributeNameId = 5, ReferenceId = Guid.Parse("f60b78fa-4cfd-4c30-8d65-c7ffd8ccc78a"), Value = AttributeValueConsts.CPU_AMDA10,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 3 },
            new AttributeValue() { Id = 30, AttributeNameId = 5, ReferenceId = Guid.Parse("84a4fd4d-6c2b-1e19-5703-29e5bcd320b6"), Value = AttributeValueConsts.CPU_AMDRyzen3,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 4 },
            new AttributeValue() { Id = 31, AttributeNameId = 5, ReferenceId = Guid.Parse("c1e82da2-d812-fdf0-7837-b586149c23d2"), Value = AttributeValueConsts.CPU_AMDRyzen5,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 5 },
            new AttributeValue() { Id = 32, AttributeNameId = 5, ReferenceId = Guid.Parse("a8e7b8d7-c584-80d0-278f-672dae2fce63"), Value = AttributeValueConsts.CPU_AMDRyzen7,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 6 },
            new AttributeValue() { Id = 33, AttributeNameId = 5, ReferenceId = Guid.Parse("49df6b48-4f2e-9e7a-64ba-20e0921d8e3d"), Value = AttributeValueConsts.CPU_AMDRyzen9,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 7 },
            new AttributeValue() { Id = 34, AttributeNameId = 5, ReferenceId = Guid.Parse("d79ab349-84e1-7e9d-8d53-3745657986cd"), Value = AttributeValueConsts.CPU_IntelCeleron,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 8 },
            new AttributeValue() { Id = 35, AttributeNameId = 5, ReferenceId = Guid.Parse("5a4d561a-1e65-d926-c25f-fc1e860a4f64"), Value = AttributeValueConsts.CPU_IntelCore2Duo,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 9 },
            new AttributeValue() { Id = 36, AttributeNameId = 5, ReferenceId = Guid.Parse("357edc67-1cde-be37-48a9-3c0926ed1d2a"), Value = AttributeValueConsts.CPU_IntelCoreI3,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 10 },
            new AttributeValue() { Id = 37, AttributeNameId = 5, ReferenceId = Guid.Parse("2159df84-8531-709a-3b4a-950eca207bd0"), Value = AttributeValueConsts.CPU_IntelCoreI5,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 11 },
            new AttributeValue() { Id = 38, AttributeNameId = 5, ReferenceId = Guid.Parse("b4183cb7-2b7f-8197-32a0-e605a5ed35b3"), Value = AttributeValueConsts.CPU_IntelCoreI7,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 12 },
            new AttributeValue() { Id = 39, AttributeNameId = 5, ReferenceId = Guid.Parse("90c21035-1d20-ce6b-b92c-707c5257249d"), Value = AttributeValueConsts.CPU_IntelCoreI9,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 13 },

            new AttributeValue() { Id = 40, AttributeNameId = 6, ReferenceId = Guid.Parse("3c9b9812-1876-7af8-7829-2373763d9871"), Value = AttributeValueConsts.GameEdition_LIMITED,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },
            new AttributeValue() { Id = 42, AttributeNameId = 6, ReferenceId = Guid.Parse("3821e18f-9f26-3c7f-78bf-b36502ef3e48"), Value = AttributeValueConsts.GameEdition_SLIM,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 1 },
            new AttributeValue() { Id = 41, AttributeNameId = 6, ReferenceId = Guid.Parse("9d51c984-983d-a724-174f-7d76e4deae3b"), Value = AttributeValueConsts.GameEdition_PRO,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 2 },


            new AttributeValue() { Id = 43, AttributeNameId = 7, ReferenceId = Guid.Parse("fd30b229-4c85-24f0-3070-2085469c7b20"), Value = AttributeValueConsts.Gen_1,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },
            new AttributeValue() { Id = 44, AttributeNameId = 7, ReferenceId = Guid.Parse("8343814d-539e-6f98-d73c-e476a952a7b9"), Value = AttributeValueConsts.Gen_2,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 1 },
            new AttributeValue() { Id = 45, AttributeNameId = 7, ReferenceId = Guid.Parse("1040ed9a-6579-8187-428c-42dbf4bfe53c"), Value = AttributeValueConsts.Gen_3,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 2 },
            new AttributeValue() { Id = 46, AttributeNameId = 7, ReferenceId = Guid.Parse("ec57b816-c930-ac85-84c9-56dcb7d4a863"), Value = AttributeValueConsts.Gen_4,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 3 },
            new AttributeValue() { Id = 47, AttributeNameId = 7, ReferenceId = Guid.Parse("fc2abc1f-181f-4732-9464-409a838c6b3a"), Value = AttributeValueConsts.Gen_5,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 4 },
            new AttributeValue() { Id = 48, AttributeNameId = 7, ReferenceId = Guid.Parse("519ff6e7-879d-4840-844b-9d128067cf22"), Value = AttributeValueConsts.Gen_6,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 5 },
            new AttributeValue() { Id = 49, AttributeNameId = 7, ReferenceId = Guid.Parse("fd4b9258-6377-48f9-beb9-c687efb7760c"), Value = AttributeValueConsts.Gen_7,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 6 },
            new AttributeValue() { Id = 50, AttributeNameId = 7, ReferenceId = Guid.Parse("cde17510-6c59-5bf6-e97c-9fedbeaf01fc"), Value = AttributeValueConsts.Gen_9,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 7 },
            new AttributeValue() { Id = 51, AttributeNameId = 7, ReferenceId = Guid.Parse("1e7819d1-9294-4362-a0fa-713d7d49864a"), Value = AttributeValueConsts.Gen_10,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 8 },

            new AttributeValue() { Id = 52, AttributeNameId = 8, ReferenceId = Guid.Parse("2a5360d5-ed45-d687-f4ae-248de132fbcd"), Value = AttributeValueConsts.GPS_GPS,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },

            new AttributeValue() { Id = 53, AttributeNameId = 9, ReferenceId = Guid.Parse("d53a1c95-7bd5-abed-2e4b-e0b980a03456"), Value = AttributeValueConsts.Grade_A,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },
            new AttributeValue() { Id = 54, AttributeNameId = 9, ReferenceId = Guid.Parse("2e01c83c-a30f-7424-3e83-ac7717cb9ac8"), Value = AttributeValueConsts.Grade_B,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 1 },
            new AttributeValue() { Id = 55, AttributeNameId = 9, ReferenceId = Guid.Parse("47b91ac8-63ab-64c7-30de-4b4c2f2af03b"), Value = AttributeValueConsts.Grade_C,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 2 },
            new AttributeValue() { Id = 56, AttributeNameId = 9, ReferenceId = Guid.Parse("52968ab0-16b0-29e5-fa7d-d28f80e6895c"), Value = AttributeValueConsts.Grade_D,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 3 },
            new AttributeValue() { Id = 57, AttributeNameId = 9, ReferenceId = Guid.Parse("7db9ce23-5c49-7dfa-14e7-eab2e4a1bf2f"), Value = AttributeValueConsts.Grade_F,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 4 },
            new AttributeValue() { Id = 58, AttributeNameId = 9, ReferenceId = Guid.Parse("b0b9458f-a9be-4e69-3f6a-7cbd0b1ad094"), Value = AttributeValueConsts.Grade_New,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 5 },

            new AttributeValue() { Id = 59, AttributeNameId = 10, ReferenceId = Guid.Parse("69dc951c-bf75-1e45-e5ea-39cae3428f23"), Value = AttributeValueConsts.Graphic_16GB,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 6 },
            new AttributeValue() { Id = 60, AttributeNameId = 10, ReferenceId = Guid.Parse("d65a9147-6978-eca6-301b-14de761edc4d"), Value = AttributeValueConsts.Graphic_1GB,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },
            new AttributeValue() { Id = 61, AttributeNameId = 10, ReferenceId = Guid.Parse("fdcb8b87-a37f-e748-43b7-9483ce81538f"), Value = AttributeValueConsts.Graphic_2GB,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 1 },
            new AttributeValue() { Id = 62, AttributeNameId = 10, ReferenceId = Guid.Parse("7ef6f89d-6934-4c89-f148-f165a7a2131d"), Value = AttributeValueConsts.Graphic_3GB,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 2 },
            new AttributeValue() { Id = 63, AttributeNameId = 10, ReferenceId = Guid.Parse("28def270-2a6a-350a-2ae8-4f70e3d69bfa"), Value = AttributeValueConsts.Graphic_4GB,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 3 },
            new AttributeValue() { Id = 64, AttributeNameId = 10, ReferenceId = Guid.Parse("cf52c406-9b16-a1b4-e80d-57f4b46d3547"), Value = AttributeValueConsts.Graphic_6GB,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 4 },
            new AttributeValue() { Id = 65, AttributeNameId = 10, ReferenceId = Guid.Parse("9086e1ed-87b4-75c2-71e8-cec123793b4a"), Value = AttributeValueConsts.Graphic_8GB,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 5 },

            new AttributeValue() { Id = 66, AttributeNameId = 11, ReferenceId = Guid.Parse("1fe6d7d3-9ace-3eae-da45-d6e1dce106cd"), Value = AttributeValueConsts.HeadphonesType_InEar,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },
            new AttributeValue() { Id = 67, AttributeNameId = 11, ReferenceId = Guid.Parse("54d008a3-d090-234f-e470-413c8e9a1d64"), Value = AttributeValueConsts.HeadphonesType_OnEar,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 1 },

            new AttributeValue() { Id = 71, AttributeNameId = 12, ReferenceId = Guid.Parse("2de3fa04-ede8-f3f0-8e1b-79f47f3454c9"), Value = AttributeValueConsts.Memory_2,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },
            new AttributeValue() { Id = 73, AttributeNameId = 12, ReferenceId = Guid.Parse("f5a5dfbc-5acd-12a3-a847-dc7835349634"), Value = AttributeValueConsts.Memory_3,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 1 },
            new AttributeValue() { Id = 75, AttributeNameId = 12, ReferenceId = Guid.Parse("2e24ea44-c5c8-4b8b-949e-e63487694290"), Value = AttributeValueConsts.Memory_4,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 2 },
            new AttributeValue() { Id = 76, AttributeNameId = 12, ReferenceId = Guid.Parse("260c08fb-01d9-4bb0-acb6-e843015a1480"), Value = AttributeValueConsts.Memory_6,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 3 },
            new AttributeValue() { Id = 78, AttributeNameId = 12, ReferenceId = Guid.Parse("062238bb-ff35-4c86-a7ab-c3ee0b438187"), Value = AttributeValueConsts.Memory_8,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 4 },
            new AttributeValue() { Id = 68, AttributeNameId = 12, ReferenceId = Guid.Parse("d8b5abe9-18fa-3c08-a0dc-c97be6d18b7c"), Value = AttributeValueConsts.Memory_12,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 5 },
            new AttributeValue() { Id = 70, AttributeNameId = 12, ReferenceId = Guid.Parse("53a19093-1628-3b0f-437b-e8cb524275bd"), Value = AttributeValueConsts.Memory_16,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 6 },
            new AttributeValue() { Id = 72, AttributeNameId = 12, ReferenceId = Guid.Parse("41d5ab39-8e4d-3206-24b0-bc03b51a76e6"), Value = AttributeValueConsts.Memory_24,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 7 },
            new AttributeValue() { Id = 74, AttributeNameId = 12, ReferenceId = Guid.Parse("dcb370c5-e717-4e9a-7061-320905d59edc"), Value = AttributeValueConsts.Memory_32,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 8 },
            new AttributeValue() { Id = 77, AttributeNameId = 12, ReferenceId = Guid.Parse("27a40dbc-398e-473c-9cbe-9dd761d23d5a"), Value = AttributeValueConsts.Memory_64,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 9 },
            new AttributeValue() { Id = 69, AttributeNameId = 12, ReferenceId = Guid.Parse("657a2f59-13c7-ce29-44ce-7fb230c010a5"), Value = AttributeValueConsts.Memory_128,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 10 },


            new AttributeValue() { Id = 79, AttributeNameId = 13, ReferenceId = Guid.Parse("9de6d29f-e4f4-49ad-997f-bbf486109d3b"), Value = AttributeValueConsts.MobileNetwork_CDMA,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },
            new AttributeValue() { Id = 80, AttributeNameId = 13, ReferenceId = Guid.Parse("10f3cae9-65ff-47a7-b6bf-75dc4cd5bc0e"), Value = AttributeValueConsts.MobileNetwork_GSM,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 1 },

            new AttributeValue() { Id = 81, AttributeNameId = 14, ReferenceId = Guid.Parse("2d1cc911-6b8b-4627-9026-5fdeaf723769"), Value = AttributeValueConsts.Network_WiFi,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },
            new AttributeValue() { Id = 82, AttributeNameId = 14, ReferenceId = Guid.Parse("cafcb9c7-a309-41a0-b194-5a1126b7ff79"), Value = AttributeValueConsts.Network_WiFiCellular,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 1 },


            new AttributeValue() { Id = 83, AttributeNameId = 15, ReferenceId = Guid.Parse("14eb7bc7-acdf-40e2-a47f-65acad6baaac"), Value = AttributeValueConsts.OS_Windows,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },

            //new AttributeValue() { Id = 83, AttributeNameId = 16, ReferenceId = Guid.Parse(""), Value = AttributeValueConsts.OS_Windows,CreateDate=dateTime,UpdateDate=dateTime },

            new AttributeValue() { Id = 88, AttributeNameId = 17, ReferenceId = Guid.Parse("3f4bb912-1de5-49fa-ab60-037c8e22f761"), Value = AttributeValueConsts.Resolution_HD,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },
            new AttributeValue() { Id = 87, AttributeNameId = 17, ReferenceId = Guid.Parse("00a91bea-54fe-4fe1-b75e-e7fa9de303f9"), Value = AttributeValueConsts.Resolution_FULLHD,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 1 },
            new AttributeValue() { Id = 85, AttributeNameId = 17, ReferenceId = Guid.Parse("ffc94c7e-d6db-45f6-abb0-45ab1716c8fa"), Value = AttributeValueConsts.Resolution_4K,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 2 },
            new AttributeValue() { Id = 86, AttributeNameId = 17, ReferenceId = Guid.Parse("58950857-dacc-49bb-abe2-19d3c423fc85"), Value = AttributeValueConsts.Resolution_8K,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 3 },
            new AttributeValue() { Id = 84, AttributeNameId = 17, ReferenceId = Guid.Parse("1806d817-d415-4cbe-82cd-7902838cbc00"), Value = AttributeValueConsts.Resolution_16K,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 4 },

            new AttributeValue() { Id = 90, AttributeNameId = 19, ReferenceId = Guid.Parse("2b3646f7-833c-42ce-80f5-5d11c60c9be5"), Value = AttributeValueConsts.LaptopScreen_11In,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },
            new AttributeValue() { Id = 91, AttributeNameId = 19, ReferenceId = Guid.Parse("d2dd5d40-cc19-413f-b28b-970be9c05631"), Value = AttributeValueConsts.LaptopScreen_13In,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 1 },
            new AttributeValue() { Id = 92, AttributeNameId = 19, ReferenceId = Guid.Parse("a8d6db45-e2ce-4f7b-9a0f-edef0fd51978"), Value = AttributeValueConsts.LaptopScreen_15In,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 2 },
            new AttributeValue() { Id = 93, AttributeNameId = 19, ReferenceId = Guid.Parse("0ab3f26d-8539-41f3-ac43-a7927cdc748c"), Value = AttributeValueConsts.LaptopScreen_17In,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 3 },

            new AttributeValue() { Id = 94, AttributeNameId = 20, ReferenceId = Guid.Parse("42a2b98d-61c6-473b-adbd-3a3d057fa172"), Value = AttributeValueConsts.WatchSize_38,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },
            new AttributeValue() { Id = 95, AttributeNameId = 20, ReferenceId = Guid.Parse("ad92424c-b2a7-4873-954c-506d0931f2b9"), Value = AttributeValueConsts.WatchSize_40,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 1 },
            new AttributeValue() { Id = 96, AttributeNameId = 20, ReferenceId = Guid.Parse("e50ace34-d3f6-4896-8b9e-681dc6813c55"), Value = AttributeValueConsts.WatchSize_42,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 2 },
            new AttributeValue() { Id = 97, AttributeNameId = 20, ReferenceId = Guid.Parse("b009e2ca-d758-46af-83ea-52d3ae57a65e"), Value = AttributeValueConsts.WatchSize_44,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 3 },

            new AttributeValue() { Id = 98, AttributeNameId = 21, ReferenceId = Guid.Parse("89d8aacd-164b-40f0-bf97-0ff01bace3ed"), Value = AttributeValueConsts.Smart_Smart,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },

            new AttributeValue() { Id = 99, AttributeNameId = 22, ReferenceId = Guid.Parse("56bc3832-e759-4083-b0a3-39c77a8bb4ef"), Value = AttributeValueConsts.Smart_Smart,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },

            new AttributeValue() { Id = 100, AttributeNameId = 23, ReferenceId = Guid.Parse("70f81946-7633-4d4a-bec6-b2e378aabceb"), Value = AttributeValueConsts.TouchScreen_TouchScreen,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },

            new AttributeValue() { Id = 101, AttributeNameId = 24, ReferenceId = Guid.Parse("91774407-46ce-4bc9-80aa-515b7c5b7740"), Value = AttributeValueConsts.HDD_128GBSSD,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },
            new AttributeValue() { Id = 105, AttributeNameId = 24, ReferenceId = Guid.Parse("f58368d0-7ee6-4681-9f93-aed8c644f728"), Value = AttributeValueConsts.HDD_256GBSSD,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 1 },
            new AttributeValue() { Id = 111, AttributeNameId = 24, ReferenceId = Guid.Parse("c8128bbf-464b-4683-a6d9-14ab944f1d15"), Value = AttributeValueConsts.HDD_512SSD,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 2 },
            new AttributeValue() { Id = 103, AttributeNameId = 24, ReferenceId = Guid.Parse("f03f19b4-f6d5-4fc5-9c5f-aebaf76ff5ec"), Value = AttributeValueConsts.HDD_1TBSSD,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 3 },
            new AttributeValue() { Id = 107, AttributeNameId = 24, ReferenceId = Guid.Parse("155798cf-d0a0-4d77-9838-38cd7700b57b"), Value = AttributeValueConsts.HDD_320GBSATA,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 4 },
            new AttributeValue() { Id = 110, AttributeNameId = 24, ReferenceId = Guid.Parse("574e5cfb-3378-4166-9b6c-80996ca2dea0"), Value = AttributeValueConsts.HDD_500GBSATA,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 5 },
            new AttributeValue() { Id = 102, AttributeNameId = 24, ReferenceId = Guid.Parse("1be6565b-e5b3-4a9f-9ded-4daaf3117b5c"), Value = AttributeValueConsts.HDD_1TBSATA,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 6 },
            new AttributeValue() { Id = 104, AttributeNameId = 24, ReferenceId = Guid.Parse("50a66cc7-4b85-4b41-9522-0461505193d4"), Value = AttributeValueConsts.HDD_1_5TBSATA,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 7 },
            new AttributeValue() { Id = 106, AttributeNameId = 24, ReferenceId = Guid.Parse("d60e900a-09cb-4ba5-a43f-9d2fb15d212c"), Value = AttributeValueConsts.HDD_2TBSATA,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 8 },
            new AttributeValue() { Id = 108, AttributeNameId = 24, ReferenceId = Guid.Parse("58c88681-f302-470b-94cc-4cce6a82982f"), Value = AttributeValueConsts.HDD_3TBSATA,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 9 },
            new AttributeValue() { Id = 109, AttributeNameId = 24, ReferenceId = Guid.Parse("3c988bc6-be71-4ef2-9a95-157da87a0fa5"), Value = AttributeValueConsts.HDD_4TBSATA,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 10 },

            new AttributeValue() { Id = 124, AttributeNameId = 25, ReferenceId = Guid.Parse("f03f5164-be60-d9f1-bfa0-a0e1857e4527"), Value = AttributeValueConsts.TVSize_20,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 0 },
            new AttributeValue() { Id = 112, AttributeNameId = 25, ReferenceId = Guid.Parse("a0e34907-acf0-4c0b-b5ca-a19c62bd9dd1"), Value = AttributeValueConsts.TVSize_24,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 1 },
            new AttributeValue() { Id = 113, AttributeNameId = 25, ReferenceId = Guid.Parse("84319d10-c7e7-4eb3-883c-c3bd79de4ed7"), Value = AttributeValueConsts.TVSize_32,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 2 },
            new AttributeValue() { Id = 114, AttributeNameId = 25, ReferenceId = Guid.Parse("e84b18c3-f84f-d489-9b25-926a015bf8e3"), Value = AttributeValueConsts.TVSize_40,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 3 },
            new AttributeValue() { Id = 115, AttributeNameId = 25, ReferenceId = Guid.Parse("dcd24f40-2386-4580-e4e2-f8a56fed2940"), Value = AttributeValueConsts.TVSize_42,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 4 },
            new AttributeValue() { Id = 116, AttributeNameId = 25, ReferenceId = Guid.Parse("7b016713-6742-f3a2-fb3a-c7c71495628f"), Value = AttributeValueConsts.TVSize_49,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 5 },
            new AttributeValue() { Id = 117, AttributeNameId = 25, ReferenceId = Guid.Parse("87bce49b-630e-1f7e-d961-36372b658467"), Value = AttributeValueConsts.TVSize_50,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 6 },
            new AttributeValue() { Id = 118, AttributeNameId = 25, ReferenceId = Guid.Parse("4fd08e4e-d7ad-ec56-c40e-4a6f4c83380c"), Value = AttributeValueConsts.TVSize_60,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 7 },
            new AttributeValue() { Id = 119, AttributeNameId = 25, ReferenceId = Guid.Parse("4b8b8d5a-fede-daec-8683-ed6271a8dc15"), Value = AttributeValueConsts.TVSize_65,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 8 },
            new AttributeValue() { Id = 120, AttributeNameId = 25, ReferenceId = Guid.Parse("2faef36b-98df-6c13-58e4-104b1ba8073d"), Value = AttributeValueConsts.TVSize_70,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 9 },
            new AttributeValue() { Id = 121, AttributeNameId = 25, ReferenceId = Guid.Parse("89408e8c-471e-59d4-ca41-6c1d9be73909"), Value = AttributeValueConsts.TVSize_75,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 10 },
            new AttributeValue() { Id = 122, AttributeNameId = 25, ReferenceId = Guid.Parse("2c25703e-2085-bf2a-b324-798fe85cac72"), Value = AttributeValueConsts.TVSize_82,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 11 },
            new AttributeValue() { Id = 123, AttributeNameId = 25, ReferenceId = Guid.Parse("96ab5202-5ed5-3f1e-da6c-5f21b1627590"), Value = AttributeValueConsts.TVSize_85,CreatedDate=dateTime,UpdatedDate=dateTime, CreatedById = 1, Sort= 12 },

        };

        internal static readonly Category[] Categories =
        {
            new Category() { Id = 1, ReferenceId = Guid.Parse("0800bdee-fff7-43d8-8c62-911ad1d5488b"), CreatedById = 1, CreatedDate = dateTime, UpdatedDate = dateTime, Name = "Phone" },
            new Category() { Id = 2, ReferenceId = Guid.Parse("564c4382-c0c1-47e4-aaf5-330bd68b7702"), CreatedById = 1, CreatedDate = dateTime, UpdatedDate = dateTime, Name = "Tablet" },
            new Category() { Id = 3, ReferenceId = Guid.Parse("2c408f1d-1688-4dcd-8177-8c68845ac2f0"), CreatedById = 1, CreatedDate = dateTime, UpdatedDate = dateTime, Name = "Smart Watch" },
            new Category() { Id = 4, ReferenceId = Guid.Parse("0e25a406-68f7-4e06-9e90-f9e8fca07006"), CreatedById = 1, CreatedDate = dateTime, UpdatedDate = dateTime, Name = "Gaming Console" },
            new Category() { Id = 5, ReferenceId = Guid.Parse("c3b85d21-c5fe-49c4-8c12-1d22cddeac88"), CreatedById = 1, CreatedDate = dateTime, UpdatedDate = dateTime, Name = "Laptop" },
            new Category() { Id = 6, ReferenceId = Guid.Parse("ab355244-125a-49ef-a80e-ce797fc4fdcf"), CreatedById = 1, CreatedDate = dateTime, UpdatedDate = dateTime, Name = "Television" },
            new Category() { Id = 7, ReferenceId = Guid.Parse("93565086-1008-47d2-bc90-03ba929d97ec"), CreatedById = 1, CreatedDate = dateTime, UpdatedDate = dateTime, Name = "TV Box" },
            new Category() { Id = 8, ReferenceId = Guid.Parse("d9b6b403-cd0b-4c2e-aa06-8a618eecdf87"), CreatedById = 1, CreatedDate = dateTime, UpdatedDate = dateTime, Name = "Headphone" },
            new Category() { Id = 9, ReferenceId = Guid.Parse("191f05b6-6b6c-4ee8-af0c-a8d4d6c2b6be"), CreatedById = 1, CreatedDate = dateTime, UpdatedDate = dateTime, Name = "Speaker" },
        };

        internal static readonly CategoryAttribute[] CategoryAttributes =
        {
            ///Phone
            new CategoryAttribute() {Id=1, CategoryId = 1,ReferenceId = new Guid("032604df-0556-4a54-83e2-cdbd3e70abea"),  AttributeNameId = 1,IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=2, CategoryId = 1,ReferenceId = new Guid("8610f73c-a9c7-45e2-8d26-4e2265bcd848"),  AttributeNameId = 13, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=3, CategoryId = 1,ReferenceId = new Guid("8e8517ad-ca74-4e43-8d6f-d363c288fa0c"), AttributeNameId = 3,IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=4, CategoryId = 1,ReferenceId = new Guid("b2a434ad-7746-4413-bffe-3e816064befa"), AttributeNameId = 9,IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=5, CategoryId = 1,ReferenceId = new Guid("15df3fae-6d70-42db-8375-82dd40cc52b9"), AttributeNameId = 22, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            ///Tablet
            new CategoryAttribute() {Id=6, CategoryId = 2,ReferenceId = new Guid("15df3fae-2d75-42db-8375-82dd40cc52b9"),  AttributeNameId = 1, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=7, CategoryId = 2,ReferenceId = new Guid("15df3fae-3d71-42db-8375-82dd40cc52b9"),  AttributeNameId = 14, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=8, CategoryId = 2,ReferenceId = new Guid("4d16526a-f5bb-4c2a-af63-1b47b09e499e"),  AttributeNameId = 3, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=9, CategoryId = 2,ReferenceId = new Guid("15df3fae-5d73-42db-8375-82dd40cc52b9"),  AttributeNameId = 9, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=10, CategoryId = 2,ReferenceId =  new Guid("25df3fae-5d76-42db-8375-82dd40cc52b9"), AttributeNameId = 22, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            ///Smart Watch
            new CategoryAttribute() {Id=11, CategoryId = 3,ReferenceId = new Guid("7592d657-6c30-4c84-968e-d4cf35d3e9f9"), AttributeNameId = 1, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=12, CategoryId = 3,ReferenceId = new Guid("46b9e41b-0fb1-4f3a-a5e2-c6c8cd975043"), AttributeNameId = 14, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=13, CategoryId = 3,ReferenceId = new Guid("15df3fae-9d72-42db-8375-82dd40cc52b9"), AttributeNameId = 3, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=14, CategoryId = 3,ReferenceId = new Guid("7dc3919a-a887-40af-ba04-c58785ff0dff"), AttributeNameId = 9, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=15, CategoryId = 3,ReferenceId = new Guid("7fbf4e9b-00a0-40f5-8eec-497cfc41b6ae"), AttributeNameId = 20, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=16, CategoryId = 3,ReferenceId = new Guid("6330eb1a-1e86-465e-9bd7-623f1dd08be2"), AttributeNameId = 8, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            ///Gaming Console
            new CategoryAttribute() {Id=17, CategoryId = 4, ReferenceId = new Guid("caa3b4f6-322b-4019-a2f8-03498be48342"), AttributeNameId = 1, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=18, CategoryId = 4, ReferenceId = new Guid("23af5bed-82fb-497a-9df4-817547e7e4a5"), AttributeNameId = 3, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=19, CategoryId = 4, ReferenceId = new Guid("353b86a1-7d37-4571-905a-0e3ea0ba44ef"), AttributeNameId = 6, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=20, CategoryId = 4, ReferenceId = new Guid("b34c97d3-905b-4bfb-a5be-9391b64d8b8c"), AttributeNameId = 9, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            ///Laptop													
            new CategoryAttribute() {Id=21, CategoryId = 5, ReferenceId = new Guid("c728d940-a93b-492c-915e-d3e45b95365f"), AttributeNameId = 5, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=22, CategoryId = 5, ReferenceId = new Guid("acce1287-d483-4950-83bf-a6abd5d25ec7"), AttributeNameId = 7, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=23, CategoryId = 5, ReferenceId = new Guid("0991b01f-b6d4-4d4b-be8b-c93be87717d7"), AttributeNameId = 24, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=24, CategoryId = 5, ReferenceId = new Guid("7a136313-5ae1-4d60-872d-600fa7250045"), AttributeNameId = 3, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=25, CategoryId = 5, ReferenceId = new Guid("a071e656-bca3-4e1a-b662-f686362b127f"), AttributeNameId = 9, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=26, CategoryId = 5, ReferenceId = new Guid("e4ee507d-2e95-4128-82bc-8f1ef73d7e1f"), AttributeNameId = 19, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=27, CategoryId = 5, ReferenceId = new Guid("705c3868-61e0-4261-ab8f-73dcd8ca26c2"), AttributeNameId = 12, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=28, CategoryId = 5, ReferenceId = new Guid("49aeb52a-fb2c-4d1a-a9e4-556dca56afcf"), AttributeNameId = 10, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=29, CategoryId = 5, ReferenceId = new Guid("30975c13-70e8-4786-bc82-2b1021ba9442"), AttributeNameId = 23, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=30, CategoryId = 5, ReferenceId = new Guid("26ea7463-5ec2-407f-abdb-c88fc21ff301"), AttributeNameId = 15, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            ///Television
            new CategoryAttribute() {Id=31, CategoryId = 6, ReferenceId = new Guid("8e00afcf-0c00-4a14-839d-b1efbf57ec24"),  AttributeNameId = 21, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=33, CategoryId = 6, ReferenceId = new Guid("582f2a63-0861-4abc-89b2-ccfb38c2df8f"),  AttributeNameId = 17, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=34, CategoryId = 6, ReferenceId = new Guid("c3b72b43-a084-4c2c-9be2-df87b7709247"),  AttributeNameId = 9, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=35, CategoryId = 6, ReferenceId = new Guid("635781d8-39b8-4802-82dc-4cfc28cebeaf"),  AttributeNameId = 25, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            ///Headphones
            new CategoryAttribute() {Id=36, CategoryId = 8, ReferenceId = new Guid("6588e2a1-ce29-45fa-9488-48f6cf58614d"), AttributeNameId = 4, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=37, CategoryId = 8, ReferenceId = new Guid("47520495-6e9b-4a72-b485-13fbd92be57a"), AttributeNameId = 2, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=38, CategoryId = 8, ReferenceId = new Guid("9b181b2a-6b3e-4227-b720-8aa625e77a4f"), AttributeNameId = 11, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=39, CategoryId = 8, ReferenceId = new Guid("871105a0-d0b0-4d3e-9b2c-102a804ed33a"), AttributeNameId = 9, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            ///TV Box                                                     
            new CategoryAttribute() {Id=40, CategoryId = 7, ReferenceId = new Guid("6700867e-d3b7-4db7-815f-44d5489ede3f"), AttributeNameId = 16, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=41, CategoryId = 7, ReferenceId = new Guid("c5c17cb3-ba28-4f21-a509-eb56023c9fd9"), AttributeNameId = 18, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=42, CategoryId = 7, ReferenceId = new Guid("cc7b65bb-df23-4159-9b12-1b3cd0852346"), AttributeNameId = 17, IsEditionAttribute = true, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=43, CategoryId = 7, ReferenceId = new Guid("4f2844db-ce0d-4b05-8d4a-e2876bd9a251"), AttributeNameId = 9, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            ///Speaker                                                    
            new CategoryAttribute() {Id=44, CategoryId = 9, ReferenceId = new Guid("450ecadc-ba1e-4970-8ce4-265793b2dd8c"), AttributeNameId = 3, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
            new CategoryAttribute() {Id=45, CategoryId = 9, ReferenceId = new Guid("f71db21d-ae8f-4fe8-a905-6eb64da29e65"), AttributeNameId = 9, IsEditionAttribute = false, CreatedDate = dateTime, UpdatedDate = dateTime },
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
        };

        internal static readonly ProcessingTemplate[] Templates =
        {
            new ProcessingTemplate() {Id = 1, ProviderId = 1, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("d36474c2-90c7-45bd-8ae9-57bbfd499f37"), StartText="a-size-medium a-color-price priceBlockBuyingPriceString" ,EndText ="ourprice_shippingmessage", PriceExpressions = "\\d+.\\d\\d" },
            new ProcessingTemplate() {Id = 2, ProviderId = 2, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("9f9e50af-45d9-43b3-98d8-a29e27c81465"), StartText="u-flL w29 vi-price" ,EndText ="isum-shipCostDiv", PriceExpressions = "\\d+\\.\\d\\d" },
            new ProcessingTemplate() {Id = 3, ProviderId = 3, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("6929ebed-23e4-4092-8efd-a65069bdd7db"), StartText="data-test=\"price" ,EndText ="</div>", PriceExpressions = "\\d+\\.\\d\\d" },
            new ProcessingTemplate() {Id = 4, ProviderId = 4, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("ceb9ee47-b3e4-4c33-8a11-dd697c5688f4"), StartText="data-product-price-without-tax" ,EndText ="</span>", PriceExpressions = "\\d+.\\d\\d" },
            new ProcessingTemplate() {Id = 5, ProviderId = 5, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("153998ff-8ec4-492b-999a-e56137e6ab64"), StartText="product-options-bottom" ,EndText ="</span>", PriceExpressions = "\\d+\\.\\d\\d" },
            new ProcessingTemplate() {Id = 6, ProviderId = 6, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("51aa6a53-6e91-4a46-a996-20a0e1ad69f5"), StartText="class=\"price\"" ,EndText ="</span>", PriceExpressions = "\\d+.\\d\\d" },
            new ProcessingTemplate() {Id = 7, ProviderId = 7, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("c8571f2b-214c-4045-b14c-a9d9799a7005"), StartText="VariationProductPrice" ,EndText ="</span>", PriceExpressions = "\\d+.\\d\\d" },
            new ProcessingTemplate() {Id = 8, ProviderId = 8, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("898659df-034f-4f8e-bc33-72dc890cce51"), StartText="itemprop=\"price\"" ,EndText ="</span>", PriceExpressions = "\\d+.\\d\\d" },
            new ProcessingTemplate() {Id = 9, ProviderId = 9, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("1c2babbd-dbe8-4a6a-88a4-93ae8fdfe3a2"), StartText="class=\"btn btn-inverse\"" ,EndText ="</span>", PriceExpressions = "\\d+.\\d\\d" },

            ///ebay new template (SAVE UP TO )
            new ProcessingTemplate() {Id = 10, ProviderId = 2, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("8f3ebafc-056f-11eb-adc1-0242ac120002"), StartText="mm-saleDscPrc" ,EndText ="isum-shipCostDiv", PriceExpressions = "\\d+.\\d\\d", Sort = 1 },

            ///amazon new template
            new ProcessingTemplate() {Id = 11, ProviderId = 1, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("cab8910b-7b97-47dd-ac48-189eb36bdfcd"), StartText="qa-price-block-our-price" ,EndText ="</span>", PriceExpressions = "\\d+.\\d\\d", Sort = 1 },

            /// Walmart
            new ProcessingTemplate() {Id = 12, ProviderId = 10, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("ec1c8472-5374-4473-a416-3332dafdaeac"), StartText="price display-inline-block arrange-fit price price--stylized" ,EndText ="</span>", PriceExpressions = "\\d+.\\d\\d" },

        };


        internal static readonly Product[] Products =
        {
            new Product() {Id  = 1, BrandId = 1, CategoryId = 1, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("7282f9f0-9aff-41d8-b5cb-acdf55bcd5f0"), Name = "iPhone XS", CreatedById = 1, IsActive = true,   },
        };

        internal static readonly Market[] Markets =
        {
            new Market() {Id  = 1, CreatedDate = dateTime, UpdatedDate = dateTime, ReferenceId = new Guid("7282f9f0-9aff-41d0-b5cb-acdf55bcd000"), Name = "US", OpenAt = new TimeSpan(12,0,0), CloseAt = new TimeSpan(20,0,0)   },
        };
    }
}
