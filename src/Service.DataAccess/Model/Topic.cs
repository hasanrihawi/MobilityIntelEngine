using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Service.DataAccess.Model
{
    public class Topic : BaseEntity
    {
        public string Name { get; set; }
    }


}
