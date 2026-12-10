using System;
using System.Collections.Generic;
using System.Linq;
using GameGear.Core.Interfaces;
using GameGear.Core.Reglas;

namespace GameGear.Core.Services
{
    public class GestorProductos : IGestorProductos
    {
        private List<Producto> productos;
        private int siguienteId;

        public GestorProductos()
        {
            // Catálogo inicial en memoria (mientras no hay base de datos)
            productos = new List<Producto>
            {
                Armar(1, "Mouse Gamer RGB", "Perifericos", 79.90m, 25, "Logitech",
                      "Mouse óptico con sensor de alta precisión e iluminación RGB personalizable.",
                      "DPI: 12000", "Conexión: Inalámbrico", "Iluminación RGB: Sí"),
                Armar(2, "Teclado Mecanico TKL", "Perifericos", 189.90m, 15, "Redragon",
                      "Teclado mecánico compacto sin bloque numérico, ideal para ganar espacio en el escritorio.",
                      "Tipo de switch: Rojo", "Formato: TKL", "Iluminación RGB: Sí"),
                Armar(3, "Silla Gamer Reclinable", "Sillas", 649.00m, 8, "Cougar",
                      "Silla ergonómica con respaldo reclinable y soporte lumbar.",
                      "Reclinación: 180°", "Material: Cuero sintético"),
                Armar(4, "Audifonos 7.1 Surround", "Perifericos", 129.90m, 20, "HyperX",
                      "Audífonos con sonido envolvente 7.1 y micrófono desmontable.",
                      "Sonido: Surround 7.1", "Conexión: USB", "Iluminación RGB: No"),
                Armar(5, "Tarjeta de Video RTX 4060", "Componentes", 1499.00m, 5, "ASUS",
                      "Tarjeta gráfica para jugar en 1080p y 1440p con trazado de rayos.",
                      "Memoria: 8GB", "Tipo de memoria: GDDR6", "Interfaz: PCIe 4.0"),
                Armar(6, "Memoria RAM 16GB DDR4", "Componentes", 249.00m, 30, "Kingston",
                      "Módulo de memoria RAM de alto rendimiento para equipos de escritorio.",
                      "Capacidad: 16GB", "Frecuencia: 3200MHz", "Tipo: DDR4"),
                Armar(7, "Mousepad XL", "Perifericos", 39.90m, 40, "Razer",
                      "Alfombrilla extendida con superficie de tela y base antideslizante.",
                      "Tamaño: XL", "Iluminación RGB: No"),
                Armar(8, "Trigger Movil L1 R1", "Celulares", 24.90m, 50, "Black Shark",
                      "Gatillos para celular que añaden botones L1 y R1 para juegos de disparos.",
                      "Compatibilidad: Android / iOS", "Botones: L1 / R1"),
                Armar(9, "Mouse Gamer Inalambrico Ligero", "Perifericos", 249.90m, 12, "Razer",
                      "Mouse inalámbrico ultraligero de baja latencia para juego competitivo.",
                      "DPI: 20000", "Conexión: Inalámbrico", "Iluminación RGB: No"),
                Armar(10, "Mouse Gamer Economico", "Perifericos", 45.90m, 60, "Redragon",
                      "Mouse con cable, ideal para empezar, con iluminación RGB.",
                      "DPI: 8000", "Conexión: Cableado", "Iluminación RGB: Sí"),
                Armar(11, "Teclado Mecanico Full Size", "Perifericos", 299.90m, 10, "Corsair",
                      "Teclado mecánico de tamaño completo con teclas multimedia.",
                      "Tipo de switch: Azul", "Formato: Full size", "Iluminación RGB: Sí"),
                Armar(12, "Teclado Inalambrico Mecanico", "Perifericos", 349.90m, 6, "Logitech",
                      "Teclado mecánico inalámbrico con conexión Bluetooth y de larga duración.",
                      "Tipo de switch: Marrón", "Formato: TKL", "Conexión: Bluetooth", "Iluminación RGB: No"),
                Armar(13, "Audifonos Inalambricos Pro", "Perifericos", 459.90m, 8, "SteelSeries",
                      "Audífonos inalámbricos con micrófono retráctil y batería de larga duración.",
                      "Sonido: Estéreo", "Conexión: Inalámbrico", "Iluminación RGB: No"),
                Armar(14, "Headset Gamer USB", "Perifericos", 99.90m, 35, "Redragon",
                      "Headset con sonido envolvente virtual 7.1 y almohadillas acolchadas.",
                      "Sonido: Surround 7.1", "Conexión: USB", "Iluminación RGB: Sí"),
                Armar(15, "Microfono USB para Streaming", "Perifericos", 219.90m, 14, "HyperX",
                      "Micrófono condensador USB con filtro antipop para streaming y podcasts.",
                      "Tipo: Condensador", "Conexión: USB"),
                Armar(16, "Webcam Full HD 1080p", "Perifericos", 179.90m, 18, "Logitech",
                      "Cámara web con enfoque automático para transmisiones y videollamadas.",
                      "Resolución: 1080p", "Conexión: USB"),
                Armar(17, "Mousepad RGB Extendido", "Perifericos", 129.90m, 22, "Corsair",
                      "Alfombrilla extendida con borde de iluminación RGB.",
                      "Tamaño: XL", "Iluminación RGB: Sí"),
                Armar(18, "Control Inalambrico para PC", "Perifericos", 199.90m, 16, "Microsoft",
                      "Control inalámbrico compatible con PC y consolas Xbox.",
                      "Conexión: Inalámbrico", "Compatibilidad: PC / Xbox"),
                Armar(19, "Tarjeta de Video RX 7600", "Componentes", 1199.00m, 7, "Gigabyte",
                      "Tarjeta gráfica AMD para jugar en 1080p con altas tasas de cuadros.",
                      "Memoria: 8GB", "Tipo de memoria: GDDR6", "Interfaz: PCIe 4.0"),
                Armar(20, "Tarjeta de Video RTX 4070 Super", "Componentes", 2899.00m, 4, "MSI",
                      "Tarjeta gráfica de gama alta para jugar en 1440p con trazado de rayos.",
                      "Memoria: 12GB", "Tipo de memoria: GDDR6X", "Interfaz: PCIe 4.0"),
                Armar(21, "Memoria RAM 32GB DDR5", "Componentes", 579.00m, 12, "Corsair",
                      "Kit de memoria DDR5 de alta frecuencia para plataformas modernas.",
                      "Capacidad: 32GB", "Frecuencia: 6000MHz", "Tipo: DDR5"),
                Armar(22, "Memoria RAM 8GB DDR4", "Componentes", 139.00m, 45, "Crucial",
                      "Módulo de memoria DDR4 para equipos de escritorio.",
                      "Capacidad: 8GB", "Frecuencia: 3200MHz", "Tipo: DDR4"),
                Armar(23, "Procesador Ryzen 5 5600", "Componentes", 599.00m, 15, "AMD",
                      "Procesador de 6 núcleos con excelente relación precio y rendimiento.",
                      "Socket: AM4", "Núcleos: 6", "Frecuencia: 3.5GHz"),
                Armar(24, "Procesador Ryzen 7 7700", "Componentes", 1099.00m, 9, "AMD",
                      "Procesador de 8 núcleos para juegos y multitarea exigente.",
                      "Socket: AM5", "Núcleos: 8", "Frecuencia: 3.8GHz"),
                Armar(25, "Procesador Core i5-13400F", "Componentes", 749.00m, 11, "Intel",
                      "Procesador de 10 núcleos para equipos de juego de gama media.",
                      "Socket: LGA1700", "Núcleos: 10", "Frecuencia: 2.5GHz"),
                Armar(26, "Placa Madre B550", "Componentes", 429.00m, 10, "ASUS",
                      "Placa madre ATX para procesadores Ryzen con memoria DDR4.",
                      "Socket: AM4", "Formato: ATX", "Tipo: DDR4"),
                Armar(27, "Placa Madre B650", "Componentes", 759.00m, 6, "Gigabyte",
                      "Placa madre ATX para procesadores Ryzen 7000 con memoria DDR5.",
                      "Socket: AM5", "Formato: ATX", "Tipo: DDR5"),
                Armar(28, "Placa Madre B760", "Componentes", 599.00m, 8, "MSI",
                      "Placa madre micro-ATX para procesadores Intel de 12.ª y 13.ª generación.",
                      "Socket: LGA1700", "Formato: Micro-ATX", "Tipo: DDR4"),
                Armar(29, "SSD NVMe 1TB", "Componentes", 289.00m, 25, "Kingston",
                      "Unidad de estado sólido NVMe de alta velocidad.",
                      "Capacidad: 1TB", "Interfaz: NVMe PCIe 4.0"),
                Armar(30, "SSD SATA 480GB", "Componentes", 159.00m, 30, "Crucial",
                      "Unidad de estado sólido SATA para renovar equipos antiguos.",
                      "Capacidad: 480GB", "Interfaz: SATA"),
                Armar(31, "Fuente de Poder 650W", "Componentes", 249.00m, 14, "Corsair",
                      "Fuente de poder de 650W con certificación 80 Plus Bronze.",
                      "Potencia: 650W", "Certificación: 80 Plus Bronze"),
                Armar(32, "Fuente de Poder 750W Gold", "Componentes", 389.00m, 3, "Cooler Master",
                      "Fuente de poder de 750W con certificación 80 Plus Gold.",
                      "Potencia: 750W", "Certificación: 80 Plus Gold"),
                Armar(33, "Gabinete ATX Vidrio Templado", "Componentes", 279.00m, 13, "Cooler Master",
                      "Gabinete ATX con panel de vidrio templado y ventiladores RGB.",
                      "Formato: ATX", "Iluminación RGB: Sí"),
                Armar(34, "Refrigeracion Liquida 240mm", "Componentes", 349.00m, 9, "Corsair",
                      "Refrigeración líquida todo en uno con radiador de 240mm.",
                      "Tipo: Líquida", "Tamaño: 240mm", "Iluminación RGB: Sí"),
                Armar(35, "Laptop Gamer TUF F15", "Laptops", 3799.00m, 6, "ASUS",
                      "Laptop gamer resistente con pantalla de alta frecuencia.",
                      "Procesador: Core i5", "Memoria RAM: 16GB", "Pantalla: 15.6 pulgadas", "Tarjeta gráfica: RTX 4050"),
                Armar(36, "Laptop Gamer Legion 5", "Laptops", 4999.00m, 4, "Lenovo",
                      "Laptop gamer con excelente refrigeración y teclado cómodo.",
                      "Procesador: Ryzen 7", "Memoria RAM: 16GB", "Pantalla: 15.6 pulgadas", "Tarjeta gráfica: RTX 4060"),
                Armar(37, "Laptop Gamer Victus 16", "Laptops", 3999.00m, 5, "HP",
                      "Laptop gamer de pantalla amplia para juego y trabajo.",
                      "Procesador: Ryzen 5", "Memoria RAM: 16GB", "Pantalla: 16.1 pulgadas", "Tarjeta gráfica: RTX 3050"),
                Armar(38, "Laptop Gamer Nitro 5", "Laptops", 3599.00m, 7, "Acer",
                      "Laptop gamer de gama media con pantalla de 144Hz.",
                      "Procesador: Core i5", "Memoria RAM: 8GB", "Pantalla: 15.6 pulgadas", "Tarjeta gráfica: RTX 3050"),
                Armar(39, "Laptop Gamer Thin GF63", "Laptops", 3299.00m, 8, "MSI",
                      "Laptop gamer delgada y ligera para empezar a jugar.",
                      "Procesador: Core i5", "Memoria RAM: 8GB", "Pantalla: 15.6 pulgadas", "Tarjeta gráfica: GTX 1650"),
                Armar(40, "Monitor 24 pulgadas 144Hz", "Monitores", 549.00m, 17, "AOC",
                      "Monitor Full HD con panel IPS y 144Hz de frecuencia.",
                      "Tamaño: 24 pulgadas", "Frecuencia: 144Hz", "Panel: IPS", "Resolución: Full HD"),
                Armar(41, "Monitor 27 pulgadas 165Hz", "Monitores", 999.00m, 9, "ASUS",
                      "Monitor QHD de 27 pulgadas con panel IPS y 165Hz.",
                      "Tamaño: 27 pulgadas", "Frecuencia: 165Hz", "Panel: IPS", "Resolución: QHD"),
                Armar(42, "Monitor Curvo 32 pulgadas", "Monitores", 1299.00m, 5, "Samsung",
                      "Monitor curvo QHD de 32 pulgadas para mayor inmersión.",
                      "Tamaño: 32 pulgadas", "Frecuencia: 165Hz", "Panel: VA", "Resolución: QHD"),
                Armar(43, "Monitor 24 pulgadas 240Hz", "Monitores", 899.00m, 7, "LG",
                      "Monitor Full HD de 240Hz para juegos competitivos.",
                      "Tamaño: 24 pulgadas", "Frecuencia: 240Hz", "Panel: IPS", "Resolución: Full HD"),
                Armar(44, "Silla Gamer con Soporte Lumbar", "Sillas", 899.00m, 6, "Razer",
                      "Silla gamer con cojín lumbar integrado y reposabrazos 4D.",
                      "Reclinación: 165°", "Material: Cuero sintético"),
                Armar(45, "Silla Ergonomica de Malla", "Sillas", 799.00m, 10, "Corsair",
                      "Silla ergonómica con respaldo de malla transpirable.",
                      "Reclinación: 135°", "Material: Malla"),
                Armar(46, "Silla Gamer Economica", "Sillas", 449.00m, 15, "Redragon",
                      "Silla gamer básica y cómoda para sesiones largas.",
                      "Reclinación: 150°", "Material: Tela"),
                Armar(47, "Celular Gamer Black Shark 5 Pro", "Celulares", 2599.00m, 5, "Black Shark",
                      "Celular gamer con gatillos táctiles y refrigeración avanzada.",
                      "RAM: 16GB", "Almacenamiento: 256GB", "Pantalla: AMOLED 144Hz"),
                Armar(48, "Celular RedMagic 9 Pro", "Celulares", 3199.00m, 4, "RedMagic",
                      "Celular gamer con ventilador integrado y pantalla sin cámara frontal visible.",
                      "RAM: 16GB", "Almacenamiento: 512GB", "Pantalla: AMOLED 120Hz"),
                Armar(49, "Celular POCO X6 Pro", "Celulares", 1299.00m, 12, "Xiaomi",
                      "Celular de alto rendimiento con muy buena relación precio y potencia.",
                      "RAM: 8GB", "Almacenamiento: 256GB", "Pantalla: AMOLED 120Hz"),
                Armar(50, "Celular Galaxy A55", "Celulares", 1499.00m, 10, "Samsung",
                      "Celular de gama media con pantalla Super AMOLED y buena batería.",
                      "RAM: 8GB", "Almacenamiento: 256GB", "Pantalla: Super AMOLED 120Hz"),
                Armar(51, "Gamepad Movil Bluetooth", "Celulares", 149.90m, 20, "GameSir",
                      "Control con soporte telescópico para jugar en el celular.",
                      "Conexión: Bluetooth", "Compatibilidad: Android / iOS"),
                Armar(52, "Enfriador para Celular", "Celulares", 89.90m, 25, "Black Shark",
                      "Enfriador termoeléctrico que evita el sobrecalentamiento al jugar.",
                      "Tipo: Termoeléctrico", "Compatibilidad: Universal")
            };

            siguienteId = productos.Max(p => p.Id) + 1;
        }

