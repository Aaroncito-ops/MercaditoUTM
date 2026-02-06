using System;
using System.Collections.Generic;
using MercaditoUTM.src.application;
using MercaditoUTM.src.core.usecases;
using MercaditoUTM.src.core.entities;

Console.WriteLine("Generando 25 artículos aleatorios:");

IConsultarProductos consultarProductos = new ConsultarProductos();
List<Articulo> articulos = consultarProductos.Ejecutar(25);

foreach (var articulo in articulos)
{
    Console.WriteLine($"Nombre: {articulo.Nombre}, Precio: {articulo.Precio:C}, SKU: {articulo.SKU}, Stock: {articulo.Stock}, Marca: {articulo.Marca}");
}

Console.WriteLine("\nGeneración de artículos completada.");