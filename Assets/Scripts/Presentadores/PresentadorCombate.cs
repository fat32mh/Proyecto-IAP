using System;
using ExplosionesIncrementales.Flujo;
using ExplosionesIncrementales.Modelo;
using ExplosionesIncrementales.Vistas;

namespace ExplosionesIncrementales.Presentadores
{
    public class PresentadorCombate : IFase
    {
        private readonly EstadoJuego _estado;
        private readonly ModeloCombate _modelo;
        private readonly IVistaCombate _vista;
        private readonly IServicioLocalizacion _loc;
        private Action _alTerminar;
        private bool _activa;

        public PresentadorCombate(EstadoJuego estado, ModeloGrilla grilla,
                                  IVistaCombate vista, IServicioLocalizacion loc)
        {
            _estado = estado; _vista = vista; _loc = loc;
            _modelo = new ModeloCombate(estado, grilla);

            // El modelo avisa, el presentador le ordena a la vista
            _modelo.AlAparecerEnemigo += e => _vista.CrearEnemigo(e.Id, e.Celda, EstilosEnemigos.De(e.Definicion.Nombre));
            _modelo.AlMoverseEnemigo += e => _vista.MoverEnemigo(e.Id, e.Celda);
            _modelo.AlMorirEnemigo += e => _vista.QuitarEnemigo(e.Id);
            _modelo.AlAparecerMoneda += m => _vista.CrearMoneda(m.Id, m.Celda, m.Valor >= 2);
            _modelo.AlQuitarseMoneda += m => _vista.QuitarMoneda(m.Id);
            _modelo.AlExplotar += casillas => _vista.MostrarExplosion(casillas);
            _modelo.AlMoverseJugador += celda => _vista.MostrarJugador(celda);

            // La vista avisa, el presentador decide
            _vista.AlActualizar += Actualizar;
            _vista.AlPedirMovimiento += direccion => { if (_activa) _modelo.MoverJugador(direccion); };

            _vista.DibujarGrilla(grilla.Ancho, grilla.Alto);
        }

        public void Iniciar(Action alTerminar)
        {
            _alTerminar = alTerminar;
            _modelo.Comenzar();
            _activa = true;
            _vista.Activar(true);
            MostrarHud();
        }

        private void Actualizar(float deltaTiempo)
        {
            if (!_activa) return;

            _modelo.Avanzar(deltaTiempo);
            MostrarHud();
            if (_modelo.Terminada) Terminar();
        }

        private void MostrarHud()
        {
            int segundos = (int)Math.Ceiling(Math.Max(0f, _modelo.TiempoRestante));
            // Dinero disponible (acumulado) + lo ganado en esta ronda
            _vista.MostrarHud(_loc.Texto("hud.ronda", _modelo.NumeroRonda, segundos,
                _estado.Dinero, _modelo.GananciasRonda));
        }

        private void Terminar()
        {
            _activa = false;
            _vista.Activar(false);
            _vista.Limpiar();
            _estado.GananciasRonda = _modelo.GananciasRonda;
            _alTerminar();
        }
    }
}