        private Producto Armar(int id, string nombre, string categoria, decimal precio, int stock,
                               string marca, string descripcion, params string[] ficha)
        {
            Producto producto = new Producto(id, nombre, categoria, precio, stock);
            producto.Marca = marca;
            producto.Descripcion = descripcion;

            ReglasProducto.ParsearAtributos(string.Join("\n", ficha), out List<AtributoProducto> atributos);
            producto.Atributos = atributos;

            return producto;
        }

        public List<Producto> ObtenerTodos()
        {
            return productos.Where(p => p.Activo).ToList();
        }

        public Producto ObtenerPorId(int id)
        {
            return productos.FirstOrDefault(p => p.Id == id);
        }

        public List<string> ObtenerCategorias()
        {
            return productos.Where(p => p.Activo).Select(p => p.Categoria).Distinct().OrderBy(c => c).ToList();
        }

        public List<string> ObtenerMarcas()
        {
            return productos
                .Where(p => p.Activo && !string.IsNullOrWhiteSpace(p.Marca))
                .Select(p => p.Marca).Distinct().OrderBy(m => m).ToList();
        }

        public List<Producto> ObtenerTodosAdmin()
        {
            return productos.OrderBy(p => p.Id).ToList();
        }

        public List<Producto> ObtenerStockBajo()
        {
            return productos.Where(p => p.Activo && p.TieneStockBajo()).OrderBy(p => p.Stock).ToList();
        }

