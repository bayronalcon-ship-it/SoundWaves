using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Encodings.Web;

public static class TiendaService
{
    public class CategoriaItem
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public bool Activo { get; set; } = true;
    }

    public class MarcaItem
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string PaisOrigen { get; set; } = "";
    }

    public class ProductoItem
    {
        public int Id { get; set; }
        public string SKU { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Marca { get; set; } = "";
        public string Categoria { get; set; } = "";
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string PaisOrigen { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public string Especificaciones { get; set; } = "";
        public string ImagenUrl { get; set; } = "";
        public bool Activo { get; set; } = true;
        public int VentasAcumuladas { get; set; } = 0;
    }

    public class CarritoItem
    {
        public ProductoItem Producto { get; set; } = new();
        public int Cantidad { get; set; }
        public decimal Subtotal => Producto.Precio * Cantidad;
    }

    public class OrdenCompra
    {
        public string NumeroOrden { get; set; } = "";
        public DateTime Fecha { get; set; }
        public string ClienteNombre { get; set; } = "";
        public string NitCi { get; set; } = "";
        public string Correo { get; set; } = "";
        public string Ciudad { get; set; } = "";
        public string Direccion { get; set; } = "";
        public string MetodoPago { get; set; } = "";
        public string EstadoPedido { get; set; } = "Pendiente"; // Pendiente | Enviado | Entregado
        public List<CarritoItem> Detalles { get; set; } = new();
        public decimal SubtotalNeto { get; set; }
        public decimal ImpuestoIVA { get; set; }
        public decimal TotalPagado { get; set; }
    }

    public static List<CategoriaItem> Categorias { get; set; } = new();
    public static List<MarcaItem> Marcas { get; set; } = new();
    public static List<ProductoItem> Inventario { get; set; } = new();
    public static List<CarritoItem> Carrito { get; set; } = new();
    public static List<OrdenCompra> Pedidos { get; set; } = new();

    public static DateTime UltimaSemillaEjecutada { get; set; } = DateTime.Now;

    // Constructor estático: ejecuta el Data Seeding automáticamente al iniciar la aplicación
    static TiendaService()
    {
        EjecutarDataSeeding();
    }

    public static void EjecutarDataSeeding()
    {
        Categorias = new List<CategoriaItem>
        {
            new CategoriaItem { Id = 1, Nombre = "Guitarras", Descripcion = "Guitarras eléctricas, acústicas y bajos de precisión profesional", Activo = true },
            new CategoriaItem { Id = 2, Nombre = "Amplificadores", Descripcion = "Cabezales y combos valvulares, digitales y gabinetes de escenario", Activo = true },
            new CategoriaItem { Id = 3, Nombre = "Pedales & Efectos", Descripcion = "Pedaleras multiefectos, procesadores digitales y stompboxes analógicos", Activo = true },
            new CategoriaItem { Id = 4, Nombre = "Estudio & Audio", Descripcion = "Micrófonos de condensador/dinámicos, interfaces USB-C y monitores", Activo = true }
        };

        Marcas = new List<MarcaItem>
        {
            new MarcaItem { Id = 1, Nombre = "Fender", PaisOrigen = "Estados Unidos" },
            new MarcaItem { Id = 2, Nombre = "Gibson", PaisOrigen = "Estados Unidos" },
            new MarcaItem { Id = 3, Nombre = "Marshall", PaisOrigen = "Reino Unido" },
            new MarcaItem { Id = 4, Nombre = "BOSS", PaisOrigen = "Japón" },
            new MarcaItem { Id = 5, Nombre = "SHURE", PaisOrigen = "Estados Unidos" },
            new MarcaItem { Id = 6, Nombre = "YAMAHA", PaisOrigen = "Japón" }
        };

        Inventario = new List<ProductoItem>
        {
            new ProductoItem {
                Id = 1, SKU = "GTR-FND-001", Nombre = "Stratocaster Player Series", Marca = "Fender", Categoria = "Guitarras",
                Precio = 6500m, Stock = 12, PaisOrigen = "México / EE.UU.", Activo = true, VentasAcumuladas = 14,
                Descripcion = "Guitarra eléctrica icónica con cuerpo de aliso y tres pastillas Player Series Alnico 5 Single-Coil.",
                Especificaciones = "Mástil de Arce perfil Modern C | 22 trastes Medium Jumbo | Puente trémolo de 2 puntos",
                ImagenUrl = "https://images.unsplash.com/photo-1516924962500-2b4b3b99ea02?q=80&w=600"
            },
            new ProductoItem {
                Id = 2, SKU = "GTR-GIB-002", Nombre = "Les Paul Standard '60s", Marca = "Gibson", Categoria = "Guitarras",
                Precio = 18500m, Stock = 4, PaisOrigen = "Estados Unidos", Activo = true, VentasAcumuladas = 6,
                Descripcion = "Construcción clásica en caoba maciza con tapa de arce figurado AA y pastillas Burstbucker 61.",
                Especificaciones = "Mástil SlimTaper años 60 | Diapasón de Palo de Rosa | Capacitores Orange Drop",
                ImagenUrl = "https://images.unsplash.com/photo-1510915361894-db8b60106cb1?q=80&w=600"
            },
            new ProductoItem {
                Id = 3, SKU = "PED-BOS-003", Nombre = "Pedalera Multiefectos ME-90", Marca = "BOSS", Categoria = "Pedales & Efectos",
                Precio = 3200m, Stock = 8, PaisOrigen = "Japón", Activo = true, VentasAcumuladas = 19,
                Descripcion = "Procesador multiefectos todo en uno con modelos de amplificador AIRD y carga de IRs de gabinete.",
                Especificaciones = "Conversión AD/DA de 24 bits y 48 kHz | 8 pulsadores de pie | Interfaz USB-C integrada",
                ImagenUrl = "https://images.unsplash.com/photo-1598488035139-bdbb2231ce04?q=80&w=600"
            },
            new ProductoItem {
                Id = 4, SKU = "AMP-MSH-004", Nombre = "Amplificador DSL40CR Tubos", Marca = "Marshall", Categoria = "Amplificadores",
                Precio = 7500m, Stock = 3, PaisOrigen = "Reino Unido", Activo = true, VentasAcumuladas = 9,
                Descripcion = "Combo valvular de 40W con altavoz Celestion V-Type de 12 pulgadas y reverb digital de estudio.",
                Especificaciones = "4 válvulas ECC83 en preamplificador y 2 EL34 en potencia | 2 canales conmutables",
                ImagenUrl = "https://images.unsplash.com/photo-1546435770-a3e426bf472b?q=80&w=600"
            },
            new ProductoItem {
                Id = 5, SKU = "AUD-SHU-005", Nombre = "Micrófono Vocal Dinámico SM58", Marca = "SHURE", Categoria = "Estudio & Audio",
                Precio = 950m, Stock = 25, PaisOrigen = "Estados Unidos", Activo = true, VentasAcumuladas = 32,
                Descripcion = "Estándar mundial para voces en vivo y grabación en estudio con patrón polar cardioide uniforme.",
                Especificaciones = "Respuesta en frecuencia de 50 a 15,000 Hz | Filtro antipop integrado | Conexión XLR",
                ImagenUrl = "https://images.unsplash.com/photo-1590602847861-f357a9332bbc?q=80&w=600"
            },
            new ProductoItem {
                Id = 6, SKU = "GTR-YMH-006", Nombre = "Pacifica 112V HSS", Marca = "YAMAHA", Categoria = "Guitarras",
                Precio = 2800m, Stock = 15, PaisOrigen = "Indonesia / Japón", Activo = true, VentasAcumuladas = 21,
                Descripcion = "Guitarra sumamente versátil con configuración HSS (Humbucker + 2 Single-Coil) y función Push-Pull.",
                Especificaciones = "Cuerpo de Aliso | Pastillas Alnico V | Bloque de trémolo vintage pesado",
                ImagenUrl = "https://images.unsplash.com/photo-1525201548942-d8732f6617a0?q=80&w=600"
            },
            new ProductoItem {
                Id = 7, SKU = "AUD-FOC-007", Nombre = "Interfaz Studio 2i2 (4ta Gen)", Marca = "SHURE", Categoria = "Estudio & Audio",
                Precio = 1950m, Stock = 2, PaisOrigen = "Reino Unido", Activo = true, VentasAcumuladas = 17,
                Descripcion = "Interfaz de estudio de 2 entradas y 2 salidas con preamplificadores de ultra bajo ruido y modo Air.",
                Especificaciones = "Rango dinámico de 120 dB | Auto Gain y Clip Safe | Alimentación Phantom +48V",
                ImagenUrl = "https://images.unsplash.com/photo-1598653222000-6b7b7a552625?q=80&w=600"
            },
            new ProductoItem {
                Id = 8, SKU = "AMP-FND-008", Nombre = "Tone Master Twin Reverb", Marca = "Fender", Categoria = "Amplificadores",
                Precio = 9200m, Stock = 0, PaisOrigen = "Estados Unidos", Activo = true, VentasAcumuladas = 5,
                Descripcion = "Amplificador profesional con potencia de modelado digital que emula fielmente el circuito valvular Twin.",
                Especificaciones = "2 altavoces Jensen N-12K de neodimio | Atenuador de potencia de 6 niveles | Salida XLR",
                ImagenUrl = "https://images.unsplash.com/photo-1511671782779-c97d3d27a1d4?q=80&w=600"
            },
            new ProductoItem {
                Id = 9, SKU = "PED-BOS-009", Nombre = "Delay Digital DD-8", Marca = "BOSS", Categoria = "Pedales & Efectos",
                Precio = 1450m, Stock = 10, PaisOrigen = "Japón", Activo = true, VentasAcumuladas = 11,
                Descripcion = "El pedal compacto de delay más amplio y versátil con 11 modos digitales, analógicos y shimmer.",
                Especificaciones = "Hasta 10 segundos de retardo + Looper de 40s | Entradas y salidas estéreo reales",
                ImagenUrl = "https://images.unsplash.com/photo-1514525253161-7a46d19cd819?q=80&w=600"
            }
        };

        var ahora = DateTime.Now;

        // Data Seeding de Órdenes distribuidas por HOY, ESTA SEMANA, ESTE MES y ESTE AÑO
        Pedidos = new List<OrdenCompra>
        {
            // 1. Orden de HOY
            CrearOrdenSemilla("SW-HOY-9104", ahora.AddHours(-2), "Valeria Rojas Salazar", "6748291", "valeria.rojas@outlook.com", "La Paz", "Calle 21 de Calacoto #1045", "Código QR Simple (Banca Móvil)", "Pendiente",
                new List<CarritoItem> { new CarritoItem { Producto = Inventario[5], Cantidad = 1 }, new CarritoItem { Producto = Inventario[4], Cantidad = 1 } }),

            // 2. Orden de ESTA SEMANA (hace 3 días)
            CrearOrdenSemilla("SW-SEM-7390", ahora.AddDays(-3), "Estudio Acústico Andino S.R.L.", "1029485022", "contacto@acusticoandino.bo", "Cochabamba", "Av. América esq. Libertador #890", "Tarjeta de Débito / Crédito", "Enviado",
                new List<CarritoItem> { new CarritoItem { Producto = Inventario[3], Cantidad = 1 }, new CarritoItem { Producto = Inventario[6], Cantidad = 1 } }),

            // 3. Orden de ESTA SEMANA (hace 5 días)
            CrearOrdenSemilla("SW-SEM-4821", ahora.AddDays(-5), "Carlos Eduardo Mendoza", "4829104015", "cmendoza@gmail.com", "Santa Cruz", "Av. Cristo Redentor, 3er Anillo #410", "Código QR Simple (Banca Móvil)", "Entregado",
                new List<CarritoItem> { new CarritoItem { Producto = Inventario[0], Cantidad = 1 }, new CarritoItem { Producto = Inventario[2], Cantidad = 1 } }),

            // 4. Orden de ESTE MES (hace 18 días)
            CrearOrdenSemilla("SW-MES-3312", ahora.AddDays(-18), "Academia Musical Orfeo", "309481029", "direccion@orfeobolivia.com", "La Paz", "Av. 6 de Agosto #2190, Sopocachi", "Tarjeta de Débito / Crédito", "Entregado",
                new List<CarritoItem> { new CarritoItem { Producto = Inventario[1], Cantidad = 1 } }),

            // 5. Orden de ESTE AÑO (hace 75 días)
            CrearOrdenSemilla("SW-ANO-1089", ahora.AddDays(-75), "Rodrigo Paz Campero", "5920184", "rpaz@musik.bo", "Tarija", "Calle Madrid #340, Zona Centro", "Código QR Simple (Banca Móvil)", "Entregado",
                new List<CarritoItem> { new CarritoItem { Producto = Inventario[0], Cantidad = 2 }, new CarritoItem { Producto = Inventario[8], Cantidad = 2 } })
        };

        UltimaSemillaEjecutada = DateTime.Now;
    }

    private static OrdenCompra CrearOrdenSemilla(string numero, DateTime fecha, string cliente, string nit, string correo, string ciudad, string dir, string pago, string estado, List<CarritoItem> items)
    {
        decimal total = items.Sum(i => i.Subtotal);
        return new OrdenCompra
        {
            NumeroOrden = numero,
            Fecha = fecha,
            ClienteNombre = cliente,
            NitCi = nit,
            Correo = correo,
            Ciudad = ciudad,
            Direccion = dir,
            MetodoPago = pago,
            EstadoPedido = estado,
            Detalles = items,
            SubtotalNeto = Math.Round(total * 0.87m, 2),
            ImpuestoIVA = Math.Round(total * 0.13m, 2),
            TotalPagado = total
        };
    }

    public static int TotalUnidadesCarrito => Carrito.Sum(i => i.Cantidad);
    public static decimal TotalCarrito => Carrito.Sum(i => i.Subtotal);
    public static decimal SubtotalSinIVA => Math.Round(TotalCarrito * 0.87m, 2);
    public static decimal MontoIVA => Math.Round(TotalCarrito * 0.13m, 2);

    public static bool AgregarAlCarrito(ProductoItem prod, int cantidad, out string mensaje)
    {
        var prodReal = Inventario.FirstOrDefault(p => p.Id == prod.Id);
        if (prodReal == null || !prodReal.Activo || prodReal.Stock <= 0)
        {
            mensaje = $"El producto '{prod.Nombre}' no se encuentra disponible actualmente.";
            return false;
        }

        var itemExistente = Carrito.FirstOrDefault(c => c.Producto.Id == prodReal.Id);
        int cantidadFinal = (itemExistente?.Cantidad ?? 0) + cantidad;

        if (cantidadFinal > prodReal.Stock)
        {
            mensaje = $"Stock insuficiente. Solo quedan {prodReal.Stock} unidades disponibles de '{prodReal.Nombre}'.";
            return false;
        }

        if (itemExistente != null)
        {
            itemExistente.Producto = prodReal;
            itemExistente.Cantidad = cantidadFinal;
        }
        else
        {
            Carrito.Add(new CarritoItem { Producto = prodReal, Cantidad = cantidad });
        }

        mensaje = $"¡Se agregó {cantidad}x '{prodReal.Nombre}' al carrito correctamente!";
        return true;
    }

    public static bool ModificarCantidad(int productoId, int nuevaCantidad, out string error)
    {
        error = "";
        var item = Carrito.FirstOrDefault(c => c.Producto.Id == productoId);
        if (item == null) return false;

        if (nuevaCantidad <= 0)
        {
            Carrito.Remove(item);
            return true;
        }

        var prodEnBd = Inventario.FirstOrDefault(p => p.Id == productoId);
        int stockMax = prodEnBd?.Stock ?? item.Producto.Stock;

        if (nuevaCantidad > stockMax)
        {
            error = $"Validación de Stock: No puedes superar el stock máximo en almacén ({stockMax} uds.) para {item.Producto.Nombre}.";
            return false;
        }

        item.Cantidad = nuevaCantidad;
        return true;
    }

    public static void EliminarItem(int productoId)
    {
        var item = Carrito.FirstOrDefault(c => c.Producto.Id == productoId);
        if (item != null) Carrito.Remove(item);
    }

    public static OrdenCompra? ProcesarCheckout(string cliente, string nit, string correo, string ciudad, string direccion, string metodoPago, out string error)
    {
        error = "";
        if (!Carrito.Any())
        {
            error = "El carrito está vacío.";
            return null;
        }

        foreach (var item in Carrito)
        {
            var prodEnBd = Inventario.FirstOrDefault(p => p.Id == item.Producto.Id);
            if (prodEnBd == null || !prodEnBd.Activo || prodEnBd.Stock < item.Cantidad)
            {
                error = $"Error de concurrencia: El producto {item.Producto.Nombre} ya no cuenta con stock suficiente en almacén.";
                return null;
            }
        }

        foreach (var item in Carrito)
        {
            var prodEnBd = Inventario.First(p => p.Id == item.Producto.Id);
            prodEnBd.Stock -= item.Cantidad;
            prodEnBd.VentasAcumuladas += item.Cantidad;
        }

        var nuevaOrden = new OrdenCompra
        {
            NumeroOrden = $"SW-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}",
            Fecha = DateTime.Now,
            ClienteNombre = HtmlEncoder.Default.Encode(cliente),
            NitCi = HtmlEncoder.Default.Encode(nit),
            Correo = correo,
            Ciudad = ciudad,
            Direccion = HtmlEncoder.Default.Encode(direccion),
            MetodoPago = metodoPago,
            EstadoPedido = "Pendiente",
            Detalles = Carrito.Select(c => new CarritoItem { Producto = c.Producto, Cantidad = c.Cantidad }).ToList(),
            SubtotalNeto = SubtotalSinIVA,
            ImpuestoIVA = MontoIVA,
            TotalPagado = TotalCarrito
        };

        Pedidos.Insert(0, nuevaOrden);
        Carrito.Clear();
        return nuevaOrden;
    }
}