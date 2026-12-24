/* =========================================================
   FARMASIL - Datos de prueba
   Issue #71

   Se ejecuta sobre una base recien creada con 001_esquema.sql
   (database/recrear.ps1): los detalles de venta y de devolucion
   localizan sus cabeceras con MIN/MAX de id, por lo que no es
   re-ejecutable sobre una base con datos.
   El stock de las remesas es el stock actual de prueba; no se
   descuenta de las ventas historicas. La seccion 18 escribe
   los movimientos que llevan a ese stock (DEC-138).

   Issue #292 (HAL-069): la seccion 17 agrega filas al final,
   sin cambiar ni renumerar las anteriores, para probar a mano
   Ventas, Reabastecimiento y la exportacion de Cotizaciones.
   ========================================================= */

-- El INSERT de TBL_ALERTAS_VENCIMIENTO (seccion 6) escribe en una tabla con un indice
-- filtrado, y SQL Server lo exige con QUOTED_IDENTIFIER ON. El sqlcmd antiguo (ODBC)
-- abre la sesion con OFF y el INSERT falla con el error 1934: el script fija sus propias
-- opciones, como 001_esquema.sql, y no depende del cliente que lo ejecute.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

------------------------------------------------------------
-- 1. USUARIOS
-- Contraseña de prueba para ambas cuentas: Farmasil2026!
-- Formato: PBKDF2-SHA256$iteraciones$sal$hash
------------------------------------------------------------

INSERT INTO dbo.TBL_USUARIOS
    (nombre_usuario, contrasena, rol, estado)
VALUES
(
    N'admin_prueba',
    N'PBKDF2-SHA256$100000$RkFSTUFTSUwtQURNSU4tMDE=$+LkYPDp3ujISJg57fcX4TI4mONdCJVKbJKmrKWl5nzo=',
    N'Administrador',
    N'Activo'
),
(
    N'tecnico_prueba',
    N'PBKDF2-SHA256$100000$RkFSTUFTSUwtVEVDTklDTzE=$nrqRBgiwG5d0X78IdfcJNAFb2Pnc75NJ8jOAf1l3rBs=',
    N'Tecnico',
    N'Activo'
);

------------------------------------------------------------
-- 2. PROVEEDORES
------------------------------------------------------------

INSERT INTO dbo.TBL_PROVEEDORES
    (ruc, razon_social, telefono, estado)
VALUES
(N'20100070970', N'Drogueria Andina SAC', N'054223344', N'Activo'),
(N'20481234567', N'Distribuidora Salud Sur SAC', N'054445566', N'Activo'),
(N'20609876543', N'Laboratorios del Pacifico SAC', N'054778899', N'Activo'),
(N'20501112223', N'Proveedor Inactivo SAC', NULL, N'Inactivo');

------------------------------------------------------------
-- 3. METODOS DE PAGO
------------------------------------------------------------

INSERT INTO dbo.TBL_METODOS_PAGO
    (nombre_metodo, estado)
VALUES
(N'Efectivo', N'Activo'),
(N'Yape', N'Activo'),
(N'Tarjeta', N'Inactivo');

------------------------------------------------------------
-- 4. PRODUCTOS
------------------------------------------------------------

INSERT INTO dbo.TBL_PRODUCTOS
    (nombre,
     estado_producto, id_proveedor, stock_minimo)
