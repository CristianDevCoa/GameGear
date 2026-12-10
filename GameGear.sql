/* =====================================================================
   GameGear - Script de base de datos (SQL Server)
   Ejecutar completo en SSMS (o en el Explorador de objetos de SQL Server
   de Visual Studio). Se puede ejecutar varias veces sin borrar datos:
   solo crea lo que no exista.
   ===================================================================== */

IF DB_ID('GameGear') IS NULL
    CREATE DATABASE GameGear;
GO

USE GameGear;
GO

/* ---------------------------------------------------------------------
   TABLA: Usuarios
   La contraseña se guarda como HASH (PBKDF2), nunca en texto plano.
   --------------------------------------------------------------------- */
IF OBJECT_ID('dbo.Usuarios', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios (
        Id             INT IDENTITY(1,1) NOT NULL,
        Nombre         NVARCHAR(100)     NOT NULL,
        Email          NVARCHAR(150)     NOT NULL,
        PasswordHash   NVARCHAR(200)     NOT NULL,
        Rol            NVARCHAR(20)      NOT NULL CONSTRAINT DF_Usuarios_Rol DEFAULT 'Cliente',
        FechaRegistro  DATETIME2         NOT NULL CONSTRAINT DF_Usuarios_Fecha DEFAULT SYSDATETIME(),
        CONSTRAINT PK_Usuarios PRIMARY KEY (Id),
        CONSTRAINT UQ_Usuarios_Email UNIQUE (Email)
    );
END
GO

/* ---------------------------------------------------------------------
   Usuarios: datos personales (se completan desde "Perfil principal").
   Se agregan solo si aún no existen (sirve también para bases ya creadas).
   --------------------------------------------------------------------- */
IF COL_LENGTH('dbo.Usuarios', 'Apellidos') IS NULL
    ALTER TABLE dbo.Usuarios ADD Apellidos NVARCHAR(100) NOT NULL CONSTRAINT DF_Usuarios_Apellidos DEFAULT '';
IF COL_LENGTH('dbo.Usuarios', 'Dni') IS NULL
    ALTER TABLE dbo.Usuarios ADD Dni NVARCHAR(8) NOT NULL CONSTRAINT DF_Usuarios_Dni DEFAULT '';
IF COL_LENGTH('dbo.Usuarios', 'Telefono') IS NULL
    ALTER TABLE dbo.Usuarios ADD Telefono NVARCHAR(9) NOT NULL CONSTRAINT DF_Usuarios_Telefono DEFAULT '';
IF COL_LENGTH('dbo.Usuarios', 'FechaNacimiento') IS NULL
    ALTER TABLE dbo.Usuarios ADD FechaNacimiento DATE NULL;
IF COL_LENGTH('dbo.Usuarios', 'Direccion') IS NULL
    ALTER TABLE dbo.Usuarios ADD Direccion NVARCHAR(200) NOT NULL CONSTRAINT DF_Usuarios_Direccion DEFAULT '';
IF COL_LENGTH('dbo.Usuarios', 'Ciudad') IS NULL
    ALTER TABLE dbo.Usuarios ADD Ciudad NVARCHAR(100) NOT NULL CONSTRAINT DF_Usuarios_Ciudad DEFAULT '';
GO

/* Un mismo DNI no puede estar en dos cuentas (los vacíos no cuentan) */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Usuarios_Dni' AND object_id = OBJECT_ID('dbo.Usuarios'))
    CREATE UNIQUE INDEX UX_Usuarios_Dni ON dbo.Usuarios (Dni) WHERE Dni <> '';
GO

/* ---------------------------------------------------------------------
   TABLA: Productos
   --------------------------------------------------------------------- */
IF OBJECT_ID('dbo.Productos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Productos (
        Id         INT IDENTITY(1,1) NOT NULL,
        Nombre     NVARCHAR(150)     NOT NULL,
        Categoria  NVARCHAR(50)      NOT NULL,
        Precio     DECIMAL(10,2)     NOT NULL,
        Stock      INT               NOT NULL,
        CONSTRAINT PK_Productos PRIMARY KEY (Id),
        CONSTRAINT CK_Productos_Precio CHECK (Precio >= 0),
        CONSTRAINT CK_Productos_Stock  CHECK (Stock >= 0)
    );
END
GO

/* ---------------------------------------------------------------------
   Productos: columnas de la ficha y del control de inventario.
   Se agregan solo si aún no existen (sirve también para bases ya creadas).
   --------------------------------------------------------------------- */
IF COL_LENGTH('dbo.Productos', 'Marca') IS NULL
    ALTER TABLE dbo.Productos ADD Marca NVARCHAR(50) NOT NULL CONSTRAINT DF_Productos_Marca DEFAULT '';
IF COL_LENGTH('dbo.Productos', 'Descripcion') IS NULL
    ALTER TABLE dbo.Productos ADD Descripcion NVARCHAR(1000) NOT NULL CONSTRAINT DF_Productos_Descripcion DEFAULT '';
IF COL_LENGTH('dbo.Productos', 'ImagenUrl') IS NULL
    ALTER TABLE dbo.Productos ADD ImagenUrl NVARCHAR(500) NOT NULL CONSTRAINT DF_Productos_ImagenUrl DEFAULT '';
IF COL_LENGTH('dbo.Productos', 'StockMinimo') IS NULL
    ALTER TABLE dbo.Productos ADD StockMinimo INT NOT NULL CONSTRAINT DF_Productos_StockMinimo DEFAULT 5;
IF COL_LENGTH('dbo.Productos', 'Activo') IS NULL
    ALTER TABLE dbo.Productos ADD Activo BIT NOT NULL CONSTRAINT DF_Productos_Activo DEFAULT 1;
GO

/* ---------------------------------------------------------------------
   TABLA: ProductoAtributos  (ficha técnica y filtros técnicos)
   Cada fila es un dato del producto: Frecuencia = 3200MHz, Socket = AM5...
   Un producto tiene muchos atributos; no se repite el mismo nombre.
   --------------------------------------------------------------------- */
IF OBJECT_ID('dbo.ProductoAtributos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ProductoAtributos (
        Id          INT IDENTITY(1,1) NOT NULL,
        ProductoId  INT               NOT NULL,
        Nombre      NVARCHAR(50)      NOT NULL,
        Valor       NVARCHAR(100)     NOT NULL,
        CONSTRAINT PK_ProductoAtributos PRIMARY KEY (Id),
        CONSTRAINT FK_Atributos_Productos FOREIGN KEY (ProductoId)
            REFERENCES dbo.Productos (Id) ON DELETE CASCADE,
        CONSTRAINT UQ_Atributos_Producto_Nombre UNIQUE (ProductoId, Nombre)
    );
END
GO

/* ---------------------------------------------------------------------
   TABLA: Pedidos  (1 usuario -> N pedidos)
   --------------------------------------------------------------------- */
IF OBJECT_ID('dbo.Pedidos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Pedidos (
        Id            INT IDENTITY(1,1) NOT NULL,
        UsuarioId     INT               NOT NULL,
        Fecha         DATETIME2         NOT NULL CONSTRAINT DF_Pedidos_Fecha DEFAULT SYSDATETIME(),
        Total         DECIMAL(10,2)     NOT NULL,
        MedioPago     NVARCHAR(20)      NOT NULL,
        TipoEntrega   NVARCHAR(20)      NOT NULL,
        Estado        NVARCHAR(20)      NOT NULL CONSTRAINT DF_Pedidos_Estado DEFAULT 'Procesando',
        CONSTRAINT PK_Pedidos PRIMARY KEY (Id),
        CONSTRAINT FK_Pedidos_Usuarios FOREIGN KEY (UsuarioId) REFERENCES dbo.Usuarios (Id),
        CONSTRAINT CK_Pedidos_Total       CHECK (Total >= 0),
        CONSTRAINT CK_Pedidos_MedioPago   CHECK (MedioPago IN ('Tarjeta', 'YapePlin', 'Contraentrega')),
        CONSTRAINT CK_Pedidos_TipoEntrega CHECK (TipoEntrega IN ('RecojoEnTienda', 'Delivery')),
        CONSTRAINT CK_Pedidos_Estado      CHECK (Estado IN ('Procesando', 'Enviado', 'ListoParaRecoger', 'Entregado'))
    );

    CREATE INDEX IX_Pedidos_UsuarioId ON dbo.Pedidos (UsuarioId);
END
GO

/* Pedidos: descuento aplicado (por ejemplo, S/ 25 de la primera compra).
   Total = suma de las líneas - Descuento. */
IF COL_LENGTH('dbo.Pedidos', 'Descuento') IS NULL
    ALTER TABLE dbo.Pedidos ADD Descuento DECIMAL(10,2) NOT NULL
        CONSTRAINT DF_Pedidos_Descuento DEFAULT 0
        CONSTRAINT CK_Pedidos_Descuento CHECK (Descuento >= 0);
GO

/* ---------------------------------------------------------------------
   TABLA: DetallePedido  (1 pedido -> N líneas; cada línea apunta a 1 producto)
   Guarda PrecioUnitario: el precio que tenía el producto AL MOMENTO de la
   compra, para que el historial no cambie si el precio se modifica después.
   --------------------------------------------------------------------- */
IF OBJECT_ID('dbo.DetallePedido', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DetallePedido (
        Id              INT IDENTITY(1,1) NOT NULL,
        PedidoId        INT               NOT NULL,
        ProductoId      INT               NOT NULL,
        Cantidad        INT               NOT NULL,
        PrecioUnitario  DECIMAL(10,2)     NOT NULL,
        CONSTRAINT PK_DetallePedido PRIMARY KEY (Id),
        CONSTRAINT FK_Detalle_Pedidos   FOREIGN KEY (PedidoId)   REFERENCES dbo.Pedidos (Id),
        CONSTRAINT FK_Detalle_Productos FOREIGN KEY (ProductoId) REFERENCES dbo.Productos (Id),
        CONSTRAINT CK_Detalle_Cantidad CHECK (Cantidad > 0),
        CONSTRAINT CK_Detalle_Precio   CHECK (PrecioUnitario >= 0)
    );

    CREATE INDEX IX_Detalle_PedidoId ON dbo.DetallePedido (PedidoId);
END
GO

/* ---------------------------------------------------------------------
   TABLA: Calificaciones  (estrellas y comentario de un cliente a un producto)
   Un cliente puede calificar cada producto UNA sola vez (si vuelve a
   calificar, se actualiza su calificación). Puntaje de 1 a 5.
   --------------------------------------------------------------------- */
IF OBJECT_ID('dbo.Calificaciones', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Calificaciones (
        Id          INT IDENTITY(1,1) NOT NULL,
        ProductoId  INT               NOT NULL,
        UsuarioId   INT               NOT NULL,
        Puntaje     TINYINT           NOT NULL,
        Comentario  NVARCHAR(500)     NOT NULL CONSTRAINT DF_Calificaciones_Comentario DEFAULT '',
        Fecha       DATETIME2         NOT NULL CONSTRAINT DF_Calificaciones_Fecha DEFAULT SYSDATETIME(),
        CONSTRAINT PK_Calificaciones PRIMARY KEY (Id),
        CONSTRAINT FK_Calificaciones_Productos FOREIGN KEY (ProductoId) REFERENCES dbo.Productos (Id),
        CONSTRAINT FK_Calificaciones_Usuarios  FOREIGN KEY (UsuarioId)  REFERENCES dbo.Usuarios (Id),
        CONSTRAINT CK_Calificaciones_Puntaje CHECK (Puntaje BETWEEN 1 AND 5),
        CONSTRAINT UQ_Calificaciones_Producto_Usuario UNIQUE (ProductoId, UsuarioId)
    );
END
GO

/* ---------------------------------------------------------------------
   ROLES: solo existen Cliente y Administrador (se eliminó el rol Vendedor).
   - La cuenta de vendedor de prueba se borra si no tiene compras ni calificaciones.
   - Si ya tenía historial, la cuenta se conserva pero pasa a ser Cliente.
   --------------------------------------------------------------------- */
DELETE u
FROM dbo.Usuarios u
WHERE u.Rol = 'Vendedor'
  AND NOT EXISTS (SELECT 1 FROM dbo.Pedidos p WHERE p.UsuarioId = u.Id)
  AND NOT EXISTS (SELECT 1 FROM dbo.Calificaciones c WHERE c.UsuarioId = u.Id);

UPDATE dbo.Usuarios SET Rol = 'Cliente' WHERE Rol = 'Vendedor';
GO

IF EXISTS (SELECT 1 FROM sys.check_constraints
           WHERE name = 'CK_Usuarios_Rol' AND parent_object_id = OBJECT_ID('dbo.Usuarios'))
    ALTER TABLE dbo.Usuarios DROP CONSTRAINT CK_Usuarios_Rol;
GO

ALTER TABLE dbo.Usuarios
    ADD CONSTRAINT CK_Usuarios_Rol CHECK (Rol IN ('Cliente', 'Administrador'));
GO

/* ---------------------------------------------------------------------
   DATOS INICIALES
   Usuarios de prueba, uno por rol (contraseñas ya convertidas a hash):

     Rol            Correo                   Contraseña
     Administrador  alberth@gamegear.com     123456
     Cliente        cliente@gamegear.com     abcdef
   --------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Email = 'alberth@gamegear.com')
    INSERT INTO dbo.Usuarios (Nombre, Email, PasswordHash, Rol)
    VALUES ('Alberth', 'alberth@gamegear.com', '100000.6XJc3ndMb98NiPlx6MBUtw==.2Idiw8YowvwNCuMoslyhyD3H/iFtnSM/O04p8Mfhiqk=', 'Administrador');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Email = 'cliente@gamegear.com')
    INSERT INTO dbo.Usuarios (Nombre, Email, PasswordHash, Rol)
    VALUES ('Cliente Prueba', 'cliente@gamegear.com', '100000.kEOu3PXLauQohcrXxcWEDg==.upjwtjSrYnIQncE+vVpWIqKhN307hWDUR1eaMmxX/58=', 'Cliente');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Productos)
BEGIN
    INSERT INTO dbo.Productos (Nombre, Categoria, Precio, Stock) VALUES
    ('Mouse Gamer RGB',           'Perifericos', 79.90,   25),
    ('Teclado Mecanico TKL',      'Perifericos', 189.90,  15),
    ('Silla Gamer Reclinable',    'Sillas',      649.00,  8),
    ('Audifonos 7.1 Surround',    'Perifericos', 129.90,  20),
    ('Tarjeta de Video RTX 4060', 'Componentes', 1499.00, 5),
    ('Memoria RAM 16GB DDR4',     'Componentes', 249.00,  30),
    ('Mousepad XL',               'Perifericos', 39.90,   40),
    ('Trigger Movil L1 R1',       'Movil',       24.90,   50);
END
GO

/* ---------------------------------------------------------------------
   Ficha de los productos de ejemplo (solo si aún no tienen marca)
   --------------------------------------------------------------------- */
UPDATE dbo.Productos SET Marca = N'Logitech',    Descripcion = N'Mouse óptico con sensor de alta precisión e iluminación RGB personalizable.'                       WHERE Nombre = 'Mouse Gamer RGB'           AND Marca = '';
UPDATE dbo.Productos SET Marca = N'Redragon',    Descripcion = N'Teclado mecánico compacto sin bloque numérico, ideal para ganar espacio en el escritorio.'        WHERE Nombre = 'Teclado Mecanico TKL'      AND Marca = '';
UPDATE dbo.Productos SET Marca = N'Cougar',      Descripcion = N'Silla ergonómica con respaldo reclinable y soporte lumbar.'                                       WHERE Nombre = 'Silla Gamer Reclinable'    AND Marca = '';
UPDATE dbo.Productos SET Marca = N'HyperX',      Descripcion = N'Audífonos con sonido envolvente 7.1 y micrófono desmontable.'                                     WHERE Nombre = 'Audifonos 7.1 Surround'    AND Marca = '';
UPDATE dbo.Productos SET Marca = N'ASUS',        Descripcion = N'Tarjeta gráfica para jugar en 1080p y 1440p con trazado de rayos.'                                WHERE Nombre = 'Tarjeta de Video RTX 4060' AND Marca = '';
UPDATE dbo.Productos SET Marca = N'Kingston',    Descripcion = N'Módulo de memoria RAM de alto rendimiento para equipos de escritorio.'                            WHERE Nombre = 'Memoria RAM 16GB DDR4'     AND Marca = '';
UPDATE dbo.Productos SET Marca = N'Razer',       Descripcion = N'Alfombrilla extendida con superficie de tela y base antideslizante.'                              WHERE Nombre = 'Mousepad XL'               AND Marca = '';
UPDATE dbo.Productos SET Marca = N'Black Shark', Descripcion = N'Gatillos para celular que añaden botones L1 y R1 para juegos de disparos.'                      WHERE Nombre = 'Trigger Movil L1 R1'      AND Marca = '';
GO

/* ---------------------------------------------------------------------
   CATÁLOGO: la categoría "Movil" ahora se llama "Celulares", y se agregan los
   productos que falten. Solo inserta lo que no existe (se puede repetir).
   --------------------------------------------------------------------- */
UPDATE dbo.Productos SET Categoria = 'Celulares' WHERE Categoria = 'Movil';
GO

INSERT INTO dbo.Productos (Nombre, Categoria, Precio, Stock, Marca, Descripcion)
SELECT v.Nombre, v.Categoria, v.Precio, v.Stock, v.Marca, v.Descripcion
FROM (VALUES
        (N'Mouse Gamer RGB', N'Perifericos', 79.90, 25, N'Logitech', N'Mouse óptico con sensor de alta precisión e iluminación RGB personalizable.'),
        (N'Teclado Mecanico TKL', N'Perifericos', 189.90, 15, N'Redragon', N'Teclado mecánico compacto sin bloque numérico, ideal para ganar espacio en el escritorio.'),
        (N'Silla Gamer Reclinable', N'Sillas', 649.00, 8, N'Cougar', N'Silla ergonómica con respaldo reclinable y soporte lumbar.'),
        (N'Audifonos 7.1 Surround', N'Perifericos', 129.90, 20, N'HyperX', N'Audífonos con sonido envolvente 7.1 y micrófono desmontable.'),
        (N'Tarjeta de Video RTX 4060', N'Componentes', 1499.00, 5, N'ASUS', N'Tarjeta gráfica para jugar en 1080p y 1440p con trazado de rayos.'),
        (N'Memoria RAM 16GB DDR4', N'Componentes', 249.00, 30, N'Kingston', N'Módulo de memoria RAM de alto rendimiento para equipos de escritorio.'),
        (N'Mousepad XL', N'Perifericos', 39.90, 40, N'Razer', N'Alfombrilla extendida con superficie de tela y base antideslizante.'),
        (N'Trigger Movil L1 R1', N'Celulares', 24.90, 50, N'Black Shark', N'Gatillos para celular que añaden botones L1 y R1 para juegos de disparos.'),
        (N'Mouse Gamer Inalambrico Ligero', N'Perifericos', 249.90, 12, N'Razer', N'Mouse inalámbrico ultraligero de baja latencia para juego competitivo.'),
        (N'Mouse Gamer Economico', N'Perifericos', 45.90, 60, N'Redragon', N'Mouse con cable, ideal para empezar, con iluminación RGB.'),
        (N'Teclado Mecanico Full Size', N'Perifericos', 299.90, 10, N'Corsair', N'Teclado mecánico de tamaño completo con teclas multimedia.'),
        (N'Teclado Inalambrico Mecanico', N'Perifericos', 349.90, 6, N'Logitech', N'Teclado mecánico inalámbrico con conexión Bluetooth y de larga duración.'),
        (N'Audifonos Inalambricos Pro', N'Perifericos', 459.90, 8, N'SteelSeries', N'Audífonos inalámbricos con micrófono retráctil y batería de larga duración.'),
        (N'Headset Gamer USB', N'Perifericos', 99.90, 35, N'Redragon', N'Headset con sonido envolvente virtual 7.1 y almohadillas acolchadas.'),
        (N'Microfono USB para Streaming', N'Perifericos', 219.90, 14, N'HyperX', N'Micrófono condensador USB con filtro antipop para streaming y podcasts.'),
        (N'Webcam Full HD 1080p', N'Perifericos', 179.90, 18, N'Logitech', N'Cámara web con enfoque automático para transmisiones y videollamadas.'),
        (N'Mousepad RGB Extendido', N'Perifericos', 129.90, 22, N'Corsair', N'Alfombrilla extendida con borde de iluminación RGB.'),
        (N'Control Inalambrico para PC', N'Perifericos', 199.90, 16, N'Microsoft', N'Control inalámbrico compatible con PC y consolas Xbox.'),
        (N'Tarjeta de Video RX 7600', N'Componentes', 1199.00, 7, N'Gigabyte', N'Tarjeta gráfica AMD para jugar en 1080p con altas tasas de cuadros.'),
        (N'Tarjeta de Video RTX 4070 Super', N'Componentes', 2899.00, 4, N'MSI', N'Tarjeta gráfica de gama alta para jugar en 1440p con trazado de rayos.'),
        (N'Memoria RAM 32GB DDR5', N'Componentes', 579.00, 12, N'Corsair', N'Kit de memoria DDR5 de alta frecuencia para plataformas modernas.'),
        (N'Memoria RAM 8GB DDR4', N'Componentes', 139.00, 45, N'Crucial', N'Módulo de memoria DDR4 para equipos de escritorio.'),
        (N'Procesador Ryzen 5 5600', N'Componentes', 599.00, 15, N'AMD', N'Procesador de 6 núcleos con excelente relación precio y rendimiento.'),
        (N'Procesador Ryzen 7 7700', N'Componentes', 1099.00, 9, N'AMD', N'Procesador de 8 núcleos para juegos y multitarea exigente.'),
        (N'Procesador Core i5-13400F', N'Componentes', 749.00, 11, N'Intel', N'Procesador de 10 núcleos para equipos de juego de gama media.'),
        (N'Placa Madre B550', N'Componentes', 429.00, 10, N'ASUS', N'Placa madre ATX para procesadores Ryzen con memoria DDR4.'),
        (N'Placa Madre B650', N'Componentes', 759.00, 6, N'Gigabyte', N'Placa madre ATX para procesadores Ryzen 7000 con memoria DDR5.'),
        (N'Placa Madre B760', N'Componentes', 599.00, 8, N'MSI', N'Placa madre micro-ATX para procesadores Intel de 12.ª y 13.ª generación.'),
        (N'SSD NVMe 1TB', N'Componentes', 289.00, 25, N'Kingston', N'Unidad de estado sólido NVMe de alta velocidad.'),
        (N'SSD SATA 480GB', N'Componentes', 159.00, 30, N'Crucial', N'Unidad de estado sólido SATA para renovar equipos antiguos.'),
        (N'Fuente de Poder 650W', N'Componentes', 249.00, 14, N'Corsair', N'Fuente de poder de 650W con certificación 80 Plus Bronze.'),
        (N'Fuente de Poder 750W Gold', N'Componentes', 389.00, 3, N'Cooler Master', N'Fuente de poder de 750W con certificación 80 Plus Gold.'),
        (N'Gabinete ATX Vidrio Templado', N'Componentes', 279.00, 13, N'Cooler Master', N'Gabinete ATX con panel de vidrio templado y ventiladores RGB.'),
        (N'Refrigeracion Liquida 240mm', N'Componentes', 349.00, 9, N'Corsair', N'Refrigeración líquida todo en uno con radiador de 240mm.'),
        (N'Laptop Gamer TUF F15', N'Laptops', 3799.00, 6, N'ASUS', N'Laptop gamer resistente con pantalla de alta frecuencia.'),
        (N'Laptop Gamer Legion 5', N'Laptops', 4999.00, 4, N'Lenovo', N'Laptop gamer con excelente refrigeración y teclado cómodo.'),
        (N'Laptop Gamer Victus 16', N'Laptops', 3999.00, 5, N'HP', N'Laptop gamer de pantalla amplia para juego y trabajo.'),
        (N'Laptop Gamer Nitro 5', N'Laptops', 3599.00, 7, N'Acer', N'Laptop gamer de gama media con pantalla de 144Hz.'),
        (N'Laptop Gamer Thin GF63', N'Laptops', 3299.00, 8, N'MSI', N'Laptop gamer delgada y ligera para empezar a jugar.'),
        (N'Monitor 24 pulgadas 144Hz', N'Monitores', 549.00, 17, N'AOC', N'Monitor Full HD con panel IPS y 144Hz de frecuencia.'),
        (N'Monitor 27 pulgadas 165Hz', N'Monitores', 999.00, 9, N'ASUS', N'Monitor QHD de 27 pulgadas con panel IPS y 165Hz.'),
        (N'Monitor Curvo 32 pulgadas', N'Monitores', 1299.00, 5, N'Samsung', N'Monitor curvo QHD de 32 pulgadas para mayor inmersión.'),
        (N'Monitor 24 pulgadas 240Hz', N'Monitores', 899.00, 7, N'LG', N'Monitor Full HD de 240Hz para juegos competitivos.'),
        (N'Silla Gamer con Soporte Lumbar', N'Sillas', 899.00, 6, N'Razer', N'Silla gamer con cojín lumbar integrado y reposabrazos 4D.'),
        (N'Silla Ergonomica de Malla', N'Sillas', 799.00, 10, N'Corsair', N'Silla ergonómica con respaldo de malla transpirable.'),
        (N'Silla Gamer Economica', N'Sillas', 449.00, 15, N'Redragon', N'Silla gamer básica y cómoda para sesiones largas.'),
        (N'Celular Gamer Black Shark 5 Pro', N'Celulares', 2599.00, 5, N'Black Shark', N'Celular gamer con gatillos táctiles y refrigeración avanzada.'),
        (N'Celular RedMagic 9 Pro', N'Celulares', 3199.00, 4, N'RedMagic', N'Celular gamer con ventilador integrado y pantalla sin cámara frontal visible.'),
        (N'Celular POCO X6 Pro', N'Celulares', 1299.00, 12, N'Xiaomi', N'Celular de alto rendimiento con muy buena relación precio y potencia.'),
        (N'Celular Galaxy A55', N'Celulares', 1499.00, 10, N'Samsung', N'Celular de gama media con pantalla Super AMOLED y buena batería.'),
        (N'Gamepad Movil Bluetooth', N'Celulares', 149.90, 20, N'GameSir', N'Control con soporte telescópico para jugar en el celular.'),
        (N'Enfriador para Celular', N'Celulares', 89.90, 25, N'Black Shark', N'Enfriador termoeléctrico que evita el sobrecalentamiento al jugar.')
) AS v (Nombre, Categoria, Precio, Stock, Marca, Descripcion)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Productos p WHERE p.Nombre = v.Nombre);
GO

/* Ficha técnica de todos los productos (solo agrega los datos que falten) */
INSERT INTO dbo.ProductoAtributos (ProductoId, Nombre, Valor)
SELECT p.Id, a.Nombre, a.Valor
FROM (VALUES
        (N'Mouse Gamer RGB', N'DPI', N'12000'),
        (N'Mouse Gamer RGB', N'Conexión', N'Inalámbrico'),
        (N'Mouse Gamer RGB', N'Iluminación RGB', N'Sí'),
        (N'Teclado Mecanico TKL', N'Tipo de switch', N'Rojo'),
        (N'Teclado Mecanico TKL', N'Formato', N'TKL'),
        (N'Teclado Mecanico TKL', N'Iluminación RGB', N'Sí'),
        (N'Silla Gamer Reclinable', N'Reclinación', N'180°'),
        (N'Silla Gamer Reclinable', N'Material', N'Cuero sintético'),
        (N'Audifonos 7.1 Surround', N'Sonido', N'Surround 7.1'),
        (N'Audifonos 7.1 Surround', N'Conexión', N'USB'),
        (N'Audifonos 7.1 Surround', N'Iluminación RGB', N'No'),
        (N'Tarjeta de Video RTX 4060', N'Memoria', N'8GB'),
        (N'Tarjeta de Video RTX 4060', N'Tipo de memoria', N'GDDR6'),
        (N'Tarjeta de Video RTX 4060', N'Interfaz', N'PCIe 4.0'),
        (N'Memoria RAM 16GB DDR4', N'Capacidad', N'16GB'),
        (N'Memoria RAM 16GB DDR4', N'Frecuencia', N'3200MHz'),
        (N'Memoria RAM 16GB DDR4', N'Tipo', N'DDR4'),
        (N'Mousepad XL', N'Tamaño', N'XL'),
        (N'Mousepad XL', N'Iluminación RGB', N'No'),
        (N'Trigger Movil L1 R1', N'Compatibilidad', N'Android / iOS'),
        (N'Trigger Movil L1 R1', N'Botones', N'L1 / R1'),
        (N'Mouse Gamer Inalambrico Ligero', N'DPI', N'20000'),
        (N'Mouse Gamer Inalambrico Ligero', N'Conexión', N'Inalámbrico'),
        (N'Mouse Gamer Inalambrico Ligero', N'Iluminación RGB', N'No'),
        (N'Mouse Gamer Economico', N'DPI', N'8000'),
        (N'Mouse Gamer Economico', N'Conexión', N'Cableado'),
        (N'Mouse Gamer Economico', N'Iluminación RGB', N'Sí'),
        (N'Teclado Mecanico Full Size', N'Tipo de switch', N'Azul'),
        (N'Teclado Mecanico Full Size', N'Formato', N'Full size'),
        (N'Teclado Mecanico Full Size', N'Iluminación RGB', N'Sí'),
        (N'Teclado Inalambrico Mecanico', N'Tipo de switch', N'Marrón'),
        (N'Teclado Inalambrico Mecanico', N'Formato', N'TKL'),
        (N'Teclado Inalambrico Mecanico', N'Conexión', N'Bluetooth'),
        (N'Teclado Inalambrico Mecanico', N'Iluminación RGB', N'No'),
        (N'Audifonos Inalambricos Pro', N'Sonido', N'Estéreo'),
        (N'Audifonos Inalambricos Pro', N'Conexión', N'Inalámbrico'),
        (N'Audifonos Inalambricos Pro', N'Iluminación RGB', N'No'),
        (N'Headset Gamer USB', N'Sonido', N'Surround 7.1'),
        (N'Headset Gamer USB', N'Conexión', N'USB'),
        (N'Headset Gamer USB', N'Iluminación RGB', N'Sí'),
        (N'Microfono USB para Streaming', N'Tipo', N'Condensador'),
        (N'Microfono USB para Streaming', N'Conexión', N'USB'),
        (N'Webcam Full HD 1080p', N'Resolución', N'1080p'),
        (N'Webcam Full HD 1080p', N'Conexión', N'USB'),
        (N'Mousepad RGB Extendido', N'Tamaño', N'XL'),
        (N'Mousepad RGB Extendido', N'Iluminación RGB', N'Sí'),
        (N'Control Inalambrico para PC', N'Conexión', N'Inalámbrico'),
        (N'Control Inalambrico para PC', N'Compatibilidad', N'PC / Xbox'),
        (N'Tarjeta de Video RX 7600', N'Memoria', N'8GB'),
        (N'Tarjeta de Video RX 7600', N'Tipo de memoria', N'GDDR6'),
        (N'Tarjeta de Video RX 7600', N'Interfaz', N'PCIe 4.0'),
        (N'Tarjeta de Video RTX 4070 Super', N'Memoria', N'12GB'),
        (N'Tarjeta de Video RTX 4070 Super', N'Tipo de memoria', N'GDDR6X'),
        (N'Tarjeta de Video RTX 4070 Super', N'Interfaz', N'PCIe 4.0'),
        (N'Memoria RAM 32GB DDR5', N'Capacidad', N'32GB'),
        (N'Memoria RAM 32GB DDR5', N'Frecuencia', N'6000MHz'),
        (N'Memoria RAM 32GB DDR5', N'Tipo', N'DDR5'),
        (N'Memoria RAM 8GB DDR4', N'Capacidad', N'8GB'),
        (N'Memoria RAM 8GB DDR4', N'Frecuencia', N'3200MHz'),
        (N'Memoria RAM 8GB DDR4', N'Tipo', N'DDR4'),
        (N'Procesador Ryzen 5 5600', N'Socket', N'AM4'),
        (N'Procesador Ryzen 5 5600', N'Núcleos', N'6'),
        (N'Procesador Ryzen 5 5600', N'Frecuencia', N'3.5GHz'),
        (N'Procesador Ryzen 7 7700', N'Socket', N'AM5'),
        (N'Procesador Ryzen 7 7700', N'Núcleos', N'8'),
        (N'Procesador Ryzen 7 7700', N'Frecuencia', N'3.8GHz'),
        (N'Procesador Core i5-13400F', N'Socket', N'LGA1700'),
        (N'Procesador Core i5-13400F', N'Núcleos', N'10'),
        (N'Procesador Core i5-13400F', N'Frecuencia', N'2.5GHz'),
        (N'Placa Madre B550', N'Socket', N'AM4'),
        (N'Placa Madre B550', N'Formato', N'ATX'),
        (N'Placa Madre B550', N'Tipo', N'DDR4'),
        (N'Placa Madre B650', N'Socket', N'AM5'),
        (N'Placa Madre B650', N'Formato', N'ATX'),
        (N'Placa Madre B650', N'Tipo', N'DDR5'),
        (N'Placa Madre B760', N'Socket', N'LGA1700'),
        (N'Placa Madre B760', N'Formato', N'Micro-ATX'),
        (N'Placa Madre B760', N'Tipo', N'DDR4'),
        (N'SSD NVMe 1TB', N'Capacidad', N'1TB'),
        (N'SSD NVMe 1TB', N'Interfaz', N'NVMe PCIe 4.0'),
        (N'SSD SATA 480GB', N'Capacidad', N'480GB'),
        (N'SSD SATA 480GB', N'Interfaz', N'SATA'),
        (N'Fuente de Poder 650W', N'Potencia', N'650W'),
        (N'Fuente de Poder 650W', N'Certificación', N'80 Plus Bronze'),
        (N'Fuente de Poder 750W Gold', N'Potencia', N'750W'),
        (N'Fuente de Poder 750W Gold', N'Certificación', N'80 Plus Gold'),
        (N'Gabinete ATX Vidrio Templado', N'Formato', N'ATX'),
        (N'Gabinete ATX Vidrio Templado', N'Iluminación RGB', N'Sí'),
        (N'Refrigeracion Liquida 240mm', N'Tipo', N'Líquida'),
        (N'Refrigeracion Liquida 240mm', N'Tamaño', N'240mm'),
        (N'Refrigeracion Liquida 240mm', N'Iluminación RGB', N'Sí'),
        (N'Laptop Gamer TUF F15', N'Procesador', N'Core i5'),
        (N'Laptop Gamer TUF F15', N'Memoria RAM', N'16GB'),
        (N'Laptop Gamer TUF F15', N'Pantalla', N'15.6 pulgadas'),
        (N'Laptop Gamer TUF F15', N'Tarjeta gráfica', N'RTX 4050'),
        (N'Laptop Gamer Legion 5', N'Procesador', N'Ryzen 7'),
        (N'Laptop Gamer Legion 5', N'Memoria RAM', N'16GB'),
        (N'Laptop Gamer Legion 5', N'Pantalla', N'15.6 pulgadas'),
        (N'Laptop Gamer Legion 5', N'Tarjeta gráfica', N'RTX 4060'),
        (N'Laptop Gamer Victus 16', N'Procesador', N'Ryzen 5'),
        (N'Laptop Gamer Victus 16', N'Memoria RAM', N'16GB'),
        (N'Laptop Gamer Victus 16', N'Pantalla', N'16.1 pulgadas'),
        (N'Laptop Gamer Victus 16', N'Tarjeta gráfica', N'RTX 3050'),
        (N'Laptop Gamer Nitro 5', N'Procesador', N'Core i5'),
        (N'Laptop Gamer Nitro 5', N'Memoria RAM', N'8GB'),
        (N'Laptop Gamer Nitro 5', N'Pantalla', N'15.6 pulgadas'),
        (N'Laptop Gamer Nitro 5', N'Tarjeta gráfica', N'RTX 3050'),
        (N'Laptop Gamer Thin GF63', N'Procesador', N'Core i5'),
        (N'Laptop Gamer Thin GF63', N'Memoria RAM', N'8GB'),
        (N'Laptop Gamer Thin GF63', N'Pantalla', N'15.6 pulgadas'),
        (N'Laptop Gamer Thin GF63', N'Tarjeta gráfica', N'GTX 1650'),
        (N'Monitor 24 pulgadas 144Hz', N'Tamaño', N'24 pulgadas'),
        (N'Monitor 24 pulgadas 144Hz', N'Frecuencia', N'144Hz'),
        (N'Monitor 24 pulgadas 144Hz', N'Panel', N'IPS'),
        (N'Monitor 24 pulgadas 144Hz', N'Resolución', N'Full HD'),
        (N'Monitor 27 pulgadas 165Hz', N'Tamaño', N'27 pulgadas'),
        (N'Monitor 27 pulgadas 165Hz', N'Frecuencia', N'165Hz'),
        (N'Monitor 27 pulgadas 165Hz', N'Panel', N'IPS'),
        (N'Monitor 27 pulgadas 165Hz', N'Resolución', N'QHD'),
        (N'Monitor Curvo 32 pulgadas', N'Tamaño', N'32 pulgadas'),
        (N'Monitor Curvo 32 pulgadas', N'Frecuencia', N'165Hz'),
        (N'Monitor Curvo 32 pulgadas', N'Panel', N'VA'),
        (N'Monitor Curvo 32 pulgadas', N'Resolución', N'QHD'),
        (N'Monitor 24 pulgadas 240Hz', N'Tamaño', N'24 pulgadas'),
        (N'Monitor 24 pulgadas 240Hz', N'Frecuencia', N'240Hz'),
        (N'Monitor 24 pulgadas 240Hz', N'Panel', N'IPS'),
        (N'Monitor 24 pulgadas 240Hz', N'Resolución', N'Full HD'),
        (N'Silla Gamer con Soporte Lumbar', N'Reclinación', N'165°'),
        (N'Silla Gamer con Soporte Lumbar', N'Material', N'Cuero sintético'),
        (N'Silla Ergonomica de Malla', N'Reclinación', N'135°'),
        (N'Silla Ergonomica de Malla', N'Material', N'Malla'),
        (N'Silla Gamer Economica', N'Reclinación', N'150°'),
        (N'Silla Gamer Economica', N'Material', N'Tela'),
        (N'Celular Gamer Black Shark 5 Pro', N'RAM', N'16GB'),
        (N'Celular Gamer Black Shark 5 Pro', N'Almacenamiento', N'256GB'),
        (N'Celular Gamer Black Shark 5 Pro', N'Pantalla', N'AMOLED 144Hz'),
        (N'Celular RedMagic 9 Pro', N'RAM', N'16GB'),
        (N'Celular RedMagic 9 Pro', N'Almacenamiento', N'512GB'),
        (N'Celular RedMagic 9 Pro', N'Pantalla', N'AMOLED 120Hz'),
        (N'Celular POCO X6 Pro', N'RAM', N'8GB'),
        (N'Celular POCO X6 Pro', N'Almacenamiento', N'256GB'),
        (N'Celular POCO X6 Pro', N'Pantalla', N'AMOLED 120Hz'),
        (N'Celular Galaxy A55', N'RAM', N'8GB'),
        (N'Celular Galaxy A55', N'Almacenamiento', N'256GB'),
        (N'Celular Galaxy A55', N'Pantalla', N'Super AMOLED 120Hz'),
        (N'Gamepad Movil Bluetooth', N'Conexión', N'Bluetooth'),
        (N'Gamepad Movil Bluetooth', N'Compatibilidad', N'Android / iOS'),
        (N'Enfriador para Celular', N'Tipo', N'Termoeléctrico'),
        (N'Enfriador para Celular', N'Compatibilidad', N'Universal')
) AS a (Producto, Nombre, Valor)
INNER JOIN dbo.Productos p ON p.Nombre = a.Producto
WHERE NOT EXISTS (SELECT 1 FROM dbo.ProductoAtributos x WHERE x.ProductoId = p.Id AND x.Nombre = a.Nombre);
GO

/* ---------------------------------------------------------------------
   (OPCIONAL) Reiniciar todo: descomenta SOLO si quieres borrar los datos
   y volver a empezar. Después vuelve a ejecutar el script completo.
   ---------------------------------------------------------------------
-- USE GameGear;
-- DROP TABLE IF EXISTS dbo.Calificaciones;
-- DROP TABLE IF EXISTS dbo.ProductoAtributos;
-- DROP TABLE IF EXISTS dbo.DetallePedido;
-- DROP TABLE IF EXISTS dbo.Pedidos;
-- DROP TABLE IF EXISTS dbo.Productos;
-- DROP TABLE IF EXISTS dbo.Usuarios;
*/
