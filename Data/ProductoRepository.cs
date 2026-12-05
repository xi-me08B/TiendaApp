using LaEconomica.Models;

namespace LaEconomica.Data
{
    // Repositorio en memoria para la actividad académica.
    // En un sistema real esto se reemplazaría por una base de datos (ODS 9: infraestructura e innovación).
    public static class ProductoRepository
    {
        public static readonly List<Categoria> Categorias = new()
        {
            new Categoria { Id = 1, Nombre = "Abarrotes", Descripcion = "Productos básicos para tu despensa" },
            new Categoria { Id = 2, Nombre = "Lácteos y Huevos", Descripcion = "Frescura y calidad diaria" },
            new Categoria { Id = 3, Nombre = "Limpieza", Descripcion = "Cuidado para tu hogar" },
            new Categoria { Id = 4, Nombre = "Bebidas y Snacks", Descripcion = "Para compartir y disfrutar" }
        };

        public static readonly List<Producto> Productos = new()
        {
            new Producto { Id = 1, Nombre = "Arroz", Descripcion = "Arroz extra de grano largo, ideal para tus comidas diarias. Bolsa de 1 kg.", Precio = 4.50m, Categoria = "Abarrotes", Imagen = "/images/arroz.svg", Disponible = true, EnOferta = true },
            new Producto { Id = 2, Nombre = "Azúcar", Descripcion = "Azúcar rubia natural, perfecta para endulzar tus bebidas y postres. Bolsa de 1 kg.", Precio = 3.80m, Categoria = "Abarrotes", Imagen = "/images/azucar.svg", Disponible = true, EnOferta = false },
            new Producto { Id = 3, Nombre = "Aceite", Descripcion = "Aceite vegetal puro para cocinar tus mejores recetas. Botella de 1 litro.", Precio = 9.90m, Categoria = "Abarrotes", Imagen = "/images/aceite.svg", Disponible = true, EnOferta = true },
            new Producto { Id = 4, Nombre = "Fideos", Descripcion = "Fideos de trigo de cocción rápida. Paquete de 500 g.", Precio = 3.20m, Categoria = "Abarrotes", Imagen = "/images/fideos.svg", Disponible = true, EnOferta = false },
            new Producto { Id = 5, Nombre = "Leche", Descripcion = "Leche evaporada enriquecida con vitaminas. Lata de 400 g.", Precio = 4.20m, Categoria = "Lácteos y Huevos", Imagen = "/images/leche.svg", Disponible = true, EnOferta = true },
            new Producto { Id = 6, Nombre = "Harina", Descripcion = "Harina sin preparar para repostería y cocina. Bolsa de 1 kg.", Precio = 5.10m, Categoria = "Abarrotes", Imagen = "/images/harina.svg", Disponible = true, EnOferta = false },
            new Producto { Id = 7, Nombre = "Huevos", Descripcion = "Huevos frescos de granja, ricos en proteínas. Bandeja de 15 unidades.", Precio = 8.50m, Categoria = "Lácteos y Huevos", Imagen = "/images/huevos.svg", Disponible = true, EnOferta = false },
            new Producto { Id = 8, Nombre = "Detergente", Descripcion = "Detergente en polvo con poder quitamanchas y aroma fresco. Bolsa de 1 kg.", Precio = 12.50m, Categoria = "Limpieza", Imagen = "/images/detergente.svg", Disponible = true, EnOferta = true },
            new Producto { Id = 9, Nombre = "Galletas", Descripcion = "Galletas crocantes con chispas de chocolate. Paquete familiar.", Precio = 2.80m, Categoria = "Bebidas y Snacks", Imagen = "/images/galletas.svg", Disponible = true, EnOferta = false },
            new Producto { Id = 10, Nombre = "Café", Descripcion = "Café instantáneo de aroma intenso para empezar el día. Frasco de 100 g.", Precio = 14.90m, Categoria = "Bebidas y Snacks", Imagen = "/images/cafe.svg", Disponible = true, EnOferta = true }
        };

        public static IEnumerable<Producto> ObtenerTodos() => Productos;

        public static Producto? ObtenerPorId(int id) => Productos.FirstOrDefault(p => p.Id == id);

        public static IEnumerable<Producto> ObtenerDestacados() => Productos.Take(4);

        public static IEnumerable<Producto> ObtenerOfertas() => Productos.Where(p => p.EnOferta);
    }
}
