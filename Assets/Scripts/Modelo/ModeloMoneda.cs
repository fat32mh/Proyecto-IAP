using UnityEngine;

namespace ExplosionesIncrementales.Modelo
{
    public class ModeloMoneda
    {
        public int Id { get; }
        public Vector2Int Celda { get; }
        public int Valor { get; }

        public ModeloMoneda(int id, Vector2Int celda, int valor)
        {
            Id = id; Celda = celda; Valor = valor;
        }
    }
}
