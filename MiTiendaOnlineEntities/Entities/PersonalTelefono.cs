using System;
using System.Collections.Generic;

namespace MiTiendaOnlineEntities.Entities;

public partial class PersonalTelefono
{
    public int IdPersonal { get; set; }

    public string? Telefono { get; set; }

    public virtual Personal IdPersonalNavigation { get; set; } = null!;
}