        public string Crear(Producto producto)
        {
            string error = ReglasProducto.Validar(producto.Nombre, producto.Marca, producto.Categoria,
                producto.Descripcion, producto.Precio, producto.Stock, producto.StockMinimo, producto.ImagenUrl);
            if (error != null)
            {
                return error;
            }

            producto.Id = siguienteId;
            siguienteId++;
            Normalizar(producto);
            productos.Add(producto);

            return "Producto creado correctamente.";
        }

        public string Actualizar(Producto producto)
        {
            Producto existente = ObtenerPorId(producto.Id);
            if (existente == null)
            {
                return "Error: el producto no existe.";
            }

            string error = ReglasProducto.Validar(producto.Nombre, producto.Marca, producto.Categoria,
                producto.Descripcion, producto.Precio, existente.Stock, producto.StockMinimo, producto.ImagenUrl);
            if (error != null)
            {
                return error;
            }

            Normalizar(producto);
            existente.Nombre = producto.Nombre;
            existente.Marca = producto.Marca;
            existente.Categoria = producto.Categoria;
            existente.Descripcion = producto.Descripcion;
            existente.Precio = producto.Precio;
            existente.ImagenUrl = producto.ImagenUrl;
            existente.StockMinimo = producto.StockMinimo;
            existente.Activo = producto.Activo;
            existente.Atributos = producto.Atributos;

            return "Producto actualizado correctamente.";
        }

        public string AjustarStock(int productoId, int ajuste)
        {
            string error = ReglasProducto.ValidarAjusteStock(ajuste);
            if (error != null)
            {
                return error;
            }

            Producto producto = ObtenerPorId(productoId);
            if (producto == null)
            {
                return "Error: el producto no existe.";
            }

            if (producto.Stock + ajuste < 0)
            {
                return $"Error: el stock no puede quedar negativo (stock actual: {producto.Stock}).";
            }

            producto.Stock += ajuste;
            return $"Stock actualizado: {producto.Stock} unidades disponibles.";
        }

        private void Normalizar(Producto producto)
        {
            producto.Nombre = producto.Nombre.Trim();
            producto.Categoria = producto.Categoria.Trim();
            producto.Marca = (producto.Marca ?? "").Trim();
            producto.Descripcion = (producto.Descripcion ?? "").Trim();
            producto.ImagenUrl = (producto.ImagenUrl ?? "").Trim();
        }
    }
}
