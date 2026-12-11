


using UnityEngine;
using TMPro;

namespace ExplosionesIncrementales.Vistas
{
    public class VistaTemporizador : MonoBehaviour
    {
        [SerializeField] private TMP_Text textoTiempo;

        public void Mostrar(string texto) { textoTiempo.text = texto; }
    }
}