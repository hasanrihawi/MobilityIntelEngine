using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Service.DataAccess.Model
{
    public class Edition : BaseEntity, IBaseAudit
    {
        public Product Product { get; set; }

        public long ProductId { get; set; }

        public string Name { get; set; }

        public double Open { get; set; }

        public double Close { get; set; }

        public double Highest { get; set; }

        public double Lowest { get; set; }

        public double CurrentAverage { get; set; }

        public double Ratio { get; set; }

        public long CreatedById { get; set; }

        public User CreatedBy { get; set; }

        public bool IsActive { get; set; } = false;

        [NotMapped]
        public bool IsExistInWatchList { get; set; }

        public List<EditionAttribute> Attributes { get; set; }

        public List<Specification> Specifications { get; set; }

        public void CalcRatio()
        {
            double ratio = ((CurrentAverage - Open) / Open) * 100;
            this.Ratio= double.IsInfinity(ratio) || double.IsNaN(ratio) ? 0 : Math.Round(ratio, 2);
        }
    }
}
