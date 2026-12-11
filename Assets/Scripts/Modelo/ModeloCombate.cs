using System;
using System.Collections.Generic;
using UnityEngine;

namespace ExplosionesIncrementales.Modelo
{
    // Lógica del combate. No conoce ninguna vista: avisa con eventos.
    public class ModeloCombate : IFuenteMonedas
    {
        private const int EnemigosIniciales = 5;
        private const int MaximoPorHorda = 20;

        private readonly EstadoJuego _estado;
        private readonly ModeloGrilla _grilla;
        private readonly ModeloExplosion _explosion = new ModeloExplosion();
        private readonly ModeloRonda _ronda = new ModeloRonda();
        private readonly List<ModeloEnemigo> _enemigos = new List<ModeloEnemigo>();
        private readonly List<ModeloMoneda> _monedas = new List<ModeloMoneda>();
        private float _reloj;
        private float _cuentaExplosion;
        private int _siguienteId;

        public event Action<ModeloEnemigo> AlAparecerEnemigo;
        public event Action<ModeloEnemigo> AlMoverseEnemigo;
        public event Action<ModeloEnemigo> AlMorirEnemigo;
        public event Action<ModeloMoneda> AlAparecerMoneda;
        public event Action<ModeloMoneda> AlQuitarseMoneda;
        public event Action<List<Vector2Int>> AlExplotar;
        public event Action<Vector2Int> AlMoverseJugador;

        public Vector2Int CeldaJugador { get; private set; }
        public int GananciasRonda { get; private set; }
        public int NumeroRonda { get { return _ronda.Numero; } }
        public float TiempoRestante { get { return _ronda.TiempoRestante; } }
        public bool Terminada { get { return _ronda.Terminada; } }

        public ModeloCombate(EstadoJuego estado, ModeloGrilla grilla)
        {
            _estado = estado;
            _grilla = grilla;
            ComportamientoAvaro.Fuente = this;
        }

        public void Comenzar()
        {
            _enemigos.Clear();
            _monedas.Clear();
            _explosion.AplicarMejoras(_estado);
            _ronda.Comenzar(_estado.Ronda, _estado.TiempoExtra);
            GananciasRonda = 0;
            _reloj = 0f;
            _cuentaExplosion = _explosion.Enfriamiento;

            CeldaJugador = new Vector2Int(_grilla.Ancho / 2, _grilla.Alto / 2);
            if (AlMoverseJugador != null) AlMoverseJugador(CeldaJugador);
            GenerarHorda();
        }

        public void Avanzar(float deltaTiempo)
        {
            if (Terminada) return;

            _reloj += deltaTiempo;
            _ronda.Avanzar(deltaTiempo);
            if (Terminada) return;

            ActualizarExplosion(deltaTiempo);
            MoverEnemigos();
            RecogerMonedas();

            if (_enemigos.Count == 0) GenerarHorda();   // al eliminar una horda, aparece otra
        }

        public void MoverJugador(Vector2Int direccion)
        {
            if (Terminada) return;
            Vector2Int destino = CeldaJugador + direccion;
            if (!_grilla.EstaDentro(destino)) return;
            CeldaJugador = destino;
            if (AlMoverseJugador != null) AlMoverseJugador(destino);
        }

        // ---------- Explosión ----------
        private void ActualizarExplosion(float deltaTiempo)
        {
            _cuentaExplosion -= deltaTiempo;
            if (_cuentaExplosion > 0f) return;

            var casillas = _explosion.CalcularCasillas(CeldaJugador, _grilla);
            _cuentaExplosion = _explosion.Enfriamiento;
            if (AlExplotar != null) AlExplotar(casillas);

            var muertos = new List<ModeloEnemigo>();
            foreach (var enemigo in _enemigos)
            {
                if (!casillas.Contains(enemigo.Celda)) continue;
                enemigo.RecibirDano(_explosion.CalcularDano());
                if (enemigo.EstaMuerto) muertos.Add(enemigo);
            }
            foreach (var enemigo in muertos) Matar(enemigo);
        }

        private void Matar(ModeloEnemigo enemigo)
        {
            SoltarMonedas(enemigo);
            _enemigos.Remove(enemigo);
            if (AlMorirEnemigo != null) AlMorirEnemigo(enemigo);
        }