VALUES
(
    N'Paracetamol 500 mg',
    N'Disponible',
    (SELECT id_proveedor
     FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20100070970'),
    10
),
(
    N'Ibuprofeno 400 mg',
    N'Disponible',
    (SELECT id_proveedor
     FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20481234567'),
    8
),
(
    N'Amoxicilina 500 mg',
    N'Disponible',
    (SELECT id_proveedor
     FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20609876543'),
    10
),
(
    N'Loratadina 10 mg',
    N'Disponible',
    (SELECT id_proveedor
     FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20100070970'),
    5
),
(
    N'Diclofenaco 50 mg',
    N'Disponible',
    (SELECT id_proveedor
     FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20609876543'),
    6
),
(
    N'Omeprazol 20 mg',
    N'Disponible',
    (SELECT id_proveedor
     FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20481234567'),
    8
),
(
    N'Producto Descontinuado',
    N'Descontinuado',
    (SELECT id_proveedor
     FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20100070970'),
    0
);

------------------------------------------------------------
-- 5. LOTES / REMESAS
--
-- Casos cubiertos:
-- Disponible
-- Bloqueado
-- Vencido
-- Por vencer dentro del umbral de 2 meses
-- Agotado
------------------------------------------------------------

-- Cada remesa lleva sus precios y sus presentaciones (DEC-135). Casos cubiertos:
-- blister y caja (PAR-001), solo caja (AMO-PROX-001), solo blister (IBU-002), solo
-- unidad, y con costo conocido o sin el (NULL).

-- Paracetamol: stock fisico 25, vendible 20.
INSERT INTO dbo.TBL_LOTES
    (id_producto, numero_lote, fecha_vencimiento,
     stock_actual, estado_lote, fecha_ingreso, id_proveedor,
     tipo_medicamento, marca,
     precio_unidad, precio_blister, unidades_blister,
     precio_caja, unidades_caja, costo_unitario)
VALUES
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Paracetamol 500 mg'),
    N'PAR-001',
    DATEADD(MONTH, 12, CAST(GETDATE() AS DATE)),
    20,
    N'Disponible',
    DATEADD(DAY, -30, CAST(GETDATE() AS DATE)),
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20100070970'),
    N'Generico',
    NULL,
    2.50, 20.00, 10, 180.00, 100, 1.4000
),
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Paracetamol 500 mg'),
    N'PAR-002',
    DATEADD(MONTH, 10, CAST(GETDATE() AS DATE)),
    5,
    N'Bloqueado por devolucion',
    DATEADD(DAY, -25, CAST(GETDATE() AS DATE)),
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20100070970'),
    N'Comercial',
    N'Marca Andina',
    3.00, NULL, NULL, NULL, NULL, NULL
),

-- Vencido: sigue existiendo fisicamente, pero no es vendible.
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Ibuprofeno 400 mg'),
    N'IBU-VENC-001',
    DATEADD(MONTH, -1, CAST(GETDATE() AS DATE)),
    8,
    N'Disponible',
    DATEADD(MONTH, -6, CAST(GETDATE() AS DATE)),
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20481234567'),
    N'Generico',
    NULL,
    4.00, NULL, NULL, NULL, NULL, 2.6000
),

-- Por vencer dentro del umbral inicial de 2 meses.
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Amoxicilina 500 mg'),
    N'AMO-PROX-001',
    DATEADD(MONTH, 1, CAST(GETDATE() AS DATE)),
    12,
    N'Disponible',
    DATEADD(DAY, -20, CAST(GETDATE() AS DATE)),
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20609876543'),
    N'Generico',
    N'Laboratorio Sur',
    6.50, NULL, NULL, 70.00, 12, 4.8000
),

-- Agotado: stock cero permitido porque no está Disponible.
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Loratadina 10 mg'),
    N'LOR-AGOT-001',
    DATEADD(MONTH, 6, CAST(GETDATE() AS DATE)),
    0,
    N'Agotado',
    DATEADD(DAY, -90, CAST(GETDATE() AS DATE)),
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20100070970'),
    N'Comercial',
    N'Marca Andina',
    3.00, NULL, NULL, NULL, NULL, 1.8000
),

-- Otro lote bloqueado para devoluciones.
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Diclofenaco 50 mg'),
    N'DIC-BLOQ-001',
    DATEADD(MONTH, 8, CAST(GETDATE() AS DATE)),
    6,
    N'Bloqueado por devolucion',
    DATEADD(DAY, -40, CAST(GETDATE() AS DATE)),
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20609876543'),
    N'Generico',
    N'Laboratorio Pacifico',
    5.00, NULL, NULL, NULL, NULL, NULL
);

-- Omeprazol queda intencionalmente SIN LOTES.
-- Permite probar producto con stock fisico/vendible igual a cero.

------------------------------------------------------------
-- 6. REGLA DE ALERTA INICIAL
------------------------------------------------------------

INSERT INTO dbo.TBL_ALERTAS_VENCIMIENTO
    (descripcion, umbral_meses, estado, fecha_ultima_verif)
VALUES
(
    N'Alerta Base Cuarentena',
    2,
    N'Activo',
    NULL
);

------------------------------------------------------------
-- 7. REPORTES HISTORICOS
------------------------------------------------------------

INSERT INTO dbo.TBL_REPORTES_VENTAS
    (tipo_reporte, formato, fecha_inicio, fecha_fin,
     total_recaudado, fecha_generacion, ruta_archivo, id_producto)
VALUES
(
    N'Consolidado general',
    N'PDF',
    DATEADD(DAY, -10, CAST(GETDATE() AS DATE)),
    DATEADD(DAY, -10, CAST(GETDATE() AS DATE)),
    5.00,
    DATEADD(DAY, -9, CAST(GETDATE() AS DATETIME2(0))),
    N'reportes/ventas-diarias-prueba.pdf',
    NULL
),
(
    N'Ventas por medicamento',
    N'PDF',
    DATEADD(MONTH, -1, CAST(GETDATE() AS DATE)),
    CAST(GETDATE() AS DATE),
    7.50,
    CAST(GETDATE() AS DATETIME2(0)),
    N'reportes/ventas-mensuales-prueba.pdf',
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Paracetamol 500 mg')
);

------------------------------------------------------------
-- 8. VENTAS HISTORICAS
------------------------------------------------------------

INSERT INTO dbo.TBL_REGISTRO_VENTAS
    (fecha_hora, monto_total, id_metodo_pago, id_usuario)
VALUES
(
    DATEADD(DAY, -10, CAST(GETDATE() AS DATETIME2(0))),
    5.00,
    (SELECT id_metodo_pago FROM dbo.TBL_METODOS_PAGO
     WHERE nombre_metodo = N'Efectivo'),
    (SELECT id_usuario FROM dbo.TBL_USUARIOS
     WHERE nombre_usuario = N'tecnico_prueba')
),
(
    DATEADD(DAY, -40, CAST(GETDATE() AS DATETIME2(0))),
    4.00,
    (SELECT id_metodo_pago FROM dbo.TBL_METODOS_PAGO
     WHERE nombre_metodo = N'Efectivo'),
    (SELECT id_usuario FROM dbo.TBL_USUARIOS
     WHERE nombre_usuario = N'tecnico_prueba')
),
(
    DATEADD(DAY, -5, CAST(GETDATE() AS DATETIME2(0))),
    2.50,
    (SELECT id_metodo_pago FROM dbo.TBL_METODOS_PAGO
     WHERE nombre_metodo = N'Yape'),
    (SELECT id_usuario FROM dbo.TBL_USUARIOS
     WHERE nombre_usuario = N'admin_prueba')
);

------------------------------------------------------------
-- 9. DETALLE DE VENTAS
------------------------------------------------------------

INSERT INTO dbo.TBL_DETALLE_VENTAS
    (id_venta, id_lote, cantidad, precio_unitario,
     presentacion, unidades_por_presentacion, costo_unitario)
VALUES
(
    (SELECT MIN(id_venta) FROM dbo.TBL_REGISTRO_VENTAS),
    (SELECT id_lote FROM dbo.TBL_LOTES
     WHERE numero_lote = N'PAR-001'),
    2,
    2.50,
    N'Unidad',
    1,
    1.4000
),
(
    (SELECT MIN(id_venta) + 1 FROM dbo.TBL_REGISTRO_VENTAS),
    (SELECT id_lote FROM dbo.TBL_LOTES
     WHERE numero_lote = N'IBU-VENC-001'),
    1,
    4.00,
    N'Unidad',
    1,
    2.6000
),
(
    (SELECT MAX(id_venta) FROM dbo.TBL_REGISTRO_VENTAS),
    (SELECT id_lote FROM dbo.TBL_LOTES
     WHERE numero_lote = N'PAR-001'),
    1,
    2.50,
    N'Unidad',
    1,
    1.4000
);

------------------------------------------------------------
-- 10. NOTAS DE VENTA (DEC-139): la base pone el número.
--
-- Primera venta CON nota vigente.
-- Segunda venta queda SIN nota vigente intencionalmente.
------------------------------------------------------------

INSERT INTO dbo.TBL_COMPROBANTES_TRIBUTARIOS
    (fecha_emision, id_venta, estado_documento)
VALUES
(
    DATEADD(DAY, -10, CAST(GETDATE() AS DATE)),
    (SELECT MIN(id_venta) FROM dbo.TBL_REGISTRO_VENTAS),
    N'Emitido'
),
(
    DATEADD(DAY, -5, CAST(GETDATE() AS DATE)),
    (SELECT MAX(id_venta) FROM dbo.TBL_REGISTRO_VENTAS),
    N'Anulado'
);

------------------------------------------------------------
-- 11. PRODUCTOS RETIRADOS
------------------------------------------------------------

INSERT INTO dbo.TBL_PRODUCTOS_RETIRADOS
    (id_lote, nombre_producto, numero_lote,
     fecha_vencimiento, es_lote_defectuoso,
     alerta_digemid, fecha_registro,
     marca, fecha_cierre, id_usuario_cierre)
VALUES
(
    (SELECT id_lote FROM dbo.TBL_LOTES
     WHERE numero_lote = N'IBU-VENC-001'),
    N'Ibuprofeno 400 mg',
    N'IBU-VENC-001',
    DATEADD(MONTH, -1, CAST(GETDATE() AS DATE)),
    0,
    NULL,
    DATEADD(DAY, -5, CAST(GETDATE() AS DATE)),
    NULL,
    NULL,
    NULL
),
-- Cerrado: su remesa se dio de baja por retiro sanitario (seccion 18).
(
    (SELECT id_lote FROM dbo.TBL_LOTES
     WHERE numero_lote = N'LOR-AGOT-001'),
    N'Loratadina 10 mg',
    N'LOR-AGOT-001',
    DATEADD(MONTH, 6, CAST(GETDATE() AS DATE)),
    1,
    N'Alerta DIGEMID de prueba',
    DATEADD(DAY, -60, CAST(GETDATE() AS DATE)),
    N'Marca Andina',
    DATEADD(DAY, -45, CAST(GETDATE() AS DATE)),
    (SELECT id_usuario FROM dbo.TBL_USUARIOS
     WHERE nombre_usuario = N'admin_prueba')
);

------------------------------------------------------------
-- 12. ORDENES DE DEVOLUCION
------------------------------------------------------------

INSERT INTO dbo.TBL_ORDENES_DEVOLUCION
    (fecha_creacion, motivo_devolucion, id_proveedor,
     comentario, estado_orden, id_usuario)
VALUES
(
    DATEADD(DAY, -2, CAST(GETDATE() AS DATE)),
    N'Por Vencimiento',
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20100070970'),
    N'Devolucion de lote bloqueado de prueba.',
    N'Pendiente',
    (SELECT id_usuario FROM dbo.TBL_USUARIOS
     WHERE nombre_usuario = N'admin_prueba')
),
(
    DATEADD(DAY, -20, CAST(GETDATE() AS DATE)),
    N'Por Depuracion de Error',
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20609876543'),
    N'Registro creado para probar depuracion de error.',
    N'Completada',
    (SELECT id_usuario FROM dbo.TBL_USUARIOS
     WHERE nombre_usuario = N'admin_prueba')
);

------------------------------------------------------------
-- 13. DETALLE DE DEVOLUCION
------------------------------------------------------------

INSERT INTO dbo.TBL_DETALLE_DEVOLUCION
    (id_devolucion, id_lote, cantidad_devolver)
VALUES
(
    (SELECT MIN(id_devolucion)
     FROM dbo.TBL_ORDENES_DEVOLUCION),
    (SELECT id_lote FROM dbo.TBL_LOTES
     WHERE numero_lote = N'PAR-002'),
    2
),
(
    (SELECT MAX(id_devolucion)
     FROM dbo.TBL_ORDENES_DEVOLUCION),
    (SELECT id_lote FROM dbo.TBL_LOTES
     WHERE numero_lote = N'DIC-BLOQ-001'),
    1
);

------------------------------------------------------------
-- 14. RESTRICCIONES DE VENTA
------------------------------------------------------------

INSERT INTO dbo.TBL_RESTRICCIONES_VENTA
    (id_producto, condicion_cliente, tipo_restriccion,
     motivo_advertencia, estado_alerta)
VALUES
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Paracetamol 500 mg'),
    N'Gestante',
    N'Informativa',
    N'Consultar dosis recomendada antes de la venta.',
    N'Activo'
),
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Amoxicilina 500 mg'),
    N'Alergia a penicilinas',
    N'Bloqueante',
    N'No completar la venta si el cliente presenta alergia.',
    N'Activo'
),
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Ibuprofeno 400 mg'),
    N'Antecedente gastrico',
    N'Informativa',
    N'Restriccion historica inactiva para pruebas.',
    N'Inactivo'
);

