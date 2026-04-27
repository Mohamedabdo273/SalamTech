using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public class RequestTypeRoyalMedia
    {
        public RequestTypeRoyalMedia()
        {
            RoyalMediaFormcs = new HashSet<RoyalMediaFormcs>();
        }

        public int Id { get; set; }
        public string Name { get; set; }

        public string NameAr { get; set; }

        public virtual ICollection<RoyalMediaFormcs> RoyalMediaFormcs { get; set; }

    }
}
