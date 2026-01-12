using System;
using System.Collections.Generic;

namespace MiTiendaOnlineEntities.Entities;

public partial class Permiso
{
    public int IdPermiso { get; set; }

    public string NombrePermiso { get; set; } = null!;

    public virtual ICollection<Personal> IdPersonals { get; } = new List<Personal>();
}