------------------------------------------------------------
-- 15. LISTA DE REABASTECIMIENTO
------------------------------------------------------------

INSERT INTO dbo.TBL_LISTA_REABASTECIMIENTO
    (id_producto, origen, prioridad, fecha_inclusion)
VALUES
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Ibuprofeno 400 mg'),
    N'Automatico',
    N'Urgente',
    CAST(GETDATE() AS DATE)
),
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Loratadina 10 mg'),
    N'Manual',
    N'Normal',
    CAST(GETDATE() AS DATE)
),
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Omeprazol 20 mg'),
    N'Automatico',
    N'Urgente',
    CAST(GETDATE() AS DATE)
);

------------------------------------------------------------
-- 16. COTIZACIONES DE PROVEEDORES
------------------------------------------------------------

INSERT INTO dbo.TBL_COTIZACIONES_PROVEEDOR
    (id_producto, id_proveedor, precio_cotizado,
     fecha_cotizacion, promocion, id_usuario)
VALUES
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Paracetamol 500 mg'),
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20100070970'),
    1.50,
    DATEADD(DAY, -30, CAST(GETDATE() AS DATE)),
    N'Precio regular',
    (SELECT id_usuario FROM dbo.TBL_USUARIOS
     WHERE nombre_usuario = N'admin_prueba')
),
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Paracetamol 500 mg'),
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20100070970'),
    1.40,
    CAST(GETDATE() AS DATE),
    N'Descuento por volumen',
    (SELECT id_usuario FROM dbo.TBL_USUARIOS
     WHERE nombre_usuario = N'admin_prueba')
),
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Paracetamol 500 mg'),
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20481234567'),
    1.35,
    CAST(GETDATE() AS DATE),
    NULL,
    (SELECT id_usuario FROM dbo.TBL_USUARIOS
     WHERE nombre_usuario = N'admin_prueba')
),
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Amoxicilina 500 mg'),
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20609876543'),
    4.80,
    DATEADD(DAY, -3, CAST(GETDATE() AS DATE)),
    N'Promocion de prueba',
    (SELECT id_usuario FROM dbo.TBL_USUARIOS
     WHERE nombre_usuario = N'admin_prueba')
);

