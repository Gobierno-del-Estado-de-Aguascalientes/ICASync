using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFetchICA.Dto
{
    public class VenueDto
    {
        public GeometryDto? geometry { get; set; }
        public string? _id { get; set; }
        public string? title { get; set; }
        public string? description { get; set; }
        public string[]? tags { get; set; }
        public string? hidden { get; set; }
        public string? location { get; set; }
        public decimal lat { get; set; }
        public decimal lng { get; set; }
        public decimal zoom { get; set; }
        public int order { get; set; }
        public IEnumerable<ImageDto>? image { get; set; }
        public int __v { get; set; }
        public IEnumerable<Polygons>? polygons { get; set; }
        public bool? visibility { get; set; }
        public string? category { get; set; }

    }
}
