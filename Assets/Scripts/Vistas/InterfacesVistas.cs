using System;
using System.Collections.Generic;
using UnityEngine;

namespace ExplosionesIncrementales.Vistas
{
    public struct FilaMejora
    {
        public string Texto;
        public bool Alcanza;
    }

    public struct TextosMenu
    {
        public string Titulo, NuevaPartida, Continuar, Idioma;
    }

    // Datos de dibujo de un enemigo (los decide el presentador)
    public struct EstiloEnemigo
    {
        public Color Color;
        public float Escala;
        public bool EsCuadrado;
        public bool Parpadea;   // se vuelve invisible periódicamente
    }

    public interface IVistaCombate
    {
        event Action<float> AlActualizar;               // cada frame, con el deltaTime
        event Action<Vector2Int> AlPedirMovimiento;     // el usuario quiere ir hacia esa dirección

        void DibujarGrilla(int ancho, int alto);
        void Activar(bool activo);
        void Limpiar();
        void MostrarJugador(Vector2Int celda);
        void MostrarHud(string texto);
        void CrearEnemigo(int id, Vector2Int celda, EstiloEnemigo estilo);
        void MoverEnemigo(int id, Vector2Int celda);
        void QuitarEnemigo(int id);
        void CrearMoneda(int id, Vector2Int celda, bool valorAlto);
        void QuitarMoneda(int id);
        void MostrarExplosion(List<Vector2Int> casillas);
    }

    public interface IVistaTienda
    {
        event Action<int> AlComprar;        // índice de la fila tocada
        event Action AlContinuar;
        void Mostrar();
        void Ocultar();
        void ActualizarDatos(string info, string textoContinuar, List<FilaMejora> filas);
    }

    public interface IVistaImpuesto
    {
        event Action AlPagar;
        event Action AlContinuar;
        void Mostrar(string texto, string textoBoton);            // pantalla de cobro
        void MostrarResultado(string texto, string textoBoton);   // resultado del cobro
        void Ocultar();
    }

    public interface IVistaFin
    {
        event Action AlReiniciar;
        void Mostrar(string textoResultado, string textoBoton);
    }

    public interface IVistaTrivia
    {
        event Action<bool> AlDecidir;
        event Action<int> AlResponder;
        event Action AlContinuar;

        void MostrarDecision(string texto, string arriesgar, string conservar);
        void MostrarPregunta(string texto, string[] opciones);
        void MostrarResultado(string texto, string textoContinuar);
        void MostrarCargando(string texto);
        void Ocultar();
    }

    public interface IVistaMenu
    {
        event Action AlNuevaPartida;
        event Action AlContinuar;
        event Action AlCambiarIdioma;
        void Mostrar(bool hayGuardado, TextosMenu textos);
        void ActualizarTextos(TextosMenu textos);
        void Ocultar();
    }
}
