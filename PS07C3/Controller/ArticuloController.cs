using System;
using System.Collections.Generic;

namespace PS07C3.Controller
{
    // Capa de control: coordina la vista (IArticuloView) y el repositorio.
    public class ArticuloController
    {
        private readonly IArticuloView _view;
        private readonly ArticuloRepositorio _repositorio;

        public ArticuloController(IArticuloView view)
        {
            _view = view;
            _repositorio = new ArticuloRepositorio(cnn.db);
        }

        // ================================================
        // CONSULTAS
        // ------------------------------------------------
        public void EjecutarBusqueda(string buscar)
        {
            // Buscar los articulos principales
            List<ArticuloModel> articulos = _repositorio.BuscarTodos(buscar);
            _view.MostrarArticulos(articulos);

            // Si hay resultados, buscar dependencias usando el primer elemento
            if (articulos.Count > 0)
                CargarDetallesArticulo(articulos[0].IdProducto);
            else
                _view.LimpiarDetalles();
        }

        // Existencias y ofertas para el tab de consulta
        public void CargarDetallesArticulo(string articuloId)
        {
            _view.MostrarExistencias(_repositorio.ObtenerExistencias(articuloId));
            _view.MostrarOfertas(_repositorio.ObtenerOfertas(articuloId));
        }

        public bool BuscarUnArticulo(string articuloId)
        {
            ArticuloModel articulo = _repositorio.ObtenerUnArticulo(articuloId);

            if (articulo != null)
            {
                _view.MostrarUnArticulo(articulo);

                // Existencias y ofertas para el tab de registro
                _view.MostrarInventario(_repositorio.ConsultaInventario(articuloId));
                _view.MostrarOfertasArticulo(_repositorio.ConsultaOferta(articuloId));
                return true;
            }

            _view.LimpiarFormulario();
            _view.LimpiarDetalles();
            return false;
        }

        // ================================================
        // REGISTRO (Insert / Update / Borrado logico)
        // ------------------------------------------------
        public void RegistrarArticulo(ArticuloModel articulo)
        {
            if (string.IsNullOrWhiteSpace(articulo.IdProducto))
                throw new ArgumentException("El ID del producto no puede estar vacio.");

            _repositorio.Insertar(articulo);
        }

        public void ModificarArticulo(ArticuloModel articulo)
        {
            if (string.IsNullOrWhiteSpace(articulo.IdProducto))
                throw new ArgumentException("El ID del producto no puede estar vacio.");

            _repositorio.Actualizar(articulo);
        }

        public void DarDeBajaArticulo(string idProducto)
        {
            if (string.IsNullOrWhiteSpace(idProducto)) return;
            _repositorio.Borrar(idProducto);   // UPDATE ... SET ESTATUS = 0
        }

        public void ProcesarGuardado(string idProducto, List<SucursalStockModel> listaStock)
        {
            _repositorio.GuardarStock(idProducto, listaStock);
        }
    }
}
