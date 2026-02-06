using MercaditoUTM.src.core.entities;
using System.Collections.Generic;

namespace MercaditoUTM.src.core.usecases
{
    public interface IConsultarProductos
    {
        List<Articulo> Ejecutar(int cantidad);
    }
}
