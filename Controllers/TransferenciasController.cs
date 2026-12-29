using ProyectoBanco.Models;

namespace ProyectoBanco.Controllers
{
    public class TransferenciasController
    {
        private Cuenta? _cuentaSeleccionada;

        public void CambiarCuenta(Cuenta cuenta)
        {
            _cuentaSeleccionada = cuenta;

            ActualizarTransferencias();
        }

        private void ActualizarTransferencias()
        {
            if (_cuentaSeleccionada == null)
                return;

            // Más adelante consultaremos las transferencias
            // correspondientes a esta cuenta.
        }
    }
}
