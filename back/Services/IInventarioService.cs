using CoreWCF;
using System.Collections.Generic;
using ProductosTest.Models;

namespace ProductosTest.Services
{
    [ServiceContract]
    public interface IInventarioService
    {
        // --- CRUD PARA TIPO DE PRODUCTO ---
        [OperationContract]
        List<TipoProducto> ListarTipos();

        [OperationContract]
        void InsertarTipo(TipoProducto tipo);

        [OperationContract]
        void ActualizarTipo(TipoProducto tipo);

        [OperationContract]
        void EliminarTipo(int id);

        // --- CRUD PARA PRODUCTO ---
        [OperationContract]
        List<Producto> ListarProductos();

        [OperationContract]
        void InsertarProducto(Producto producto);

        [OperationContract]
        void ActualizarProducto(Producto producto);

        [OperationContract]
        void EliminarProducto(int id);
    }
}