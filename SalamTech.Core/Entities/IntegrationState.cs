using System;

namespace SalamTech.Core.Entities
{
    public class IntegrationState
    {
        public int Id { get; set; }
        public string Key { get; set; }
        public DateTime? ValueDateUtc { get; set; }
    }
}
