using System;
using System.Globalization;

namespace LibreriaVisualFinal
{
    public class Muestra
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public string FechaRecepcion { get; set; } 
        public int TipoId { get; set; }
        public string TipoNombre { get; set; } 
        public string Resultado { get; set; } 
        public string Reactivos { get; set; } 
        public string Observaciones { get; set; }
        public bool Urgente { get; set; }
        public double VolumenMl { get; set; }


        public string DescripcionLista
        {
            get
            {
                if (DateTime.TryParse(FechaRecepcion, out DateTime fecha))
                    return TipoNombre + " · " + fecha.ToString("dd MMM yyyy", new CultureInfo("es-ES"));
                return TipoNombre + " · " + FechaRecepcion;
            }
        }
    }

    public class TipoMuestra
    {
        public int Id { get; set; } 
        public string Nombre { get; set; }
        public string Area { get; set; }
        public int Cantidad { get; set; }  

        public string NombreMostrar => Id == 0 ? "Todas las muestras" : Nombre;
        public string AreaMostrar => Id == 0 ? "Vista general" : Area;
        public string NombreArea => Nombre + " — " + Area;
        public string Icono => Id == 0 ? "\uE8A5" : "\uE8FD"; 
    }
}
