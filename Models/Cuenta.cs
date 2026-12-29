using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoBanco.Models
{
    public class Cuenta
    {
        public int IdCuenta { get; set; }

        public string Nombre { get; set; }

        public string IBAN { get; set; }

        public decimal Saldo { get; set; }

        public string TipoCuenta { get; set; }

        public Cuenta(int idCuenta, string nombre, string iban,
                      decimal saldo, string tipoCuenta)
        {
            IdCuenta = idCuenta;
            Nombre = nombre;
            IBAN = iban;
            Saldo = saldo;
            TipoCuenta = tipoCuenta;
        }
    }
}