------------------------------------------------------------
-- 17. AMPLIACION PARA PROBAR VENTAS Y COTIZACIONES (#292)
--
-- Ibuprofeno y Loratadina pasan a tener una remesa vendible.
-- Su stock queda bajo el minimo (5 de 8 y 3 de 5): se pueden
-- vender y siguen en la lista de reabastecimiento. Sus remesas
-- vencida y agotada no cambian. Ibuprofeno tiene ademas una
-- restriccion 'Informativa' activa.
-- Los medicamentos de la lista de reabastecimiento (tambien
-- Diclofenaco, que agrega la generacion automatica) tienen
-- cotizaciones, para que «Exportar CSV» genere el archivo.
-- Omeprazol sigue sin remesas y Diclofenaco sin stock vendible.
------------------------------------------------------------

INSERT INTO dbo.TBL_LOTES
    (id_producto, numero_lote, fecha_vencimiento,
     stock_actual, estado_lote, fecha_ingreso, id_proveedor,
     tipo_medicamento, marca,
     precio_unidad, precio_blister, unidades_blister,
     precio_caja, unidades_caja, costo_unitario)
VALUES
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Ibuprofeno 400 mg'),
    N'IBU-002',
    DATEADD(MONTH, 9, CAST(GETDATE() AS DATE)),
    5,
    N'Disponible',
    DATEADD(DAY, -15, CAST(GETDATE() AS DATE)),
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20481234567'),
    N'Comercial',
    N'Marca Sur',
    4.00, 14.00, 4, NULL, NULL, 2.6000
),
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Loratadina 10 mg'),
    N'LOR-002',
    DATEADD(MONTH, 8, CAST(GETDATE() AS DATE)),
    3,
    N'Disponible',
    DATEADD(DAY, -10, CAST(GETDATE() AS DATE)),
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20100070970'),
    N'Comercial',
    N'Marca Andina',
    3.00, NULL, NULL, NULL, NULL, NULL
);