        // ---------- Enemigos ----------
        private void GenerarHorda()
        {
            int cantidad = Mathf.Min(EnemigosIniciales + _estado.Ronda / 2, MaximoPorHorda);
            for (int i = 0; i < cantidad; i++)
            {
                Vector2Int celda;
                int intentos = 0;
                do
                {
                    celda = new Vector2Int(UnityEngine.Random.Range(0, _grilla.Ancho),
                                           UnityEngine.Random.Range(0, _grilla.Alto));
                    intentos++;
                } while (intentos < 50 && (HayEnemigoEn(celda) || DistanciaAlJugador(celda) < 3));

                if (HayEnemigoEn(celda) || DistanciaAlJugador(celda) < 3) continue;

                var definicion = CatalogoEnemigos.ElegirAlAzar(_estado.Ronda);
                var enemigo = new ModeloEnemigo(_siguienteId++, celda, definicion);
                enemigo.ProximoPaso = _reloj + enemigo.IntervaloMovimiento;
                _enemigos.Add(enemigo);
                if (AlAparecerEnemigo != null) AlAparecerEnemigo(enemigo);
            }
        }

        private void MoverEnemigos()
        {
            foreach (var enemigo in _enemigos)
            {
                if (_reloj < enemigo.ProximoPaso) continue;

                var destino = enemigo.Comportamiento.ProximaCelda(enemigo, _grilla, CeldaJugador);

                // Nunca dos enemigos en la misma casilla
                if (_grilla.EstaDentro(destino) && !HayEnemigoEn(destino))
                {
                    enemigo.Celda = destino;
                    if (AlMoverseEnemigo != null) AlMoverseEnemigo(enemigo);
                }
                enemigo.ProximoPaso = _reloj + enemigo.IntervaloMovimiento;
            }
        }

        private bool HayEnemigoEn(Vector2Int celda)
        {
            foreach (var enemigo in _enemigos)
                if (enemigo.Celda == celda) return true;
            return false;
        }

        private int DistanciaAlJugador(Vector2Int celda)
        {
            return Mathf.Abs(celda.x - CeldaJugador.x) + Mathf.Abs(celda.y - CeldaJugador.y);
        }

        // ---------- Monedas ----------
        private void SoltarMonedas(ModeloEnemigo enemigo)
        {
            foreach (var celda in CeldasLibresCerca(enemigo.Celda, enemigo.MonedasAlMorir))
            {
                int valor = enemigo.ValorMoneda;
                if (UnityEngine.Random.value < _estado.ProbabilidadMonedaAlta) valor *= 2;   // Suerte

                var moneda = new ModeloMoneda(_siguienteId++, celda, valor);
                _monedas.Add(moneda);
                if (AlAparecerMoneda != null) AlAparecerMoneda(moneda);
            }
        }

        private List<Vector2Int> CeldasLibresCerca(Vector2Int centro, int cantidad)
        {
            var resultado = new List<Vector2Int>();
            for (int radio = 0; radio <= 3 && resultado.Count < cantidad; radio++)
                for (int dx = -radio; dx <= radio && resultado.Count < cantidad; dx++)
                    for (int dy = -radio; dy <= radio && resultado.Count < cantidad; dy++)
                    {
                        var celda = centro + new Vector2Int(dx, dy);
                        if (_grilla.EstaDentro(celda) && !HayMonedaEn(celda) && !resultado.Contains(celda))
                            resultado.Add(celda);
                    }
            return resultado;
        }

        private bool HayMonedaEn(Vector2Int celda)
        {
            foreach (var moneda in _monedas)
                if (moneda.Celda == celda) return true;
            return false;
        }

        private void RecogerMonedas()
        {
            for (int i = _monedas.Count - 1; i >= 0; i--)
            {
                if (_monedas[i].Celda != CeldaJugador) continue;
                GananciasRonda += _monedas[i].Valor;
                QuitarMoneda(i);
            }
        }

        private void QuitarMoneda(int indice)
        {
            var moneda = _monedas[indice];
            _monedas.RemoveAt(indice);
            if (AlQuitarseMoneda != null) AlQuitarseMoneda(moneda);
        }

        // ---------- IFuenteMonedas (para el enemigo avaro) ----------
        public IEnumerable<Vector2Int> CeldasConMonedas()
        {
            foreach (var moneda in _monedas) yield return moneda.Celda;
        }

        public void ConsumirMonedaEn(Vector2Int celda)
        {
            for (int i = _monedas.Count - 1; i >= 0; i--)
                if (_monedas[i].Celda == celda) QuitarMoneda(i);
        }
    }
}
