namespace ApiICA.Models
{
    public class ZonasDBModel
    {
        public int id_zona { get; set; }
        public int id_dependencia { get; set; } = 51; //Dependencia del ica
        public string d_nomzona { get; set; }
        public string Domicilio { get; set; }
        public string Latitud { get; set; }
        public string Longitud { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; } = "informacion.ica@gmail.com";

    }
}
