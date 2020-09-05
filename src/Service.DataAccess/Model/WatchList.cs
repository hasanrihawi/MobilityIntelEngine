using System.Collections.Generic;

namespace Service.DataAccess.Model
{
    public class WatchList : BaseEntity
    {
        public long UserId { get; set; }
        public User User { get; set; }

        public List<WatchListEditions> Editions { get; set; } = new List<WatchListEditions>();
    }

    public class WatchListEditions
    {
        public long WatchListId { get; set; }
        public WatchList WatchList { get; set; }

        public long EditionId { get; set; }
        public Edition Edition { get; set; }

        public bool IsExistInWatchChart { get; set; }

    }
}