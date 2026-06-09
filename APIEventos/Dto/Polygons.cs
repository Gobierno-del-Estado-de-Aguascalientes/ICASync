using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFetchICA.Dto
{
    public class Polygons
    {
        public string? type { get; set; }
        public PropertyDto? properties { get; set; }
        public GeometryPolygonDto? geometry { get; set; }
    }
}
