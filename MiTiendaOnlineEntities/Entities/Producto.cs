using System;
using System.Collections.Generic;

namespace MiTiendaOnlineEntities.Entities;

public partial class Producto
{
    public int IdProducto { get; set; }

    public decimal? MonedaNacional { get; set; }

    public decimal? Divisa { get; set; }

    public bool? Imagen { get; set; }

    public DateTime? FechaEntrada { get; set; }

    public string? Descripcion { get; set; }

    public int IdTipoProducto { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual TipoProducto IdTipoProductoNavigation { get; set; } = null!;
}
