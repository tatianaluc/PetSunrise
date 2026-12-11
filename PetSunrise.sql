-- ============================================================
--  PetSunrise · BASE DE DATOS DEL PROYECTO FINAL (Pet Sunrise - Tienda Animal)
--
--  Tablas (11):
--    Categorias, Clientes, Mascotas, Proveedores, Productos, Empleados,
--    Ventas (MAESTRO) + DetalleVentas (DETALLE),
--    Compras (MAESTRO) + DetalleCompras (DETALLE)
--
--  Las columnas son las del diagrama. Las que salen "duplicadas" (nombreCliente,
--  dniCliente, categoria, nombreProducto, marca, totalLinea, importes...) sirven para
--  enseñar datos en la pantalla: pueden quedarse en NULL y no hace falta rellenarlas.
--
--  SIN IDENTITY: los id los pone la aplicación (en el DataSet).
--  FOREIGN KEY: solo los básicos, sin ON UPDATE. ON DELETE CASCADE únicamente en
--  Mascotas, DetalleVentas y DetalleCompras; en los demás, no se puede borrar un
--  registro que tenga otros colgando de él (mejor desactivarlo).
--  Al arrastrar las tablas al DataSet, Visual Studio crea las relaciones solo.
--  Tabla de reglas de borrado del DataSet al final del archivo.
--
--  Cómo crearla: Proyecto > Agregar nuevo elemento > Base de datos basada en servicios
--  > nombre PetSunrise.mdf. Luego: Explorador de servidores > clic dcho. en
--  PetSunrise.mdf > Nueva consulta > pegar todo > Ejecutar (Ctrl+Shift+E).
--
--  OJO: borra las 11 tablas si ya existen y las vuelve a crear.
--  Al cerrar la pestaña de la consulta, responde NO a guardar.
-- ============================================================

-- 1) Borramos las tablas si ya existen (así se puede ejecutar varias veces)
IF OBJECT_ID(N'dbo.DetalleVentas',  N'U') IS NOT NULL DROP TABLE dbo.DetalleVentas;
IF OBJECT_ID(N'dbo.DetalleCompras', N'U') IS NOT NULL DROP TABLE dbo.DetalleCompras;
IF OBJECT_ID(N'dbo.Ventas',         N'U') IS NOT NULL DROP TABLE dbo.Ventas;
IF OBJECT_ID(N'dbo.Compras',        N'U') IS NOT NULL DROP TABLE dbo.Compras;
IF OBJECT_ID(N'dbo.Mascotas',       N'U') IS NOT NULL DROP TABLE dbo.Mascotas;
IF OBJECT_ID(N'dbo.Productos',      N'U') IS NOT NULL DROP TABLE dbo.Productos;
IF OBJECT_ID(N'dbo.Clientes',       N'U') IS NOT NULL DROP TABLE dbo.Clientes;
IF OBJECT_ID(N'dbo.Proveedores',    N'U') IS NOT NULL DROP TABLE dbo.Proveedores;
IF OBJECT_ID(N'dbo.Empleados',      N'U') IS NOT NULL DROP TABLE dbo.Empleados;
IF OBJECT_ID(N'dbo.Categorias',     N'U') IS NOT NULL DROP TABLE dbo.Categorias;

-- 2) Categorias (tipo de animal)
CREATE TABLE dbo.Categorias
(
    idCategoria   INT           NOT NULL PRIMARY KEY,
    nombre        NVARCHAR(30)  NOT NULL,
    notas         NVARCHAR(150) NULL,
    activa        BIT           NOT NULL,
    numProductos  INT           NULL,       -- solo para mostrar
    imagen        NVARCHAR(260) NULL
);

-- 3) Clientes
CREATE TABLE dbo.Clientes
(
    idCliente           INT           NOT NULL PRIMARY KEY,
    nombre              NVARCHAR(60)  NOT NULL,
    dni                 NVARCHAR(9)   NOT NULL UNIQUE,
    telefono            NVARCHAR(15)  NOT NULL,
    email               NVARCHAR(60)  NULL,
    direccion           NVARCHAR(80)  NULL,
    provincia           NVARCHAR(30)  NULL,
    cp                  NVARCHAR(5)   NULL,
    metodoPagoHabitual  NVARCHAR(20)  NOT NULL
        CHECK (metodoPagoHabitual IN (N'Tarjeta', N'Efectivo', N'Bizum', N'Transferencia')),
    fechaAlta           DATE          NULL,
    notas               NVARCHAR(200) NULL
);

-- 4) Mascotas (no tiene pantalla propia: se ve y se edita dentro de Clientes)
CREATE TABLE dbo.Mascotas
(
    idMascota    INT           NOT NULL PRIMARY KEY,
    idCliente    INT           NOT NULL                    -- dueño (-> Clientes)
        CONSTRAINT FK_Mascotas_Clientes REFERENCES dbo.Clientes(idCliente) ON DELETE CASCADE,
    idCategoria  INT           NOT NULL                    -- tipo de animal (-> Categorias)
        CONSTRAINT FK_Mascotas_Categorias REFERENCES dbo.Categorias(idCategoria),
    nombre       NVARCHAR(40)  NOT NULL,
    categoria    NVARCHAR(30)  NULL,                       -- solo para mostrar
    raza         NVARCHAR(40)  NULL,
    genero       NVARCHAR(10)  NULL CHECK (genero IN (N'Macho', N'Hembra')),
    edad         INT           NULL CHECK (edad >= 0),     -- años
    pesoKg       DECIMAL(6,2)  NULL CHECK (pesoKg >= 0),
    notas        NVARCHAR(200) NULL,
    imagen       NVARCHAR(260) NULL
);

-- 5) Proveedores
CREATE TABLE dbo.Proveedores
(
    idProveedor     INT           NOT NULL PRIMARY KEY,
    cif             NVARCHAR(9)   NULL,
    nombre          NVARCHAR(60)  NOT NULL,
    tlf             NVARCHAR(15)  NULL,
    email           NVARCHAR(60)  NULL,
    direccion       NVARCHAR(80)  NULL,
    provincia       NVARCHAR(30)  NULL,
    cp              NVARCHAR(5)   NULL,
    categoria       NVARCHAR(60)  NULL,                    -- tipos de animal que suministra
    productos       NVARCHAR(100) NULL,                    -- resumen de lo que suministra
    personaContacto NVARCHAR(50)  NULL,
    plazoEntrega    INT           NULL CHECK (plazoEntrega >= 0),   -- días
    estado          NVARCHAR(10)  NOT NULL CHECK (estado IN (N'Activo', N'Inactivo')),
    notas           NVARCHAR(200) NULL,
    logo            NVARCHAR(260) NULL
);

-- 6) Empleados (usuario y contraseña en texto normal, es un prototipo)
CREATE TABLE dbo.Empleados
(
    idEmpleado    INT           NOT NULL PRIMARY KEY,
    nombre        NVARCHAR(60)  NOT NULL,
    usuario       NVARCHAR(20)  NOT NULL UNIQUE,
    pass          NVARCHAR(30)  NOT NULL,
    rol           NVARCHAR(15)  NOT NULL
        CHECK (rol IN (N'Administrador', N'Vendedor', N'Almacén')),
    direccion     NVARCHAR(80)  NULL,
    tipoContrato  NVARCHAR(15)  NULL
        CHECK (tipoContrato IN (N'Indefinido', N'Temporal', N'Prácticas')),
    salario       DECIMAL(8,2)  NULL CHECK (salario >= 0),
    puesto        NVARCHAR(40)  NULL,
    dpto          NVARCHAR(30)  NULL,
    email         NVARCHAR(60)  NULL,
    dni           NVARCHAR(9)   NULL,
    tlf           NVARCHAR(15)  NULL,
    provincia     NVARCHAR(30)  NULL,
    cp            NVARCHAR(5)   NULL,
    fechaAlta     DATE          NULL,
    activo        BIT           NOT NULL,
    imagen        NVARCHAR(260) NULL
);

