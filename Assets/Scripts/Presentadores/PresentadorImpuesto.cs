using System;
using ExplosionesIncrementales.Flujo;
using ExplosionesIncrementales.Modelo;
using ExplosionesIncrementales.Vistas;

namespace ExplosionesIncrementales.Presentadores
{
    public class PresentadorImpuesto : IFase
    {
        private readonly EstadoJuego _estado;
        private readonly IVistaImpuesto _vista;
        private readonly IServicioLocalizacion _loc;
        private Action _alTerminar;

        public PresentadorImpuesto(EstadoJuego estado, IVistaImpuesto vista, IServicioLocalizacion loc)
        {
            _estado = estado; _vista = vista; _loc = loc;
            _vista.AlPagar += Pagar;
            _vista.AlContinuar += Continuar;
        }

        public void Iniciar(Action alTerminar)
        {
            if (!_estado.Impuestos.EsRondaDeImpuesto(_estado.Ronda)) { alTerminar(); return; }
            _alTerminar = alTerminar;
            _vista.Mostrar(
                _loc.Texto("impuesto.info", _estado.Ronda, _estado.Impuestos.MontoProximo, _estado.Dinero),
                _loc.Texto("impuesto.pagar"));
        }

        private void Pagar()
        {
            // Se toman los datos ANTES de cobrar: al pagar, el monto del próximo impuesto sube
            int monto = _estado.Impuestos.MontoProximo;
            int dineroAntes = _estado.Dinero;
            string texto;

            if (!_estado.TryPagarImpuesto())
            {
                _estado.Resultado = ResultadoPartida.Bancarrota;
                texto = _loc.Texto("impuesto.sinFondos", monto, dineroAntes);
            }
            else if (_estado.Ronda >= SistemaImpuestos.RondaFinal)
            {
                _estado.Resultado = ResultadoPartida.Victoria;
                texto = _loc.Texto("impuesto.pagadoFinal", monto, _estado.Dinero);
            }
            else
            {
                texto = _loc.Texto("impuesto.pagado", monto, _estado.Dinero, _estado.Impuestos.MontoProximo);
            }

            _vista.MostrarResultado(texto, _loc.Texto("comun.continuar"));
        }

        private void Continuar()
        {
            _vista.Ocultar();
            _alTerminar();
        }
    }
}
