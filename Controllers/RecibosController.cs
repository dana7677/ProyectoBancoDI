using ProyectoBanco.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoBanco.Controllers
{
    internal class RecibosController
    {
        private Cuenta? _cuentaSeleccionada;

        public void CambiarCuenta(Cuenta cuenta)
        {
            _cuentaSeleccionada = cuenta;

            ActualizarRecibos();
        }

        private void ActualizarRecibos()
        {
            if (_cuentaSeleccionada == null)
                return;

            // Más adelante consultaremos los recibos
            // correspondientes a esta cuenta en SQLite.
        }
    }
}
