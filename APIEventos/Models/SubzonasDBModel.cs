namespace ApiICA.Models
{
    public class SubzonasDBModel
    {
        public int id_zona { get; set; }
        public int id_subzona { get; set; }
        public string d_nomsubzona { get; set; }
        public string Latitud { get; set; }
        public string Longitud { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; } = "informacion.ica@gmail.com";
        public int activo { get; set; } = 1;
    }
}
