using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFetchICA.Dto
{
    public class EventDetails
    {
        public IEnumerable<DateDto> dates { get; set; }
        public string _id { get; set; }
    }
}
