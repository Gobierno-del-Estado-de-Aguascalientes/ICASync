using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFetchICA.Models
{
    public class HorarioDBModel
    {
        public int id_horario { get; set; }
        public int id_evento { get; set; }
        public DateTime? horario { get; set; }
        public DateTime? fecha { get; set; }
        public bool activo { get; set; }
        public string nombreEvento { get; set; }
        public int id_dependencia { get; set; } = 51; //dependencia del ICA
        public string? descripcionCorta { get; internal set; }
    }
}
