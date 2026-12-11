using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ExplosionesIncrementales.Vistas
{
    public class VistaImpuesto : MonoBehaviour, IVistaImpuesto
    {
        [SerializeField] private TMP_Text texto;
        [SerializeField] private Button botonPagar;   // el mismo botón sirve para Pagar y para Continuar

        public event Action AlPagar;
        public event Action AlContinuar;

        private bool _mostrandoResultado;

        private void Awake()
        {
            botonPagar.onClick.AddListener(AlTocarBoton);
        }

        private void AlTocarBoton()
        {
            if (_mostrandoResultado)
            {
                if (AlContinuar != null) AlContinuar();
            }
            else
            {
                if (AlPagar != null) AlPagar();
            }
        }

        public void Mostrar(string textoImpuesto, string textoBoton)
        {
            _mostrandoResultado = false;
            Dibujar(textoImpuesto, textoBoton);
        }

        public void MostrarResultado(string textoResultado, string textoBoton)
        {
            _mostrandoResultado = true;
            Dibujar(textoResultado, textoBoton);
        }

        public void Ocultar() { gameObject.SetActive(false); }

        private void Dibujar(string textoPantalla, string textoBoton)
        {
            texto.text = textoPantalla;
            botonPagar.GetComponentInChildren<TMP_Text>().text = textoBoton;
            gameObject.SetActive(true);
        }
    }
}
