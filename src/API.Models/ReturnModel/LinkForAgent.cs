using System;

namespace com.API.Models
{
    public class LinkForAgent
    {
        public int Id { get; set; }
        public string ReferenceId { get; set; }
        public int SpecificationId { get; set; }


        //public Provider Provider { get; set; }
        public int ProviderId { get; set; }

        public bool IsActive { get; set; }

        public string URL { get; set; }

        public DateTime NextTime { get; set; }

        public byte[] Timestamp { get; set; }
    }
}