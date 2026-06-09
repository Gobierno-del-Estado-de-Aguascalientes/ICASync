using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFetchICA.Dto
{
    public class DataDto
    {
        public IEnumerable<EventDto>? allActivities { get; set; }
        public IEnumerable<VenueDto>? availableVenues { get; set; }
        public IEnumerable<CategoryDto>? categories { get; set; }

    }
}
