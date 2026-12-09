using System;
using System.Collections.Generic;
using System.Text;

namespace PromedioApp.Models
{
    public class CalificacionModel
    {
        public double Calificacion1 { get; set; }
        public double Calificacion2 { get; set; }
        public double Calificacion3 { get; set; }

        public double CalcularPromedio()
        {
            return (Calificacion1 + Calificacion2 + Calificacion3) / 3.0;
        }
    }
}