-- 7) Productos
--    idProveedor puede quedar vacío (NULL): si un proveedor se desactiva o se borra,
--    el producto sigue existiendo y se le asigna otro proveedor.
CREATE TABLE dbo.Productos
(
    idProducto       INT           NOT NULL PRIMARY KEY,
    idCategoria      INT           NOT NULL                -- tipo de animal (-> Categorias)
        CONSTRAINT FK_Productos_Categorias REFERENCES dbo.Categorias(idCategoria),
    idProveedor      INT           NULL                    -- proveedor (-> Proveedores)
        CONSTRAINT FK_Productos_Proveedores REFERENCES dbo.Proveedores(idProveedor),
    nombre           NVARCHAR(60)  NOT NULL,
    codigo           NVARCHAR(12)  NOT NULL UNIQUE,
    marca            NVARCHAR(40)  NULL,
    descripcion      NVARCHAR(300) NULL,
    precio           DECIMAL(8,2)  NOT NULL CHECK (precio >= 0),
    stock            INT           NOT NULL CHECK (stock >= 0),
    stockMin         INT           NOT NULL CHECK (stockMin >= 0),
    fechaAlta        DATE          NULL,
    imagen           NVARCHAR(260) NULL,
    pesoKg           DECIMAL(6,2)  NULL CHECK (pesoKg >= 0),
    descuento        INT           NULL CHECK (descuento BETWEEN 0 AND 100),
    destacado        BIT           NOT NULL,
    ubicacionAlmacen NVARCHAR(30)  NULL,
    estado           NVARCHAR(10)  NOT NULL CHECK (estado IN (N'Activo', N'Inactivo')),
    categoria        NVARCHAR(30)  NULL,                   -- solo para mostrar
    proveedor        NVARCHAR(60)  NULL                    -- solo para mostrar
);

-- 8) MAESTRO: Ventas (una venta / factura)
--    idEmpleado puede quedar vacío: si el empleado se va, la venta se conserva.
--    direccionVenta y el precio de cada línea se guardan aparte, así se pueden cambiar
--    en la venta sin tocar la dirección del cliente ni el precio del producto.
CREATE TABLE dbo.Ventas
(
    idVenta         INT           NOT NULL PRIMARY KEY,
    idCliente       INT           NOT NULL                 -- cliente (-> Clientes)
        CONSTRAINT FK_Ventas_Clientes REFERENCES dbo.Clientes(idCliente),
    idEmpleado      INT           NULL                     -- vendedor (-> Empleados)
        CONSTRAINT FK_Ventas_Empleados REFERENCES dbo.Empleados(idEmpleado),
    numFactura      NVARCHAR(15)  NULL,
    fechaVenta      DATE          NOT NULL,
    metodoPago      NVARCHAR(20)  NOT NULL
        CHECK (metodoPago IN (N'Tarjeta', N'Efectivo', N'Bizum', N'Transferencia')),
    descuento       INT           NOT NULL CHECK (descuento BETWEEN 0 AND 100),   -- en %
    tax             INT           NOT NULL CHECK (tax BETWEEN 0 AND 100),         -- impuestos en %
    notas           NVARCHAR(200) NULL,
    importeBase     DECIMAL(10,2) NULL,                    -- total sin impuestos (se calcula)
    importeTotal    DECIMAL(10,2) NULL,                    -- total con impuestos (se calcula)
    nombreCliente   NVARCHAR(60)  NULL,                    -- solo para mostrar
    direccionVenta  NVARCHAR(80)  NULL,
    dniCliente      NVARCHAR(9)   NULL,                    -- solo para mostrar
    estado          NVARCHAR(10)  NOT NULL CHECK (estado IN (N'Pagada', N'Pendiente', N'Anulada'))
);

-- 9) DETALLE: DetalleVentas (una fila por producto de la venta)
CREATE TABLE dbo.DetalleVentas
(
    idDetalleVenta  INT           NOT NULL PRIMARY KEY,
    idVenta         INT           NOT NULL                 -- venta (-> Ventas)
        CONSTRAINT FK_DetalleVentas_Ventas REFERENCES dbo.Ventas(idVenta) ON DELETE CASCADE,
    idProducto      INT           NOT NULL                 -- producto (-> Productos)
        CONSTRAINT FK_DetalleVentas_Productos REFERENCES dbo.Productos(idProducto),
    cantidad        INT           NOT NULL CHECK (cantidad > 0),
    precioUnitario  DECIMAL(8,2)  NOT NULL CHECK (precioUnitario >= 0),
    totalLinea      DECIMAL(10,2) NULL,                    -- cantidad x precio (se calcula)
    categoria       NVARCHAR(30)  NULL,                    -- solo para mostrar
    nombreProducto  NVARCHAR(60)  NULL,                    -- solo para mostrar
    imagenProducto  NVARCHAR(260) NULL,                    -- solo para mostrar
    marca           NVARCHAR(40)  NULL                     -- solo para mostrar
);

-- 10) MAESTRO: Compras (un pedido a un proveedor)
CREATE TABLE dbo.Compras
(
    idCompra          INT           NOT NULL PRIMARY KEY,
    idProveedor       INT           NOT NULL               -- proveedor (-> Proveedores)
        CONSTRAINT FK_Compras_Proveedores REFERENCES dbo.Proveedores(idProveedor),
    idEmpleado        INT           NULL                   -- empleado de almacén (-> Empleados)
        CONSTRAINT FK_Compras_Empleados REFERENCES dbo.Empleados(idEmpleado),
    fechaCompra       DATE          NOT NULL,
    estado            NVARCHAR(10)  NOT NULL CHECK (estado IN (N'Pendiente', N'Recibida', N'Cancelada')),
    fechaEntrega      DATE          NULL,
    notas             NVARCHAR(200) NULL,
    nombreProveedor   NVARCHAR(60)  NULL,                  -- solo para mostrar
    metodoPago        NVARCHAR(20)  NOT NULL
        CHECK (metodoPago IN (N'Tarjeta', N'Efectivo', N'Bizum', N'Transferencia')),
    descuento         INT           NOT NULL CHECK (descuento BETWEEN 0 AND 100),
    tax               INT           NOT NULL CHECK (tax BETWEEN 0 AND 100),
    importeBase       DECIMAL(10,2) NULL,                  -- se calcula
    importeTotal      DECIMAL(10,2) NULL,                  -- se calcula
    numPedido         NVARCHAR(15)  NULL,
    direccionEntrega  NVARCHAR(80)  NULL
);

-- 11) DETALLE: DetalleCompras (una fila por producto de la compra)
CREATE TABLE dbo.DetalleCompras
(
    idDetalleCompra  INT           NOT NULL PRIMARY KEY,
    idCompra         INT           NOT NULL                -- compra (-> Compras)
        CONSTRAINT FK_DetalleCompras_Compras REFERENCES dbo.Compras(idCompra) ON DELETE CASCADE,
    idProducto       INT           NOT NULL                -- producto (-> Productos)
        CONSTRAINT FK_DetalleCompras_Productos REFERENCES dbo.Productos(idProducto),
    cantidad         INT           NOT NULL CHECK (cantidad > 0),
    precioUnitario   DECIMAL(8,2)  NOT NULL CHECK (precioUnitario >= 0),   -- precio de compra
    categoria        NVARCHAR(30)  NULL,                   -- solo para mostrar
    totalLinea       DECIMAL(10,2) NULL,                   -- se calcula
    nombreProducto   NVARCHAR(60)  NULL,                   -- solo para mostrar
    imagenProducto   NVARCHAR(260) NULL,                   -- solo para mostrar
    marca            NVARCHAR(40)  NULL                    -- solo para mostrar
);

-- 12) Categorías (por tipo de animal)
INSERT INTO dbo.Categorias
    (idCategoria, nombre, notas, activa, numProductos, imagen)
