using System;
using System.Collections.Generic;
using UnityEngine;

namespace ExplosionesIncrementales.Vistas
{
    public class VistaCombate : MonoBehaviour, IVistaCombate
    {
        [Header("Piezas de la escena")]
        [SerializeField] private VistaGrilla vistaGrilla;
        [SerializeField] private VistaJugador vistaJugador;
        [SerializeField] private VistaExplosion vistaExplosion;
        [SerializeField] private VistaTemporizador vistaTemporizador;
        [SerializeField] private ControlTactil controlTactil;

        [Header("Sprites (assets del Project)")]
        [SerializeField] private Sprite spriteTriangulo;
        [SerializeField] private Sprite spriteCirculo;
        [SerializeField] private Sprite spriteCuadrado;

        public event Action<float> AlActualizar;
        public event Action<Vector2Int> AlPedirMovimiento;

        private readonly Dictionary<int, VistaEnemigo> _enemigos = new Dictionary<int, VistaEnemigo>();
        private readonly Dictionary<int, VistaMoneda> _monedas = new Dictionary<int, VistaMoneda>();
        private bool _activa;

        private void Awake()
        {
            vistaJugador.AgregarEntrada(new EntradaTeclado());
            if (controlTactil != null) vistaJugador.AgregarEntrada(controlTactil);
            vistaJugador.AlPedirMovimiento += direccion =>
            {
                if (AlPedirMovimiento != null) AlPedirMovimiento(direccion);
            };
        }

        private void Update()
        {
            if (_activa && AlActualizar != null) AlActualizar(Time.deltaTime);
        }

        public void DibujarGrilla(int ancho, int alto) { vistaGrilla.Dibujar(ancho, alto); }

        public void Activar(bool activo)
        {
            _activa = activo;
            vistaJugador.Habilitado = activo;
        }

        public void Limpiar()
        {
            foreach (var e in _enemigos.Values) Destroy(e.gameObject);
            foreach (var m in _monedas.Values) Destroy(m.gameObject);
            _enemigos.Clear();
            _monedas.Clear();
        }

        public void MostrarJugador(Vector2Int celda) { vistaJugador.MostrarEn(celda); }
        public void MostrarHud(string texto) { vistaTemporizador.Mostrar(texto); }
        public void MostrarExplosion(List<Vector2Int> casillas) { vistaExplosion.Mostrar(casillas); }

        public void CrearEnemigo(int id, Vector2Int celda, EstiloEnemigo estilo)
        {
            var objeto = new GameObject("Enemigo" + id);
            var vista = objeto.AddComponent<VistaEnemigo>();
            vista.Iniciar(celda, estilo.EsCuadrado ? spriteCuadrado : spriteTriangulo,
                          estilo.Color, estilo.Escala, estilo.Parpadea);
            _enemigos[id] = vista;
        }

        public void MoverEnemigo(int id, Vector2Int celda)
        {
            VistaEnemigo vista;
            if (_enemigos.TryGetValue(id, out vista)) vista.MostrarEn(celda);
        }

        public void QuitarEnemigo(int id)
        {
            VistaEnemigo vista;
            if (!_enemigos.TryGetValue(id, out vista)) return;
            _enemigos.Remove(id);
            Destroy(vista.gameObject);
        }

        public void CrearMoneda(int id, Vector2Int celda, bool valorAlto)
        {
            var objeto = new GameObject("Moneda" + id);
            var vista = objeto.AddComponent<VistaMoneda>();
            vista.Iniciar(celda, spriteCirculo, valorAlto);
            _monedas[id] = vista;
        }

        public void QuitarMoneda(int id)
        {
            VistaMoneda vista;
            if (!_monedas.TryGetValue(id, out vista)) return;
            _monedas.Remove(id);
            Destroy(vista.gameObject);
        }
    }
}
