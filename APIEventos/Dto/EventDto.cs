using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFetchICA.Dto
{
    public class EventDto
    {
        public string? _id { get; set; }
        public string? activityType { get; set; }
        public string? title { get; set; }
        public string? author { get; set; }
        public EventDetails eventDetails { get; set; }
        public VenueDto? venue { get; set; }
        public IEnumerable<PriceDto>? prices { get; set; }
        public string? buyTicketsLink { get; set; }
        public CategoryDto? category { get; set; }
        public string? description { get; set; }
        public string? video { get; set; }
        public string? spotify { get; set; }
        public string? country { get; set; }
        public string? audience { get; set; }
        public string? review { get; set; }
        public bool visibility { get; set; }
        public string[]? tags { get; set; }
        public bool highlightStatus { get; set; }
        public bool isIndependent { get; set; }
        public bool showCardText { get; set; }
        public IEnumerable<ImageDto>? image { get; set; }
        public string? createdBy { get; set; }
        public int __v { get; set; }
        public string? subcatName { get; set; }
        public DateDto? eventDate { get; set; }
        public string? subcategory { get; set; }
        public long sortDate { get; set; }


    }
}
