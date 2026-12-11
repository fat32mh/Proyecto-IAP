using UnityEngine;

namespace ExplosionesIncrementales.Vistas
{
    public class VistaEnemigo : MonoBehaviour
    {
        private SpriteRenderer _render;
        private Color _colorBase;
        private bool _parpadea;

        public void Iniciar(Vector2Int celda, Sprite sprite, Color color, float escala, bool parpadea)
        {
            _render = gameObject.AddComponent<SpriteRenderer>();
            _render.sprite = sprite;
            _colorBase = color;
            _render.color = color;
            _render.sortingOrder = 2;
            _parpadea = parpadea;
            transform.localScale = new Vector3(escala, escala, 1f);
            MostrarEn(celda);
        }

        public void MostrarEn(Vector2Int celda)
        {
            transform.position = new Vector3(celda.x, celda.y, 0);
        }

        private void Update()
        {
            if (!_parpadea) return;
            // Invisible 2 de cada 5 segundos
            bool invisible = (Time.time % 5f) > 3f;
            _render.color = invisible
                ? new Color(_colorBase.r, _colorBase.g, _colorBase.b, 0f)
                : _colorBase;
        }
    }
}
