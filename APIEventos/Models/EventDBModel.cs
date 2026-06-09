using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFetchICA.Models
{
    public class EventDBModel
    {
        private bool _gratis = false;
        private decimal _costo = 0;
        private string _descripcion;

        public int? id_evento { get; set; }
        public int? id_usuario { get; set; } = 1140; //usuario administrador por defecto (JOSE EMMANUEL)
        public int? id_dependencia { get; set; } = 51; //dependencia del ICA
        public int? id_zona { get; set; }
        public int id_subzona { get; set; }
        public int id_categoria { get; set; }
        public int id_perteneceA { get; set; }
        public string? nombre { get; set; }
        public string? descripcion { get { return _descripcion; } set { _descripcion = value; descripcionCorta = _descripcion; } }
        public string? descripcionCorta { get; set; }
        public int duracion { get; set; } = 60 * 60; //registra el tiempo en segundos == 1 hora
        public decimal costo { get { return _costo; } set { _costo = value; _gratis = costo <= 0; } }

        public bool gratis
        {
            get { return _gratis; }
        }
        public string link { get; set; }
        public string imagen { get; set; }
        public string fb { get; set; }
        public string tw { get; set; }
        public string inst { get; set; }
        public DateTime? fecha { get; set; }
        public bool activo { get; set; }
        public string? nombreCategoria { get; set; }
        public string? nombreLugar { get; set; }

        public string? urlImageIca { get; set; }
    }
}