VALUES
    (1, N'Perros', N'Alimentación, juguetes, paseo y descanso para perros', 1, 10, NULL),
    (2, N'Gatos', N'Alimentación, arena, rascadores y juguetes para gatos', 1, 10, NULL),
    (3, N'Peces', N'Acuarios, filtros, alimento y decoración para peces', 1, 8, NULL),
    (4, N'Aves', N'Jaulas, semillas y accesorios para aves', 1, 8, NULL),
    (5, N'Roedores', N'Jaulas, heno y accesorios para roedores y conejos', 1, 7, NULL),
    (6, N'Reptiles', N'Terrarios, iluminación y sustratos para reptiles y tortugas', 1, 7, NULL);

-- 13) Proveedores (el último está inactivo y sin productos, para probar el filtro)
INSERT INTO dbo.Proveedores
    (idProveedor, cif, nombre, tlf, email, direccion, provincia, cp, categoria, productos, personaContacto, plazoEntrega, estado, notas, logo)
VALUES
    (1, N'B49000011', N'Nutrición Animal Ibérica', N'980 100 101', N'pedidos@nutricion.example', N'Pol. Ind. La Hiniesta, nave 4', N'Zamora', N'49022', N'Perros, Gatos, Roedores', N'Piensos, comida húmeda y snacks', N'Laura Méndez', 3, N'Activo', N'Entrega semanal', NULL),
    (2, N'B47000022', N'Distribuciones Mascotas del Norte', N'983 200 202', N'compras@mascotasnorte.example', N'C/ Industria 15', N'Valladolid', N'47012', N'Perros, Gatos, Aves, Roedores', N'Accesorios, camas, jaulas y juguetes', N'Raúl Ortiz', 5, N'Activo', NULL, NULL),
    (3, N'B37000033', N'AquaPet Distribución', N'923 300 303', N'info@aquapet.example', N'Av. del Mar 7', N'Salamanca', N'37008', N'Peces, Reptiles', N'Acuarios, filtros y alimento', N'Pilar Duque', 4, N'Activo', N'Pedido mínimo 100 €', NULL),
    (4, N'B24000044', N'Granja y Hogar Castilla', N'987 400 404', N'ventas@granjacastilla.example', N'Ctra. de Madrid km 3', N'León', N'24009', N'Aves, Roedores', N'Semillas, heno y viruta', N'Tomás Barrio', 2, N'Activo', NULL, NULL),
    (5, N'B28000055', N'Reptilandia Suministros', N'910 500 505', N'hola@reptilandia.example', N'C/ Selva 22', N'Madrid', N'28045', N'Reptiles', N'Terrarios, lámparas y sustratos', N'Ana Cuesta', 6, N'Activo', N'Envío a tienda', NULL),
    (6, N'B49000066', N'Mascotas y Más', N'980 600 606', N'contacto@mascotasymas.example', N'C/ Prado 3', N'Zamora', N'49001', N'Perros', N'Proveedor antiguo', N'Sin contacto', 7, N'Inactivo', N'Ya no se les compra', NULL);

-- 14) Empleados de ejemplo (usuario / contraseña: admin / admin123, vendedor1 / vendedor123, almacen1 / almacen123...)
INSERT INTO dbo.Empleados
    (idEmpleado, nombre, usuario, pass, rol, direccion, tipoContrato, salario, puesto, dpto, email, dni, tlf, provincia, cp, fechaAlta, activo, imagen)
VALUES
    (1, N'Marta Rivas Cano', N'admin', N'admin123', N'Administrador', N'C/ Santa Clara 12', N'Indefinido', 2100, N'Gerente', N'Administración', N'marta.rivas@petsunrise.example', N'10000001A', N'611 000 001', N'Zamora', N'49001', N'2024-01-08', 1, NULL),
    (2, N'Pablo Herrero Gil', N'vendedor1', N'vendedor123', N'Vendedor', N'C/ Ramos Carrión 5', N'Indefinido', 1350, N'Dependiente', N'Ventas', N'pablo.herrero@petsunrise.example', N'10000002B', N'611 000 002', N'Zamora', N'49002', N'2024-03-04', 1, NULL),
    (3, N'Nuria Sanz Lobo', N'vendedor2', N'vendedor123', N'Vendedor', N'Av. Requejo 31', N'Temporal', 1250, N'Dependiente', N'Ventas', N'nuria.sanz@petsunrise.example', N'10000003C', N'611 000 003', N'Zamora', N'49012', N'2025-06-16', 1, NULL),
    (4, N'Iván Prieto Mena', N'almacen1', N'almacen123', N'Almacén', N'C/ Puentica 9', N'Indefinido', 1300, N'Mozo de almacén', N'Almacén', N'ivan.prieto@petsunrise.example', N'10000004D', N'611 000 004', N'Zamora', N'49005', N'2024-09-02', 1, NULL),
    (5, N'Rosa Calleja Vega', N'almacen2', N'almacen123', N'Almacén', N'C/ Alfonso IX 18', N'Indefinido', 1550, N'Responsable de almacén', N'Almacén', N'rosa.calleja@petsunrise.example', N'10000005E', N'611 000 005', N'Zamora', N'49007', N'2024-02-12', 1, NULL),
    (6, N'Diego Alonso Ruiz', N'almacen3', N'almacen123', N'Almacén', N'C/ Benavente 2', N'Prácticas', 900, N'Mozo de almacén', N'Almacén', N'diego.alonso@petsunrise.example', N'10000006F', N'611 000 006', N'Zamora', N'49015', N'2026-02-02', 1, NULL);

-- 15) Clientes (datos inventados; los DNI son de ejemplo)
INSERT INTO dbo.Clientes
    (idCliente, nombre, dni, telefono, email, direccion, provincia, cp, metodoPagoHabitual, fechaAlta, notas)
VALUES
    (1, N'Javier Molina Ferrer', N'70717355Z', N'681 977 899', N'javier.molina.ferrer@correo.example', N'C/ Mayor 12', N'Zamora', N'49001', N'Tarjeta', N'2025-01-01', NULL),
    (2, N'Lucía Navarro Gil', N'72498494X', N'667 620 975', N'lucia.navarro.gil@correo.example', N'C/ Santa Clara 40', N'Zamora', N'49002', N'Tarjeta', N'2025-02-03', NULL),
    (3, N'Carlos Ibáñez Soto', N'35488219R', N'633 923 624', N'carlos.ibanez.soto@correo.example', N'Av. de Portugal 8', N'Zamora', N'49003', N'Transferencia', N'2025-03-05', N'Cliente habitual'),
    (4, N'Elena Marín Ruiz', N'73855860P', N'690 728 912', N'elena.marin.ruiz@correo.example', N'C/ San Torcuato 3', N'Valladolid', N'47001', N'Transferencia', N'2025-04-07', NULL),
    (5, N'Sergio Peña Calvo', N'34987809W', N'622 557 410', N'sergio.pena.calvo@correo.example', N'Plaza Mayor 2', N'Salamanca', N'37001', N'Efectivo', N'2025-05-09', N'Cliente habitual'),
    (6, N'Marta Domínguez Vera', N'29031420S', N'621 651 929', N'marta.dominguez.vera@correo.example', N'C/ Rúa de los Francos 14', N'Zamora', N'49004', N'Bizum', N'2025-06-11', NULL),
    (7, N'Álvaro Castillo León', N'15621083N', N'686 505 563', N'alvaro.castillo.leon@correo.example', N'Av. Cardenal Cisneros 21', N'Zamora', N'49005', N'Tarjeta', N'2025-07-13', NULL),
    (8, N'Paula Santos Mora', N'31138499H', N'689 115 951', N'paula.santos.mora@correo.example', N'C/ Amargura 6', N'León', N'24001', N'Efectivo', N'2025-08-15', NULL),
    (9, N'Daniel Ortega Pons', N'18477852C', N'617 136 294', N'daniel.ortega.pons@correo.example', N'C/ Zorrilla 17', N'Valladolid', N'47002', N'Tarjeta', N'2025-09-17', NULL),
    (10, N'Irene Vidal Rey', N'42473041E', N'686 130 896', N'irene.vidal.rey@correo.example', N'Av. Galicia 55', N'Zamora', N'49006', N'Bizum', N'2025-01-19', NULL),
    (11, N'Hugo Cabrera Luna', N'72268229K', N'651 551 705', N'hugo.cabrera.luna@correo.example', N'C/ Doctor Fleming 9', N'Salamanca', N'37002', N'Efectivo', N'2025-02-21', NULL),
    (12, N'Sara Fuentes Bravo', N'36215591K', N'676 339 755', N'sara.fuentes.bravo@correo.example', N'C/ Toro 30', N'Zamora', N'49007', N'Tarjeta', N'2025-03-23', N'Prefiere recoger en tienda');

