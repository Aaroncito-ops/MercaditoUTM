using MercaditoUTM.src.core.usecases;
using MercaditoUTM.src.core.entities;
using System.Collections.Generic;
using System; // Required for Random

namespace MercaditoUTM.src.application
{
    public class ConsultarProductos : IConsultarProductos
    {
        private readonly Random _random = new Random();

        public List<Articulo> Ejecutar(int cantidad)
        {
            List<Articulo> articulos = new List<Articulo>();
            string[] nombres = { "Laptop", "Mouse", "Teclado", "Monitor", "Impresora", "Webcam", "Auriculares", "Microfono" };
            string[] marcas = { "BrandX", "BrandY", "BrandZ", "Acme", "Globex" };

            for (int i = 0; i < cantidad; i++)
            {
                string nombre = nombres[_random.Next(nombres.Length)];
                decimal precio = Math.Round((decimal)(_random.NextDouble() * 1000) + 10, 2); // Price between 10 and 1010
                string sku = $"SKU-{_random.Next(1000, 9999)}";
                int stock = _random.Next(1, 100); // Stock between 1 and 99
                string marca = marcas[_random.Next(marcas.Length)];

                articulos.Add(new Articulo
                {
                    Nombre = nombre,
                    Precio = precio,
                    SKU = sku,
                    Stock = stock,
                    Marca = marca
                });
            }

            return articulos;
        }
    }
}