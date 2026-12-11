using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ExplosionesIncrementales.Vistas
{
    public class VistaTienda : MonoBehaviour, IVistaTienda
    {
        [SerializeField] private TMP_Text textoInfo;
        [SerializeField] private Transform contenedor;
        [SerializeField] private Button plantillaMejora;
        [SerializeField] private Button botonContinuar;

        public event Action<int> AlComprar;
        public event Action AlContinuar;

        private void Awake()
        {
            plantillaMejora.gameObject.SetActive(false);
            botonContinuar.onClick.AddListener(() => { if (AlContinuar != null) AlContinuar(); });
        }

        public void Mostrar() { gameObject.SetActive(true); }
        public void Ocultar() { gameObject.SetActive(false); }

        public void ActualizarDatos(string info, string textoContinuar, List<FilaMejora> filas)
        {
            textoInfo.text = info;
            botonContinuar.GetComponentInChildren<TMP_Text>().text = textoContinuar;

            foreach (Transform hijo in contenedor)
                if (hijo != plantillaMejora.transform) Destroy(hijo.gameObject);

            for (int i = 0; i < filas.Count; i++)
            {
                var boton = Instantiate(plantillaMejora, contenedor);
                boton.gameObject.SetActive(true);
                boton.GetComponentInChildren<TMP_Text>().text = filas[i].Texto;
                boton.interactable = filas[i].Alcanza;
                int indice = i;
                boton.onClick.AddListener(() => { if (AlComprar != null) AlComprar(indice); });
            }
        }
    }
}
