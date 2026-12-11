using UnityEngine;
using ExplosionesIncrementales.Vistas;

namespace ExplosionesIncrementales.Presentadores
{
    public static class EstilosEnemigos
    {
        public static EstiloEnemigo De(string nombre)
        {
            switch (nombre)
            {
                case "Evasivo":
                    return new EstiloEnemigo { Color = Color.yellow, Escala = 0.5f };
                case "Avaro":
                    return new EstiloEnemigo { Color = new Color(0.7f, 0.2f, 1f), Escala = 0.7f };
                case "Tanque":
                    return new EstiloEnemigo { Color = new Color(1f, 0.4f, 0.1f), Escala = 0.95f, EsCuadrado = true };
                case "Fantasma":
                    return new EstiloEnemigo { Color = new Color(0f, 1f, 1f, 0.3f), Escala = 0.7f, Parpadea = true };
                default:
                    return new EstiloEnemigo { Color = Color.red, Escala = 0.7f };
            }
        }
    }
}