INSERT INTO dbo.TBL_RESTRICCIONES_VENTA
    (id_producto, condicion_cliente, tipo_restriccion,
     motivo_advertencia, estado_alerta)
VALUES
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Ibuprofeno 400 mg'),
    N'Adulto mayor',
    N'Informativa',
    N'Recomendar tomarlo con alimentos y no exceder la dosis indicada.',
    N'Activo'
);

INSERT INTO dbo.TBL_COTIZACIONES_PROVEEDOR
    (id_producto, id_proveedor, precio_cotizado,
     fecha_cotizacion, promocion, id_usuario)
VALUES
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Ibuprofeno 400 mg'),
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20481234567'),
    2.60,
    DATEADD(DAY, -2, CAST(GETDATE() AS DATE)),
    NULL,
    (SELECT id_usuario FROM dbo.TBL_USUARIOS
     WHERE nombre_usuario = N'admin_prueba')
),
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Ibuprofeno 400 mg'),
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20100070970'),
    2.75,
    DATEADD(DAY, -1, CAST(GETDATE() AS DATE)),
    N'Envio gratis desde 50 unidades',
    (SELECT id_usuario FROM dbo.TBL_USUARIOS
     WHERE nombre_usuario = N'admin_prueba')
),
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Loratadina 10 mg'),
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20100070970'),
    1.80,
    DATEADD(DAY, -2, CAST(GETDATE() AS DATE)),
    NULL,
    (SELECT id_usuario FROM dbo.TBL_USUARIOS
     WHERE nombre_usuario = N'admin_prueba')
),
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Omeprazol 20 mg'),
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20481234567'),
    2.90,
    DATEADD(DAY, -1, CAST(GETDATE() AS DATE)),
    NULL,
    (SELECT id_usuario FROM dbo.TBL_USUARIOS
     WHERE nombre_usuario = N'admin_prueba')
),
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Omeprazol 20 mg'),
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20609876543'),
    2.70,
    CAST(GETDATE() AS DATE),
    N'Descuento por volumen',
    (SELECT id_usuario FROM dbo.TBL_USUARIOS
     WHERE nombre_usuario = N'admin_prueba')
),
(
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Diclofenaco 50 mg'),
    (SELECT id_proveedor FROM dbo.TBL_PROVEEDORES
     WHERE ruc = N'20609876543'),
    3.10,
    DATEADD(DAY, -4, CAST(GETDATE() AS DATE)),
    NULL,
    (SELECT id_usuario FROM dbo.TBL_USUARIOS
     WHERE nombre_usuario = N'admin_prueba')
);