-- 16) Mascotas de los clientes (idCategoria: 1 Perros, 2 Gatos, 3 Peces, 4 Aves, 5 Roedores, 6 Reptiles)
INSERT INTO dbo.Mascotas
    (idMascota, idCliente, idCategoria, nombre, categoria, raza, genero, edad, pesoKg, notas, imagen)
VALUES
    (1, 1, 1, N'Rocky', N'Perros', N'Labrador', N'Macho', 4, 28.5, N'Muy activo', NULL),
    (2, 1, 2, N'Misu', N'Gatos', N'Europeo', N'Hembra', 2, 4.1, NULL, NULL),
    (3, 2, 2, N'Luna', N'Gatos', N'Siamés', N'Hembra', 3, 3.8, N'Pelo corto', NULL),
    (4, 3, 4, N'Piolín', N'Aves', N'Canario', N'Macho', 1, 0.02, NULL, NULL),
    (5, 4, 1, N'Nala', N'Perros', N'Mestizo', N'Hembra', 6, 14.0, N'Alérgica al pollo', NULL),
    (6, 5, 3, N'Neptuno', N'Peces', N'Betta', N'Macho', 1, 0.01, NULL, NULL),
    (7, 6, 5, N'Copito', N'Roedores', N'Conejo enano', N'Macho', 2, 1.4, NULL, NULL),
    (8, 7, 6, N'Godzilla', N'Reptiles', N'Gecko leopardo', N'Macho', 3, 0.07, NULL, NULL),
    (9, 7, 6, N'Franklin', N'Reptiles', N'Tortuga de agua', N'Hembra', 8, 0.9, N'Necesita lámpara UVB', NULL),
    (10, 8, 2, N'Simba', N'Gatos', N'Común europeo', N'Macho', 5, 5.2, NULL, NULL),
    (11, 9, 1, N'Max', N'Perros', N'Pastor alemán', N'Macho', 7, 34.0, N'Revisión anual en marzo', NULL),
    (12, 10, 5, N'Bola', N'Roedores', N'Hámster sirio', N'Hembra', 1, 0.12, NULL, NULL),
    (13, 11, 3, N'Burbuja', N'Peces', N'Goldfish', N'Hembra', 2, 0.05, NULL, NULL),
    (14, 11, 4, N'Kiwi', N'Aves', N'Periquito', N'Macho', 2, 0.04, NULL, NULL);

-- 17) Productos (50). Los id 1, 14 y 44 tienen el stock por debajo del mínimo, y el 28 está inactivo, para probar avisos y filtros
INSERT INTO dbo.Productos
    (idProducto, idCategoria, idProveedor, nombre, codigo, marca, descripcion, precio, stock, stockMin, fechaAlta, imagen, pesoKg, descuento, destacado, ubicacionAlmacen, estado, categoria, proveedor)
