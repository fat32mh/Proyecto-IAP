

using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ExplosionesIncrementales.Vistas
{
    public class VistaTrivia : MonoBehaviour, IVistaTrivia
    {
        [SerializeField] private TMP_Text textoPrincipal;

        [Header("Grupos (se muestra uno por vez)")]
        [SerializeField] private GameObject grupoDecision;
        [SerializeField] private GameObject grupoPregunta;
        [SerializeField] private GameObject grupoResultado;

        [Header("Botones")]
        [SerializeField] private Button botonParticipar;
        [SerializeField] private Button botonNoParticipar;
        [SerializeField] private Button[] botonesOpcion;
        [SerializeField] private Button botonContinuar;

        public event Action<bool> AlDecidir;
        public event Action<int> AlResponder;
        public event Action AlContinuar;

        private void Awake()
        {
            botonParticipar.onClick.AddListener(() => { if (AlDecidir != null) AlDecidir(true); });
            botonNoParticipar.onClick.AddListener(() => { if (AlDecidir != null) AlDecidir(false); });
            botonContinuar.onClick.AddListener(() => { if (AlContinuar != null) AlContinuar(); });

            for (int i = 0; i < botonesOpcion.Length; i++)
            {
                int indice = i;
                botonesOpcion[i].onClick.AddListener(() => { if (AlResponder != null) AlResponder(indice); });
            }
        }

        public void MostrarDecision(string texto, string arriesgar, string conservar)
        {
            gameObject.SetActive(true);
            textoPrincipal.text = texto;
            botonParticipar.GetComponentInChildren<TMP_Text>().text = arriesgar;
            botonNoParticipar.GetComponentInChildren<TMP_Text>().text = conservar;
            ActivarSoloGrupo(grupoDecision);
        }

        public void MostrarPregunta(string texto, string[] opciones)
        {
            textoPrincipal.text = texto;
            for (int i = 0; i < botonesOpcion.Length; i++)
            {
                bool hayOpcion = i < opciones.Length;
                botonesOpcion[i].gameObject.SetActive(hayOpcion);
                if (hayOpcion)
                    botonesOpcion[i].GetComponentInChildren<TMP_Text>().text = opciones[i];
            }
            ActivarSoloGrupo(grupoPregunta);
        }

        public void MostrarResultado(string texto, string textoContinuar)
        {
            textoPrincipal.text = texto;
            botonContinuar.GetComponentInChildren<TMP_Text>().text = textoContinuar;
            ActivarSoloGrupo(grupoResultado);
        }

        public void Ocultar() { gameObject.SetActive(false); }

        private void ActivarSoloGrupo(GameObject grupo)
        {
            grupoDecision.SetActive(grupo == grupoDecision);
            grupoPregunta.SetActive(grupo == grupoPregunta);
            grupoResultado.SetActive(grupo == grupoResultado);
        }

        public void MostrarCargando(string texto)
        {
            textoPrincipal.text = texto;
            ActivarSoloGrupo(null);   // oculta los tres grupos de botones
        }
    }
}