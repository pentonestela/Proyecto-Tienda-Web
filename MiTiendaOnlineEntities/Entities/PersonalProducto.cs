using System;
using System.Collections.Generic;
namespace MiTiendaOnlineEntities.Entities;

public partial class PersonalProducto
{
    public int IdPersonal { get; set; }

    public int IdProducto { get; set; }

    public virtual Personal IdPersonalNavigation { get; set; } = null!;
}
