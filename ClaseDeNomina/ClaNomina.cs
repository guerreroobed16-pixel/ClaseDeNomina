using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace ClaseDeNomina
{
    public class claNomina
    {
        public double SueldoBruto { get; set; }

        public double CalcularAfp()
        {
            return SueldoBruto * 0.0287;
        }

        public double CalcularArs()
        {
            return SueldoBruto * 0.0304;
        }

        public double CalcularIsr()
        {
            if (SueldoBruto > 34685)
                return SueldoBruto * 0.15;
            else
                return 0;
        }

        public double TotalDescuento()
        {
            return CalcularAfp() + CalcularArs() + CalcularIsr();
        }

        public double SueldoNeto()
        {
            return SueldoBruto - TotalDescuento();
        }
    }
}