using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClaseDeNomina
{
    internal class claUapa
    {
        public double Examen { get; set; }
        public double Plataforma { get; set; }
        public double ActitudesYValores { get; set; }
        public double TrabajoFinal { get; set; }

        public double NotaFinal { get; private set; }

        public double calcularNota()
        {
            NotaFinal = Examen + Plataforma + ActitudesYValores + TrabajoFinal;
            return NotaFinal;
        }

        public string calcularResultado()
        {
            return (NotaFinal >= 70) ? "APROBADO" : "REPROBADO";
        }

        public string calcularLiteral()
        {
            if (NotaFinal >= 90) return "A";
            if (NotaFinal >= 80) return "B";
            if (NotaFinal >= 70) return "C";
            if (NotaFinal >= 60) return "D";
            return "F";
        }
    }
}

