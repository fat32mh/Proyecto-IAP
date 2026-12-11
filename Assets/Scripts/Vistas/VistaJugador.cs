using System;
using System.Collections.Generic;
using UnityEngine;

namespace ExplosionesIncrementales.Vistas
{
    public class VistaJugador : MonoBehaviour
    {
        [SerializeField] private float intervaloMovimiento = 0.12f;
        [SerializeField] private GameObject controlesTactiles;

        private readonly List<IEntradaDireccion> _entradas = new List<IEntradaDireccion>();
        private float _temporizador;
        private bool _habilitado;

        public event Action<Vector2Int> AlPedirMovimiento;   // solo avisa la intención

        public bool Habilitado
        {
            get { return _habilitado; }
            set
            {
                _habilitado = value;
                if (controlesTactiles != null) controlesTactiles.SetActive(value);
            }
        }

        public void AgregarEntrada(IEntradaDireccion entrada) { _entradas.Add(entrada); }

        public void MostrarEn(Vector2Int celda)
        {
            transform.position = new Vector3(celda.x, celda.y, 0);
        }

        private void Update()
        {
            if (!_habilitado) return;

            _temporizador -= Time.deltaTime;
            if (_temporizador > 0f) return;

            Vector2Int direccion = LeerDireccion();
            if (direccion == Vector2Int.zero) return;

            if (AlPedirMovimiento != null) AlPedirMovimiento(direccion);
            _temporizador = intervaloMovimiento;
        }

        private Vector2Int LeerDireccion()
        {
            foreach (var entrada in _entradas)
            {
                Vector2Int d = entrada.LeerDireccion();
                if (d != Vector2Int.zero) return d;
            }
            return Vector2Int.zero;
        }
    }
}
