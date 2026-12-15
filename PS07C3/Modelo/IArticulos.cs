using System.Collections.Generic;

namespace PS07C3
{
    // Contrato que debe cumplir la vista (frmArticulos) para que el
    // controlador le envie los datos sin conocer sus controles.
    public interface IArticuloView
    {
        // Tab de consulta
        void MostrarArticulos(List<ArticuloModel> articulos);
        void MostrarExistencias(List<SucursalStockModel> existencias);
        void MostrarOfertas(List<OfertaModel> ofertas);

        // Tab de registro
        void MostrarUnArticulo(ArticuloModel articulo);
        void MostrarInventario(List<SucursalStockModel> existencias);
        void MostrarOfertasArticulo(List<OfertaModel> ofertas);

        void LimpiarDetalles();
        void LimpiarFormulario();
    }
}
