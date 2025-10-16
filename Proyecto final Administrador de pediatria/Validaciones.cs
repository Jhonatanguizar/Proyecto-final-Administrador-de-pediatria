using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Proyecto_final_Administrador_de_pediatria
{
    internal class Validaciones
    {
        public static bool EsEnteroValido(string valor)
        {
            int resultado;
            return int.TryParse(valor, out resultado);
        }
        public static bool EsDecimalValido(string valor)
        {
            decimal resultado;
            return decimal.TryParse(valor, out resultado);
        }
        public static bool EsEnteroValidoDe10Digitos(string valor)
        {
            long resultado;
            return long.TryParse(valor, out resultado) && valor.Length == 10;
        }
        public static bool EsTextoValido(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                return false;
            }
            else
            {
                return Regex.IsMatch(valor, @"^[a-zA-Zñ\s]+$");
            }

        }
    }
}
