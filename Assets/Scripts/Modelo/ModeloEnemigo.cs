using UnityEngine;

namespace ExplosionesIncrementales.Modelo
{
    public class ModeloEnemigo
    {
        public int Id { get; }
        public DefinicionEnemigo Definicion { get; }
        public Vector2Int Celda { get; set; }
        public int Vida { get; private set; }
        public IComportamiento Comportamiento { get; }
        public float ProximoPaso { get; set; }
        public bool EstaMuerto { get { return Vida <= 0; } }

        public float IntervaloMovimiento { get { return Definicion.IntervaloMovimiento; } }
        public int MonedasAlMorir { get { return Definicion.Monedas; } }
        public int ValorMoneda { get { return Definicion.ValorMoneda; } }

        public ModeloEnemigo(int id, Vector2Int celda, DefinicionEnemigo definicion)
        {
            Id = id;
            Celda = celda;
            Definicion = definicion;
            Vida = definicion.Vida;
            Comportamiento = definicion.CrearComportamiento();
        }

        public void RecibirDano(int dano) { Vida -= dano; }
    }
}
