using System.Collections.Generic;
using System.Linq;
using ProductosTest.Models;
using ProductosTest.Data;

namespace ProductosTest.Services
{
    public class InventarioService : IInventarioService
    {
        private readonly AppDbContext _context;

        public InventarioService(AppDbContext context)
        {
            _context = context;
        }

        // --- MÉTODOS PARA TIPO DE PRODUCTO ---
        public List<TipoProducto> ListarTipos()
{
    return _context.TipoProductos.ToList(); 
}

        public void InsertarTipo(TipoProducto tipo)
        {
            _context.TipoProductos.Add(tipo); 
            _context.SaveChanges(); 
        }

        public void ActualizarTipo(TipoProducto tipo)
        {
            var existe = _context.TipoProductos.Find(tipo.Id);
            if (existe != null)
            {
                existe.Tipo = tipo.Tipo;
                _context.SaveChanges();
            }
        }


        public void EliminarTipo(int id)
        {
            var tipo = _context.TipoProductos.Find(id);
            if (tipo != null)
            {
                _context.TipoProductos.Remove(tipo);
                _context.SaveChanges();
            }
        }

        // --- MÉTODOS PARA PRODUCTO ---
        public List<Producto> ListarProductos()
        {
            return _context.Productos.ToList();
        }

        public void InsertarProducto(Producto producto)
        {
            _context.Productos.Add(producto);
            _context.SaveChanges();
        }

        public void ActualizarProducto(Producto producto)
        {
            var existe = _context.Productos.Find(producto.Id);
            if (existe != null)
            {
                existe.IdTipo = producto.IdTipo;
                existe.Descripcion = producto.Descripcion;
                existe.Valor = producto.Valor;
                existe.Costo = producto.Costo;
                _context.SaveChanges();
            }
        }

        public void EliminarProducto(int id)
        {
            var producto = _context.Productos.Find(id);
            if (producto != null)
            {
                _context.Productos.Remove(producto);
                _context.SaveChanges();
            }
        }
    }
}