VALUES
    (1, 1, 1, N'Pienso Adulto Pollo 3kg', N'PER-001', N'Purina', N'Pienso Adulto Pollo 3kg de la marca Purina. Producto pensado para perros.', 14.95, 6, 8, N'2025-09-01', N'Imagenes\PER-001.jpg', 3.20, 10, 1, N'Pasillo 1 - Estante A', N'Activo', N'Perros', N'Nutrición Animal Ibérica'),
    (2, 1, 1, N'Pienso Cachorro Mediano 4kg', N'PER-002', N'Royal Canin', N'Pienso Cachorro Mediano 4kg de la marca Royal Canin. Producto pensado para perros.', 24.90, 28, 6, N'2025-09-08', N'Imagenes\PER-002.jpg', 4.20, 0, 0, N'Pasillo 1 - Estante B', N'Activo', N'Perros', N'Nutrición Animal Ibérica'),
    (3, 1, 1, N'Snacks Dentales Pack 7', N'PER-003', N'Pedigree', N'Snacks Dentales Pack 7 de la marca Pedigree. Producto pensado para perros.', 4.50, 120, 24, N'2025-09-15', N'Imagenes\PER-003.jpg', 0.25, 0, 0, N'Pasillo 1 - Estante C', N'Activo', N'Perros', N'Nutrición Animal Ibérica'),
    (4, 1, 2, N'Pelota Classic M', N'PER-004', N'Kong', N'Pelota Classic M de la marca Kong. Producto pensado para perros.', 11.95, 35, 7, N'2025-09-22', N'Imagenes\PER-004.jpg', 0.18, 0, 0, N'Pasillo 1 - Estante A', N'Activo', N'Perros', N'Distribuciones Mascotas del Norte'),
    (5, 1, 2, N'Correa Extensible 5m', N'PER-005', N'Flexi', N'Correa Extensible 5m de la marca Flexi. Producto pensado para perros.', 17.90, 22, 4, N'2025-09-29', N'Imagenes\PER-005.jpg', 0.45, 0, 0, N'Pasillo 1 - Estante B', N'Activo', N'Perros', N'Distribuciones Mascotas del Norte'),
    (6, 1, 2, N'Arnés Acolchado Talla M', N'PER-006', N'Trixie', N'Arnés Acolchado Talla M de la marca Trixie. Producto pensado para perros.', 15.50, 18, 4, N'2025-10-06', N'Imagenes\PER-006.jpg', 0.30, 0, 0, N'Pasillo 1 - Estante C', N'Activo', N'Perros', N'Distribuciones Mascotas del Norte'),
    (7, 1, 2, N'Cama Ortopédica Grande', N'PER-007', N'Trixie', N'Cama Ortopédica Grande de la marca Trixie. Producto pensado para perros.', 39.99, 9, 2, N'2025-10-13', N'Imagenes\PER-007.jpg', 4.50, 0, 1, N'Pasillo 1 - Estante A', N'Activo', N'Perros', N'Distribuciones Mascotas del Norte'),
    (8, 1, 2, N'Champú Pelo Largo 250ml', N'PER-008', N'Beaphar', N'Champú Pelo Largo 250ml de la marca Beaphar. Producto pensado para perros.', 6.75, 45, 9, N'2025-10-20', N'Imagenes\PER-008.jpg', 0.30, 10, 0, N'Pasillo 1 - Estante B', N'Activo', N'Perros', N'Distribuciones Mascotas del Norte'),
    (9, 1, 2, N'Hueso de Cuero Natural', N'PER-009', N'Hunter', N'Hueso de Cuero Natural de la marca Hunter. Producto pensado para perros.', 3.20, 80, 16, N'2025-10-27', N'Imagenes\PER-009.jpg', 0.10, 0, 0, N'Pasillo 1 - Estante C', N'Activo', N'Perros', N'Distribuciones Mascotas del Norte'),
    (10, 1, 2, N'Comedero Antivoracidad', N'PER-010', N'Trixie', N'Comedero Antivoracidad de la marca Trixie. Producto pensado para perros.', 9.90, 30, 6, N'2025-11-03', N'Imagenes\PER-010.jpg', 0.35, 0, 0, N'Pasillo 1 - Estante A', N'Activo', N'Perros', N'Distribuciones Mascotas del Norte'),
    (11, 2, 1, N'Pienso Esterilizado 2kg', N'GAT-001', N'Royal Canin', N'Pienso Esterilizado 2kg de la marca Royal Canin. Producto pensado para gatos.', 21.50, 33, 7, N'2025-11-10', N'Imagenes\GAT-001.jpg', 2.10, 0, 0, N'Pasillo 2 - Estante A', N'Activo', N'Gatos', N'Nutrición Animal Ibérica'),
    (12, 2, 1, N'Comida Húmeda Salmón Pack 12', N'GAT-002', N'Gourmet', N'Comida Húmeda Salmón Pack 12 de la marca Gourmet. Producto pensado para gatos.', 9.60, 60, 12, N'2025-11-17', N'Imagenes\GAT-002.jpg', 1.00, 15, 0, N'Pasillo 2 - Estante B', N'Activo', N'Gatos', N'Nutrición Animal Ibérica'),
    (13, 2, 2, N'Arena Aglomerante 10L', N'GAT-003', N'Catsan', N'Arena Aglomerante 10L de la marca Catsan. Producto pensado para gatos.', 8.90, 70, 14, N'2025-11-24', N'Imagenes\GAT-003.jpg', 9.50, 0, 1, N'Pasillo 2 - Estante C', N'Activo', N'Gatos', N'Distribuciones Mascotas del Norte'),
    (14, 2, 2, N'Rascador Torre 90cm', N'GAT-004', N'Trixie', N'Rascador Torre 90cm de la marca Trixie. Producto pensado para gatos.', 44.90, 1, 2, N'2025-12-01', N'Imagenes\GAT-004.jpg', 6.80, 20, 0, N'Pasillo 2 - Estante A', N'Activo', N'Gatos', N'Distribuciones Mascotas del Norte'),
    (15, 2, 2, N'Fuente de Agua Cerámica', N'GAT-005', N'Catit', N'Fuente de Agua Cerámica de la marca Catit. Producto pensado para gatos.', 29.95, 12, 2, N'2025-12-08', N'Imagenes\GAT-005.jpg', 1.40, 10, 0, N'Pasillo 2 - Estante B', N'Activo', N'Gatos', N'Distribuciones Mascotas del Norte'),
    (16, 2, 2, N'Varita con Plumas', N'GAT-006', N'Catit', N'Varita con Plumas de la marca Catit. Producto pensado para gatos.', 3.99, 90, 18, N'2025-12-15', N'Imagenes\GAT-006.jpg', 0.05, 0, 0, N'Pasillo 2 - Estante C', N'Activo', N'Gatos', N'Distribuciones Mascotas del Norte'),
    (17, 2, 2, N'Transportín Rígido M', N'GAT-007', N'Ferplast', N'Transportín Rígido M de la marca Ferplast. Producto pensado para gatos.', 27.50, 14, 3, N'2025-12-22', N'Imagenes\GAT-007.jpg', 2.20, 0, 0, N'Pasillo 2 - Estante A', N'Activo', N'Gatos', N'Distribuciones Mascotas del Norte'),
    (18, 2, 1, N'Snacks Crema de Atún', N'GAT-008', N'Churu', N'Snacks Crema de Atún de la marca Churu. Producto pensado para gatos.', 4.80, 110, 22, N'2025-12-29', N'Imagenes\GAT-008.jpg', 0.20, 0, 0, N'Pasillo 2 - Estante B', N'Activo', N'Gatos', N'Nutrición Animal Ibérica'),
    (19, 2, 2, N'Cepillo Quitapelos', N'GAT-009', N'FURminator', N'Cepillo Quitapelos de la marca FURminator. Producto pensado para gatos.', 24.50, 16, 3, N'2026-01-05', N'Imagenes\GAT-009.jpg', 0.20, 0, 1, N'Pasillo 2 - Estante C', N'Activo', N'Gatos', N'Distribuciones Mascotas del Norte'),
    (20, 2, 2, N'Cama Iglú de Fieltro', N'GAT-010', N'Trixie', N'Cama Iglú de Fieltro de la marca Trixie. Producto pensado para gatos.', 22.00, 11, 2, N'2026-01-12', N'Imagenes\GAT-010.jpg', 0.90, 0, 0, N'Pasillo 2 - Estante A', N'Activo', N'Gatos', N'Distribuciones Mascotas del Norte'),
    (21, 3, 3, N'Escamas Tropicales 250ml', N'PEZ-001', N'Tetra', N'Escamas Tropicales 250ml de la marca Tetra. Producto pensado para peces de acuario.', 7.45, 55, 11, N'2026-01-19', N'Imagenes\PEZ-001.jpg', 0.07, 0, 0, N'Pasillo 3 - Estante A', N'Activo', N'Peces', N'AquaPet Distribución'),
    (22, 3, 2, N'Acuario Kit 60L con LED', N'PEZ-002', N'Ferplast', N'Acuario Kit 60L con LED de la marca Ferplast. Producto pensado para peces de acuario.', 89.90, 5, 2, N'2026-01-26', N'Imagenes\PEZ-002.jpg', 9.50, 10, 0, N'Pasillo 3 - Estante B', N'Activo', N'Peces', N'Distribuciones Mascotas del Norte'),
    (23, 3, 3, N'Filtro Interno 300 L/h', N'PEZ-003', N'JBL', N'Filtro Interno 300 L/h de la marca JBL. Producto pensado para peces de acuario.', 21.90, 20, 4, N'2026-02-02', N'Imagenes\PEZ-003.jpg', 0.40, 15, 0, N'Pasillo 3 - Estante C', N'Activo', N'Peces', N'AquaPet Distribución'),
    (24, 3, 3, N'Calentador 100W', N'PEZ-004', N'Eheim', N'Calentador 100W de la marca Eheim. Producto pensado para peces de acuario.', 19.50, 17, 3, N'2026-02-09', N'Imagenes\PEZ-004.jpg', 0.25, 0, 0, N'Pasillo 3 - Estante A', N'Activo', N'Peces', N'AquaPet Distribución'),
    (25, 3, 3, N'Acondicionador de Agua 500ml', N'PEZ-005', N'Tetra', N'Acondicionador de Agua 500ml de la marca Tetra. Producto pensado para peces de acuario.', 6.30, 48, 10, N'2026-02-16', N'Imagenes\PEZ-005.jpg', 0.55, 0, 1, N'Pasillo 3 - Estante B', N'Activo', N'Peces', N'AquaPet Distribución'),
    (26, 3, 2, N'Plantas Artificiales Pack 5', N'PEZ-006', N'Zolux', N'Plantas Artificiales Pack 5 de la marca Zolux. Producto pensado para peces de acuario.', 8.95, 36, 7, N'2026-02-23', N'Imagenes\PEZ-006.jpg', 0.12, 0, 0, N'Pasillo 3 - Estante C', N'Activo', N'Peces', N'Distribuciones Mascotas del Norte'),
    (27, 3, 3, N'Gránulos para Betta 20g', N'PEZ-007', N'Sera', N'Gránulos para Betta 20g de la marca Sera. Producto pensado para peces de acuario.', 5.20, 40, 8, N'2026-03-02', N'Imagenes\PEZ-007.jpg', 0.02, 20, 0, N'Pasillo 3 - Estante A', N'Activo', N'Peces', N'AquaPet Distribución'),
    (28, 3, 2, N'Grava Decorativa Negra 2kg', N'PEZ-008', N'Zolux', N'Grava Decorativa Negra 2kg de la marca Zolux. Producto pensado para peces de acuario.', 6.10, 25, 5, N'2026-03-09', N'Imagenes\PEZ-008.jpg', 2.10, 0, 0, N'Pasillo 3 - Estante B', N'Inactivo', N'Peces', N'Distribuciones Mascotas del Norte'),
    (29, 4, 2, N'Jaula Canarios 40cm', N'AVE-001', N'Ferplast', N'Jaula Canarios 40cm de la marca Ferplast. Producto pensado para aves.', 34.90, 8, 2, N'2026-03-16', N'Imagenes\AVE-001.jpg', 1.80, 10, 0, N'Pasillo 4 - Estante A', N'Activo', N'Aves', N'Distribuciones Mascotas del Norte'),
    (30, 4, 4, N'Semillas Canarios 1kg', N'AVE-002', N'Vitakraft', N'Semillas Canarios 1kg de la marca Vitakraft. Producto pensado para aves.', 5.60, 65, 13, N'2026-03-23', N'Imagenes\AVE-002.jpg', 1.05, 0, 0, N'Pasillo 4 - Estante B', N'Activo', N'Aves', N'Granja y Hogar Castilla'),
    (31, 4, 4, N'Semillas Periquitos 1kg', N'AVE-003', N'Vitakraft', N'Semillas Periquitos 1kg de la marca Vitakraft. Producto pensado para aves.', 5.60, 60, 12, N'2026-03-30', N'Imagenes\AVE-003.jpg', 1.05, 0, 1, N'Pasillo 4 - Estante C', N'Activo', N'Aves', N'Granja y Hogar Castilla'),
    (32, 4, 2, N'Columpio de Madera', N'AVE-004', N'Trixie', N'Columpio de Madera de la marca Trixie. Producto pensado para aves.', 4.50, 42, 8, N'2026-04-06', N'Imagenes\AVE-004.jpg', 0.05, 0, 0, N'Pasillo 4 - Estante A', N'Activo', N'Aves', N'Distribuciones Mascotas del Norte'),
    (33, 4, 2, N'Bebedero Automático', N'AVE-005', N'Ferplast', N'Bebedero Automático de la marca Ferplast. Producto pensado para aves.', 3.80, 50, 10, N'2026-04-13', N'Imagenes\AVE-005.jpg', 0.08, 0, 0, N'Pasillo 4 - Estante B', N'Activo', N'Aves', N'Distribuciones Mascotas del Norte'),
    (34, 4, 2, N'Comedero Colgante', N'AVE-006', N'Ferplast', N'Comedero Colgante de la marca Ferplast. Producto pensado para aves.', 2.90, 58, 12, N'2026-04-20', N'Imagenes\AVE-006.jpg', 0.05, 15, 0, N'Pasillo 4 - Estante C', N'Activo', N'Aves', N'Distribuciones Mascotas del Norte'),
    (35, 4, 4, N'Barritas de Frutas', N'AVE-007', N'Vitakraft', N'Barritas de Frutas de la marca Vitakraft. Producto pensado para aves.', 3.75, 75, 15, N'2026-04-27', N'Imagenes\AVE-007.jpg', 0.12, 0, 0, N'Pasillo 4 - Estante A', N'Activo', N'Aves', N'Granja y Hogar Castilla'),
    (36, 4, 2, N'Hueso de Sepia', N'AVE-008', N'Trixie', N'Hueso de Sepia de la marca Trixie. Producto pensado para aves.', 1.95, 100, 20, N'2026-05-04', N'Imagenes\AVE-008.jpg', 0.02, 10, 0, N'Pasillo 4 - Estante B', N'Activo', N'Aves', N'Distribuciones Mascotas del Norte'),
    (37, 5, 4, N'Heno Premium 1kg', N'ROE-001', N'Vitakraft', N'Heno Premium 1kg de la marca Vitakraft. Producto pensado para roedores y conejos.', 6.95, 38, 8, N'2026-05-11', N'Imagenes\ROE-001.jpg', 1.05, 0, 1, N'Pasillo 5 - Estante A', N'Activo', N'Roedores', N'Granja y Hogar Castilla'),
    (38, 5, 2, N'Jaula Hámster 50cm', N'ROE-002', N'Ferplast', N'Jaula Hámster 50cm de la marca Ferplast. Producto pensado para roedores y conejos.', 42.00, 6, 2, N'2026-05-18', N'Imagenes\ROE-002.jpg', 2.60, 0, 0, N'Pasillo 5 - Estante B', N'Activo', N'Roedores', N'Distribuciones Mascotas del Norte'),
    (39, 5, 2, N'Rueda Silenciosa 20cm', N'ROE-003', N'Trixie', N'Rueda Silenciosa 20cm de la marca Trixie. Producto pensado para roedores y conejos.', 9.50, 24, 5, N'2026-05-25', N'Imagenes\ROE-003.jpg', 0.35, 0, 0, N'Pasillo 5 - Estante C', N'Activo', N'Roedores', N'Distribuciones Mascotas del Norte'),
    (40, 5, 1, N'Pienso Conejos 1,5kg', N'ROE-004', N'Versele-Laga', N'Pienso Conejos 1,5kg de la marca Versele-Laga. Producto pensado para roedores y conejos.', 8.40, 31, 6, N'2026-06-01', N'Imagenes\ROE-004.jpg', 1.55, 20, 0, N'Pasillo 5 - Estante A', N'Activo', N'Roedores', N'Nutrición Animal Ibérica'),
    (41, 5, 2, N'Viruta de Madera 10L', N'ROE-005', N'Chipsi', N'Viruta de Madera 10L de la marca Chipsi. Producto pensado para roedores y conejos.', 5.95, 55, 11, N'2026-06-08', N'Imagenes\ROE-005.jpg', 0.90, 0, 0, N'Pasillo 5 - Estante B', N'Activo', N'Roedores', N'Distribuciones Mascotas del Norte'),
    (42, 5, 2, N'Casita de Madera', N'ROE-006', N'Trixie', N'Casita de Madera de la marca Trixie. Producto pensado para roedores y conejos.', 7.80, 19, 4, N'2026-06-15', N'Imagenes\ROE-006.jpg', 0.40, 0, 0, N'Pasillo 5 - Estante C', N'Activo', N'Roedores', N'Distribuciones Mascotas del Norte'),
    (43, 5, 2, N'Bebedero de Bola 250ml', N'ROE-007', N'Zolux', N'Bebedero de Bola 250ml de la marca Zolux. Producto pensado para roedores y conejos.', 3.40, 44, 9, N'2026-06-22', N'Imagenes\ROE-007.jpg', 0.12, 10, 1, N'Pasillo 5 - Estante A', N'Activo', N'Roedores', N'Distribuciones Mascotas del Norte'),
    (44, 6, 5, N'Terrario de Cristal 60cm', N'REP-001', N'Exo Terra', N'Terrario de Cristal 60cm de la marca Exo Terra. Producto pensado para reptiles y tortugas.', 79.90, 1, 2, N'2026-06-29', N'Imagenes\REP-001.jpg', 12.00, 0, 0, N'Pasillo 6 - Estante A', N'Activo', N'Reptiles', N'Reptilandia Suministros'),
    (45, 6, 5, N'Lámpara UVB 5.0', N'REP-002', N'Exo Terra', N'Lámpara UVB 5.0 de la marca Exo Terra. Producto pensado para reptiles y tortugas.', 27.90, 13, 3, N'2026-07-06', N'Imagenes\REP-002.jpg', 0.30, 15, 0, N'Pasillo 6 - Estante B', N'Activo', N'Reptiles', N'Reptilandia Suministros'),
    (46, 6, 5, N'Termómetro Digital', N'REP-003', N'Exo Terra', N'Termómetro Digital de la marca Exo Terra. Producto pensado para reptiles y tortugas.', 8.60, 21, 4, N'2026-07-13', N'Imagenes\REP-003.jpg', 0.06, 0, 0, N'Pasillo 6 - Estante C', N'Activo', N'Reptiles', N'Reptilandia Suministros'),
    (47, 6, 5, N'Sustrato de Coco 8L', N'REP-004', N'Zoo Med', N'Sustrato de Coco 8L de la marca Zoo Med. Producto pensado para reptiles y tortugas.', 9.25, 27, 5, N'2026-07-20', N'Imagenes\REP-004.jpg', 3.50, 0, 0, N'Pasillo 6 - Estante A', N'Activo', N'Reptiles', N'Reptilandia Suministros'),
    (48, 6, 3, N'Comida Tortugas Acuáticas 250ml', N'REP-005', N'Tetra', N'Comida Tortugas Acuáticas 250ml de la marca Tetra. Producto pensado para reptiles y tortugas.', 5.95, 34, 7, N'2026-07-27', N'Imagenes\REP-005.jpg', 0.10, 0, 0, N'Pasillo 6 - Estante B', N'Activo', N'Reptiles', N'AquaPet Distribución'),
    (49, 6, 5, N'Cueva Decorativa de Roca', N'REP-006', N'Exo Terra', N'Cueva Decorativa de Roca de la marca Exo Terra. Producto pensado para reptiles y tortugas.', 15.90, 10, 2, N'2026-08-03', N'Imagenes\REP-006.jpg', 1.10, 0, 1, N'Pasillo 6 - Estante C', N'Activo', N'Reptiles', N'Reptilandia Suministros'),
    (50, 6, 5, N'Calefactor Cerámico 100W', N'REP-007', N'Zoo Med', N'Calefactor Cerámico 100W de la marca Zoo Med. Producto pensado para reptiles y tortugas.', 18.75, 9, 2, N'2026-08-10', N'Imagenes\REP-007.jpg', 0.25, 10, 0, N'Pasillo 6 - Estante A', N'Activo', N'Reptiles', N'Reptilandia Suministros');

