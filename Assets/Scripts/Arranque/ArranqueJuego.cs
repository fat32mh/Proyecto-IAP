using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using ExplosionesIncrementales.Flujo;
using ExplosionesIncrementales.Modelo;
using ExplosionesIncrementales.Presentadores;
using ExplosionesIncrementales.Servicios;
using ExplosionesIncrementales.Vistas;

namespace ExplosionesIncrementales.Arranque
{
    // Raíz de composición: solo crea las piezas y las conecta. No tiene lógica de juego.
    public class ArranqueJuego : MonoBehaviour
    {
        [SerializeField] private VistaCombate vistaCombate;
        [SerializeField] private VistaTrivia vistaTrivia;
        [SerializeField] private VistaTienda vistaTienda;
        [SerializeField] private VistaImpuesto vistaImpuesto;
        [SerializeField] private VistaFin vistaFin;
        [SerializeField] private VistaMenu vistaMenu;

        [Header("Servicios externos")]
        [Tooltip("URL del Worker. Si está vacía, la trivia usa solo el banco local.")]
        [SerializeField] private string urlProxyTrivia = "https://trivia-proxy.mri1vv.workers.dev";

        private void Start()
        {
            var estado = new EstadoJuego();
            var grilla = new ModeloGrilla(15, 15);
            IServicioGuardado guardado = new ServicioGuardadoPlayerPrefs();

            var http = gameObject.AddComponent<ClienteHttp>();
            IServicioLocalizacion localizacion =
                new LocalizacionConApi(new LocalizacionLocal(), http, new[] { "pt" });

            IProveedorTrivia trivia = new ProveedorTriviaLocal();
            if (!string.IsNullOrEmpty(urlProxyTrivia))
                trivia = new ProveedorTriviaConRespaldo(
                    new ProveedorTriviaIA(http, urlProxyTrivia, localizacion), trivia);

            var fases = new List<IFase>
            {
                new PresentadorCombate(estado, grilla, vistaCombate, localizacion),
                new PresentadorTrivia(estado, vistaTrivia, trivia, localizacion),
                new FaseAcreditar(estado),
                new PresentadorTienda(estado, vistaTienda, localizacion),
                new PresentadorImpuesto(estado, vistaImpuesto, localizacion)
            };
      
        // para que al jugar de nuevo, recargue la escena desde cero
            var fin = new PresentadorFin(estado, vistaFin, guardado, localizacion,
                () => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex));

            var flujo = new FlujoJuego(estado, fases, fin, () => guardado.Guardar(estado.CrearDatos()));

            var menu = new PresentadorMenu(vistaMenu, guardado, localizacion,
                alNuevaPartida: () => flujo.Comenzar(),
                alContinuar: datos => { estado.Restaurar(datos); flujo.Comenzar(); });

            menu.Mostrar();
        }
    }
}