------------------------------------------------------------
-- 18. CODIGOS DE BARRAS (#313, DEC-137)
--
-- Inventados. Ibuprofeno tiene dos de la misma marca y el del
-- producto descontinuado permite probar el aviso de Lotes.
------------------------------------------------------------

INSERT INTO dbo.TBL_CODIGOS_BARRAS
    (codigo, id_producto, tipo_medicamento, marca)
VALUES
(
    N'7750000000011',
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Paracetamol 500 mg'),
    N'Comercial',
    N'Marca Andina'
),
(
    N'7750000000028',
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Ibuprofeno 400 mg'),
    N'Comercial',
    N'Marca Sur'
),
(
    N'7750000000035',
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Ibuprofeno 400 mg'),
    N'Comercial',
    N'Marca Sur'
),
(
    N'7750000000042',
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Loratadina 10 mg'),
    N'Comercial',
    N'Marca Andina'
),
(
    N'7750000000097',
    (SELECT id_producto FROM dbo.TBL_PRODUCTOS
     WHERE nombre = N'Producto Descontinuado'),
    N'Generico',
    NULL
);

------------------------------------------------------------
-- 19. ACCIONES TERAPEUTICAS (#315, DEC-136)
--
-- Paracetamol e Ibuprofeno tienen dos y comparten una.
-- 'Producto historico' esta inactiva y la conserva el producto
-- descontinuado; 'Antigripal' no la tiene ningun producto.
------------------------------------------------------------

INSERT INTO dbo.TBL_ACCIONES_TERAPEUTICAS
    (nombre, estado)
VALUES
(N'Analgesico', N'Activo'),
(N'Antipiretico', N'Activo'),
(N'Antiinflamatorio', N'Activo'),
(N'Antibiotico', N'Activo'),
(N'Antihistaminico', N'Activo'),
(N'Gastroprotector', N'Activo'),
(N'Antigripal', N'Activo'),
(N'Producto historico', N'Inactivo');

INSERT INTO dbo.TBL_PRODUCTOS_ACCIONES
    (id_producto, id_accion)
SELECT p.id_producto, a.id_accion
FROM
(
    VALUES
    (N'Paracetamol 500 mg', N'Analgesico'),
    (N'Paracetamol 500 mg', N'Antipiretico'),
    (N'Ibuprofeno 400 mg', N'Antiinflamatorio'),
    (N'Ibuprofeno 400 mg', N'Analgesico'),
    (N'Amoxicilina 500 mg', N'Antibiotico'),
    (N'Loratadina 10 mg', N'Antihistaminico'),
    (N'Diclofenaco 50 mg', N'Antiinflamatorio'),
    (N'Omeprazol 20 mg', N'Gastroprotector'),
    (N'Producto Descontinuado', N'Producto historico')
) AS v (producto, accion)
INNER JOIN dbo.TBL_PRODUCTOS AS p
    ON p.nombre = v.producto
INNER JOIN dbo.TBL_ACCIONES_TERAPEUTICAS AS a
    ON a.nombre = v.accion;

------------------------------------------------------------
-- 18. MOVIMIENTOS DE LAS REMESAS (DEC-138)
--
-- El ingreso de cada remesa es su stock actual mas lo que
-- salio despues, asi que sus movimientos suman su stock.
-- LOR-AGOT-001 entro con 10 unidades y se dio de baja.
------------------------------------------------------------

WITH salidas AS
(
    SELECT dv.id_lote, v.fecha_hora, N'Venta' AS tipo,
           -SUM(dv.cantidad * dv.unidades_por_presentacion) AS unidades,
           CAST(NULL AS NVARCHAR(30)) AS motivo, v.id_usuario
    FROM dbo.TBL_DETALLE_VENTAS AS dv
    INNER JOIN dbo.TBL_REGISTRO_VENTAS AS v ON v.id_venta = dv.id_venta
    GROUP BY dv.id_lote, v.id_venta, v.fecha_hora, v.id_usuario

    UNION ALL

    SELECT dd.id_lote, CAST(o.fecha_creacion AS DATETIME2(0)), N'Devolucion',
           -SUM(dd.cantidad_devolver), NULL, o.id_usuario
    FROM dbo.TBL_DETALLE_DEVOLUCION AS dd
    INNER JOIN dbo.TBL_ORDENES_DEVOLUCION AS o ON o.id_devolucion = dd.id_devolucion
    WHERE o.estado_orden = N'Completada'
    GROUP BY dd.id_lote, o.id_devolucion, o.fecha_creacion, o.id_usuario

    UNION ALL

    SELECT l.id_lote, DATEADD(DAY, -50, CAST(GETDATE() AS DATETIME2(0))), N'Baja',
           -10, N'Retiro sanitario', u.id_usuario
    FROM dbo.TBL_LOTES AS l
    CROSS JOIN dbo.TBL_USUARIOS AS u
    WHERE l.numero_lote = N'LOR-AGOT-001'
      AND u.nombre_usuario = N'admin_prueba'
),
movimientos AS
(
    SELECT l.id_lote, CAST(l.fecha_ingreso AS DATETIME2(0)) AS fecha_hora, N'Ingreso' AS tipo,
           l.stock_actual - COALESCE((SELECT SUM(s.unidades) FROM salidas AS s WHERE s.id_lote = l.id_lote), 0) AS unidades,
           CAST(NULL AS NVARCHAR(30)) AS motivo, u.id_usuario
    FROM dbo.TBL_LOTES AS l
    CROSS JOIN dbo.TBL_USUARIOS AS u
    WHERE u.nombre_usuario = N'admin_prueba'

    UNION ALL

    SELECT id_lote, fecha_hora, tipo, unidades, motivo, id_usuario
    FROM salidas
)
INSERT INTO dbo.TBL_MOVIMIENTOS_LOTE
    (id_lote, fecha_hora, tipo, unidades, stock_resultante,
     costo_unitario, motivo, id_usuario)
SELECT m.id_lote, m.fecha_hora, m.tipo, m.unidades,
       SUM(m.unidades) OVER (
           PARTITION BY m.id_lote
           ORDER BY m.fecha_hora ROWS UNBOUNDED PRECEDING),
       l.costo_unitario, m.motivo, m.id_usuario
FROM movimientos AS m
INNER JOIN dbo.TBL_LOTES AS l ON l.id_lote = m.id_lote
ORDER BY m.fecha_hora, m.id_lote;

COMMIT TRANSACTION;

PRINT 'Datos de prueba cargados correctamente.';
