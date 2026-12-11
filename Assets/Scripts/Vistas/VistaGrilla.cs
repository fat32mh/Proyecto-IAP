using UnityEngine;

namespace ExplosionesIncrementales.Vistas
{
    public class VistaGrilla : MonoBehaviour
    {
        [SerializeField] private Sprite spriteCuadrado;
        [SerializeField] private Color colorLinea = new Color(0.2f, 0.2f, 0.25f);

        public void Dibujar(int ancho, int alto)
        {
            for (int x = 0; x <= ancho; x++)
                CrearLinea(new Vector2(x - 0.5f, (alto - 1) / 2f), new Vector2(0.03f, alto));

            for (int y = 0; y <= alto; y++)
                CrearLinea(new Vector2((ancho - 1) / 2f, y - 0.5f), new Vector2(ancho, 0.03f));
        }

        private void CrearLinea(Vector2 posicion, Vector2 escala)
        {
            var objeto = new GameObject("Linea");
            objeto.transform.SetParent(transform);
            objeto.transform.position = posicion;
            objeto.transform.localScale = escala;

            var render = objeto.AddComponent<SpriteRenderer>();
            render.sprite = spriteCuadrado;
            render.color = colorLinea;
            render.sortingOrder = -10;
        }
    }
}
