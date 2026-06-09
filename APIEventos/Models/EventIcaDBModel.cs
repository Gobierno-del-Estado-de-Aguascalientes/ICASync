namespace ApiICA.Models
{
    public class EventIcaDBModel
    {
        public int? id { get; set; } = null;
        public string id_evento_ica { get; set; }
        public string nombre { get; set; }
        public string tipo_actividad { get; set; }
        public decimal precio { get; set; }
        public string descripcion { get; set; }
        public string autor { get; set; }
        public string categoria { get; set; }
        public string lugar { get; set; }
        public bool visible { get; set; }
        public DateTime? horario { get; set; }
        public string? creado_por { get; set; }
        public DateTime? fecha_agregado { get; set; }
    }
}
