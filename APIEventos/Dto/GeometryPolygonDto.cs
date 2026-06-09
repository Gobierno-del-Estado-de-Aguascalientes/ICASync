using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFetchICA.Dto
{
    public class GeometryPolygonDto
    {
        public string? type { get; set; }
        public IEnumerable<decimal[][]>? coordinates { get; set; }
    }
}
