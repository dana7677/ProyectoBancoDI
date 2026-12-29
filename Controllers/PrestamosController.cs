
using ProyectoBanco.Models;

namespace ProyectoBanco.Controllers
{
    public class PrestamosController
    {
        private Cuenta? _cuentaSeleccionada;

        public void CambiarCuenta(Cuenta cuenta)
        {
            _cuentaSeleccionada = cuenta;

            ActualizarPrestamos();
        }

        private void ActualizarPrestamos()
        {
            if (_cuentaSeleccionada == null)
                return;

            // Más adelante consultaremos los préstamos
            // correspondientes a esta cuenta.
        }
    }
}