-- 18) Ventas de ejemplo
INSERT INTO dbo.Ventas
    (idVenta, idCliente, idEmpleado, numFactura, fechaVenta, metodoPago, descuento, tax, notas, importeBase, importeTotal, nombreCliente, direccionVenta, dniCliente, estado)
VALUES
    (1, 2, 2, N'F-2026-001', N'2026-01-22', N'Tarjeta', 5, 21, NULL, 46.55, 56.33, N'Lucía Navarro Gil', N'C/ Santa Clara 40', N'72498494X', N'Pagada'),
    (2, 1, 3, N'F-2026-002', N'2026-02-15', N'Transferencia', 0, 21, NULL, 119.64, 144.76, N'Javier Molina Ferrer', N'C/ Mayor 12', N'70717355Z', N'Pagada'),
    (3, 7, 2, N'F-2026-003', N'2026-02-19', N'Tarjeta', 0, 21, N'Entrega a domicilio', 210.44, 254.63, N'Álvaro Castillo León', N'Av. de Portugal 8', N'15621083N', N'Pagada'),
    (4, 5, 3, N'F-2026-004', N'2026-02-23', N'Efectivo', 0, 21, N'Cliente habitual', 4.16, 5.03, N'Sergio Peña Calvo', N'Plaza Mayor 2', N'34987809W', N'Pagada'),
    (5, 4, 2, N'F-2026-005', N'2026-04-17', N'Transferencia', 0, 21, N'Es un regalo', 47.80, 57.84, N'Elena Marín Ruiz', N'C/ San Torcuato 3', N'73855860P', N'Pagada'),
    (6, 3, 3, N'F-2026-006', N'2026-05-01', N'Transferencia', 10, 21, NULL, 35.11, 42.48, N'Carlos Ibáñez Soto', N'Av. de Portugal 8', N'35488219R', N'Pagada'),
    (7, 11, 2, N'F-2026-007', N'2026-05-11', N'Efectivo', 5, 21, N'Recoge en tienda', 34.01, 41.15, N'Hugo Cabrera Luna', N'C/ Doctor Fleming 9', N'72268229K', N'Pagada'),
    (8, 1, 3, N'F-2026-008', N'2026-05-16', N'Tarjeta', 0, 21, NULL, 198.36, 240.02, N'Javier Molina Ferrer', N'C/ Mayor 12', N'70717355Z', N'Pagada'),
    (9, 1, 2, N'F-2026-009', N'2026-07-18', N'Bizum', 0, 21, N'Pedido urgente', 113.91, 137.83, N'Javier Molina Ferrer', N'C/ Mayor 12', N'70717355Z', N'Pagada'),
    (10, 5, 3, N'F-2026-010', N'2026-11-09', N'Efectivo', 5, 21, NULL, 17.01, 20.58, N'Sergio Peña Calvo', N'Plaza Mayor 2', N'34987809W', N'Pendiente');

