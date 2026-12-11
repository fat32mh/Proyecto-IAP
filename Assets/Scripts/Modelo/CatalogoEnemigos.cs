using System.Collections.Generic;
using System.Linq;

namespace ExplosionesIncrementales.Modelo
{
    public static class CatalogoEnemigos
    {
        private static readonly List<DefinicionEnemigo> Todos = new List<DefinicionEnemigo>
        {
            new DefinicionEnemigo { Nombre = "Basico", RondaDesbloqueo = 1, Vida = 2,
                IntervaloMovimiento = 0.8f, Monedas = 3, ValorMoneda = 1,
                CrearComportamiento = () => new ComportamientoDeambular() },

            new DefinicionEnemigo { Nombre = "Evasivo", RondaDesbloqueo = 6, Vida = 3,
                IntervaloMovimiento = 0.5f, Monedas = 4, ValorMoneda = 1,
                CrearComportamiento = () => new ComportamientoEvasivo() },

            new DefinicionEnemigo { Nombre = "Avaro", RondaDesbloqueo = 11, Vida = 4,
                IntervaloMovimiento = 0.6f, Monedas = 4, ValorMoneda = 2,
                CrearComportamiento = () => new ComportamientoAvaro() },

            new DefinicionEnemigo { Nombre = "Tanque", RondaDesbloqueo = 16, Vida = 6,
                IntervaloMovimiento = 1.4f, Monedas = 8, ValorMoneda = 2,
                CrearComportamiento = () => new ComportamientoDeambular() },

            new DefinicionEnemigo { Nombre = "Fantasma", RondaDesbloqueo = 20, Vida = 5,
                IntervaloMovimiento = 0.6f, Monedas = 5, ValorMoneda = 2,
                CrearComportamiento = () => new ComportamientoDeambular() },
        };

        public static List<DefinicionEnemigo> Disponibles(int ronda)
        {
            return Todos.Where(d => d.RondaDesbloqueo <= ronda).ToList();
        }

        public static DefinicionEnemigo ElegirAlAzar(int ronda)
        {
            var disponibles = Disponibles(ronda);
            return disponibles[UnityEngine.Random.Range(0, disponibles.Count)];
        }
    }
}
