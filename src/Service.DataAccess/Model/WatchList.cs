using System.Collections.Generic;

namespace Service.DataAccess.Model
{
    public class WatchList : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; }

        public List<WatchListEditions> Editions { get; set; } = new List<WatchListEditions>();
    }

    public class WatchListEditions
    {
        public int WatchListId { get; set; }
        public WatchList WatchList { get; set; }

        public int EditionId { get; set; }
        public Edition Edition { get; set; }

        public bool IsExistInWatchChart { get; set; }

    }
}