-- 19) Líneas de las ventas
INSERT INTO dbo.DetalleVentas
    (idDetalleVenta, idVenta, idProducto, cantidad, precioUnitario, totalLinea, categoria, nombreProducto, imagenProducto, marca)
VALUES
    (1, 1, 19, 2, 24.50, 49.00, N'Gatos', N'Cepillo Quitapelos', N'Imagenes\GAT-009.jpg', N'FURminator'),
    (2, 2, 14, 2, 35.92, 71.84, N'Gatos', N'Rascador Torre 90cm', N'Imagenes\GAT-004.jpg', N'Trixie'),
    (3, 2, 4, 4, 11.95, 47.80, N'Perros', N'Pelota Classic M', N'Imagenes\PER-004.jpg', N'Kong'),
    (4, 3, 50, 3, 16.88, 50.64, N'Reptiles', N'Calefactor Cerámico 100W', N'Imagenes\REP-007.jpg', N'Zoo Med'),
    (5, 3, 44, 2, 79.90, 159.80, N'Reptiles', N'Terrario de Cristal 60cm', N'Imagenes\REP-001.jpg', N'Exo Terra'),
    (6, 4, 27, 1, 4.16, 4.16, N'Peces', N'Gránulos para Betta 20g', N'Imagenes\PEZ-007.jpg', N'Sera'),
    (7, 5, 4, 4, 11.95, 47.80, N'Perros', N'Pelota Classic M', N'Imagenes\PER-004.jpg', N'Kong'),
    (8, 6, 29, 1, 31.41, 31.41, N'Aves', N'Jaula Canarios 40cm', N'Imagenes\AVE-001.jpg', N'Ferplast'),
    (9, 6, 33, 2, 3.80, 7.60, N'Aves', N'Bebedero Automático', N'Imagenes\AVE-005.jpg', N'Ferplast'),
    (10, 7, 26, 4, 8.95, 35.80, N'Peces', N'Plantas Artificiales Pack 5', N'Imagenes\PEZ-006.jpg', N'Zolux'),
    (11, 8, 2, 2, 24.90, 49.80, N'Perros', N'Pienso Cachorro Mediano 4kg', N'Imagenes\PER-002.jpg', N'Royal Canin'),
    (12, 8, 14, 3, 35.92, 107.76, N'Gatos', N'Rascador Torre 90cm', N'Imagenes\GAT-004.jpg', N'Trixie'),
    (13, 8, 12, 5, 8.16, 40.80, N'Gatos', N'Comida Húmeda Salmón Pack 12', N'Imagenes\GAT-002.jpg', N'Gourmet'),
    (14, 9, 29, 1, 31.41, 31.41, N'Aves', N'Jaula Canarios 40cm', N'Imagenes\AVE-001.jpg', N'Ferplast'),
    (15, 9, 17, 3, 27.50, 82.50, N'Gatos', N'Transportín Rígido M', N'Imagenes\GAT-007.jpg', N'Ferplast'),
    (16, 10, 5, 1, 17.90, 17.90, N'Perros', N'Correa Extensible 5m', N'Imagenes\PER-005.jpg', N'Flexi');

-- 20) Compras de ejemplo
INSERT INTO dbo.Compras
    (idCompra, idProveedor, idEmpleado, fechaCompra, estado, fechaEntrega, notas, nombreProveedor, metodoPago, descuento, tax, importeBase, importeTotal, numPedido, direccionEntrega)
