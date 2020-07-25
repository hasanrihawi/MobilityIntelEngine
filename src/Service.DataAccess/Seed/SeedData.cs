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
            new AttributeName() { Id = 4, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.Connection,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 5, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.CPU,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 6, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.Edition,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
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
            new AttributeName() { Id = 19, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.Screen,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 20, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.Size,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 21, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.Smart,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 22, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.Spec,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
            new AttributeName() { Id = 23, ReferenceId = Guid.NewGuid(), Name = AttributeNameConsts.TouchScreen,CreateDate=DateTime.UtcNow,UpdateDate=DateTime.UtcNow },
        };

    }
}
