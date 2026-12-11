using UnityEngine;

namespace ExplosionesIncrementales.Vistas
{
    public class VistaMoneda : MonoBehaviour
    {
        public void Iniciar(Vector2Int celda, Sprite sprite, bool valorAlto)
        {
            var render = gameObject.AddComponent<SpriteRenderer>();
            render.sprite = sprite;
            render.color = valorAlto ? new Color(0.2f, 1f, 0.4f) : new Color(1f, 0.85f, 0.1f);
            render.sortingOrder = 1;
            transform.position = new Vector3(celda.x, celda.y, 0);
            transform.localScale = new Vector3(0.4f, 0.4f, 1f);
        }
    }
}