VALUES
    (1, 1, 4, N'2026-01-10', N'Recibida', N'2026-01-15', NULL, N'Nutrición Animal Ibérica', N'Transferencia', 0, 21, 524.06, 634.11, N'PED-2026-001', N'C/ Mayor 1, Zamora'),
    (2, 2, 5, N'2026-03-04', N'Recibida', N'2026-03-10', N'Descuento por volumen', N'Distribuciones Mascotas del Norte', N'Transferencia', 5, 21, 295.83, 357.95, N'PED-2026-002', N'C/ Mayor 1, Zamora'),
    (3, 3, 4, N'2026-05-12', N'Recibida', N'2026-05-17', NULL, N'AquaPet Distribución', N'Transferencia', 0, 21, 231.44, 280.04, N'PED-2026-003', N'C/ Mayor 1, Zamora'),
    (4, 4, 5, N'2026-07-01', N'Recibida', N'2026-07-04', NULL, N'Granja y Hogar Castilla', N'Transferencia', 0, 21, 140.60, 170.13, N'PED-2026-004', N'C/ Mayor 1, Zamora'),
    (5, 5, 4, N'2026-11-20', N'Pendiente', N'2026-12-10', N'Llega en diciembre', N'Reptilandia Suministros', N'Transferencia', 0, 21, 261.48, 316.39, N'PED-2026-005', N'C/ Mayor 1, Zamora'),
    (6, 1, 5, N'2026-11-25', N'Pendiente', N'2026-12-02', N'Reponer stock bajo', N'Nutrición Animal Ibérica', N'Transferencia', 0, 21, 266.96, 323.02, N'PED-2026-006', N'C/ Mayor 1, Zamora'),
    (7, 2, 4, N'2026-09-14', N'Cancelada', N'2026-09-20', N'Cancelada por el proveedor', N'Distribuciones Mascotas del Norte', N'Transferencia', 0, 21, 129.95, 157.24, N'PED-2026-007', N'C/ Mayor 1, Zamora');

-- 21) Líneas de las compras (precio de compra = 65 % del precio de venta)
INSERT INTO dbo.DetalleCompras
    (idDetalleCompra, idCompra, idProducto, cantidad, precioUnitario, categoria, totalLinea, nombreProducto, imagenProducto, marca)
VALUES
    (1, 1, 1, 20, 9.72, 194.40, N'Perros', N'Pienso Adulto Pollo 3kg', N'Imagenes\PER-001.jpg', N'Purina'),
    (2, 1, 2, 10, 16.19, 161.90, N'Perros', N'Pienso Cachorro Mediano 4kg', N'Imagenes\PER-002.jpg', N'Royal Canin'),
    (3, 1, 11, 12, 13.98, 167.76, N'Gatos', N'Pienso Esterilizado 2kg', N'Imagenes\GAT-001.jpg', N'Royal Canin'),
    (4, 2, 4, 15, 7.77, 116.55, N'Perros', N'Pelota Classic M', N'Imagenes\PER-004.jpg', N'Kong'),
    (5, 2, 14, 3, 29.19, 87.57, N'Gatos', N'Rascador Torre 90cm', N'Imagenes\GAT-004.jpg', N'Trixie'),
    (6, 2, 17, 6, 17.88, 107.28, N'Gatos', N'Transportín Rígido M', N'Imagenes\GAT-007.jpg', N'Ferplast'),
    (7, 3, 21, 20, 4.84, 96.80, N'Peces', N'Escamas Tropicales 250ml', N'Imagenes\PEZ-001.jpg', N'Tetra'),
    (8, 3, 23, 6, 14.24, 85.44, N'Peces', N'Filtro Interno 300 L/h', N'Imagenes\PEZ-003.jpg', N'JBL'),
    (9, 3, 25, 12, 4.10, 49.20, N'Peces', N'Acondicionador de Agua 500ml', N'Imagenes\PEZ-005.jpg', N'Tetra'),
    (10, 4, 30, 20, 3.64, 72.80, N'Aves', N'Semillas Canarios 1kg', N'Imagenes\AVE-002.jpg', N'Vitakraft'),
    (11, 4, 37, 15, 4.52, 67.80, N'Roedores', N'Heno Premium 1kg', N'Imagenes\ROE-001.jpg', N'Vitakraft'),
    (12, 5, 44, 2, 51.94, 103.88, N'Reptiles', N'Terrario de Cristal 60cm', N'Imagenes\REP-001.jpg', N'Exo Terra'),
    (13, 5, 45, 6, 18.14, 108.84, N'Reptiles', N'Lámpara UVB 5.0', N'Imagenes\REP-002.jpg', N'Exo Terra'),
    (14, 5, 50, 4, 12.19, 48.76, N'Reptiles', N'Calefactor Cerámico 100W', N'Imagenes\REP-007.jpg', N'Zoo Med'),
    (15, 6, 3, 40, 2.93, 117.20, N'Perros', N'Snacks Dentales Pack 7', N'Imagenes\PER-003.jpg', N'Pedigree'),
    (16, 6, 12, 24, 6.24, 149.76, N'Gatos', N'Comida Húmeda Salmón Pack 12', N'Imagenes\GAT-002.jpg', N'Gourmet'),
    (17, 7, 7, 5, 25.99, 129.95, N'Perros', N'Cama Ortopédica Grande', N'Imagenes\PER-007.jpg', N'Trixie');

-- 22) Comprobaciones
SELECT COUNT(*) AS TotalCategorias   FROM dbo.Categorias;      -- debe salir 6
SELECT COUNT(*) AS TotalProveedores  FROM dbo.Proveedores;     -- debe salir 6
SELECT COUNT(*) AS TotalEmpleados    FROM dbo.Empleados;       -- debe salir 6
SELECT COUNT(*) AS TotalClientes     FROM dbo.Clientes;        -- debe salir 12
SELECT COUNT(*) AS TotalMascotas     FROM dbo.Mascotas;        -- debe salir 14
SELECT COUNT(*) AS TotalProductos    FROM dbo.Productos;       -- debe salir 50
SELECT COUNT(*) AS TotalVentas       FROM dbo.Ventas;          -- debe salir 10
SELECT COUNT(*) AS TotalLineasVenta  FROM dbo.DetalleVentas;   -- debe salir 16
SELECT COUNT(*) AS TotalCompras      FROM dbo.Compras;         -- debe salir 7
SELECT COUNT(*) AS TotalLineasCompra FROM dbo.DetalleCompras;  -- debe salir 17

-- ------------------------------------------------------------
-- RELACIONES (al arrastrar las tablas al DataSet salen solas, por los FOREIGN KEY.
-- Solo hay que revisar la Delete Rule: clic dcho. en la relación > Editar relación;
-- "Relación y restricción de clave externa"; Update Rule: None)
-- OJO: al guardar, primero se actualizan las tablas hijas y luego las principales
-- (si no, SQL Server avisa de que hay filas que dependen de otras).
--
--   Tabla principal -> Tabla secundaria   Columna         Delete Rule
--   Clientes    -> Mascotas               idCliente       Cascade
--   Ventas      -> DetalleVentas          idVenta         Cascade
--   Compras     -> DetalleCompras         idCompra        Cascade
--   Categorias  -> Productos              idCategoria     None
--   Categorias  -> Mascotas               idCategoria     None
--   Proveedores -> Productos              idProveedor     SetNull
--   Proveedores -> Compras                idProveedor     None
--   Empleados   -> Ventas                 idEmpleado      SetNull
--   Empleados   -> Compras                idEmpleado      SetNull
--   Clientes    -> Ventas                 idCliente       None
--   Productos   -> DetalleVentas          idProducto      None
--   Productos   -> DetalleCompras         idProducto      None
-- ------------------------------------------------------------
