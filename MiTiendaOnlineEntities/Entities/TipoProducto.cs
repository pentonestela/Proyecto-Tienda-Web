using System;
using System.Collections.Generic;

namespace MiTiendaOnlineEntities.Entities;

public partial class TipoProducto
{
    public int IdTipoProducto { get; set; }

    public string? TipoProducto1 { get; set; }

    public virtual ICollection<Producto> Productos { get; } = new List<Producto>();
}
