using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFetchICA.Dto
{
    public class CategoryDto
    {
        public string? _id { get; set; }
        public string? name { get; set; }
        public string? color { get; set; }
        public string? formId { get; set; }
        public IEnumerable<SubCategoryDto>? subcats { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
    }
}
