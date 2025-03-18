using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace EventMasterAdmin.Models
{
    public class EventType
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int EventCount { get; set; } = 0;
        public string EventCountString => TranslationSource.Instance.WithParam("EventTypesPage.EventCount", $"{EventCount}");
    }

}
