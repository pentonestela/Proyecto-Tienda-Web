using System;
using System.Collections.Generic;

namespace MiTiendaOnlineEntities.Entities;

public partial class Usuario
{
    public string Correo { get; set; } = null!;

    public int IdPersonal { get; set; }

    public string Nombre { get; set; } = null!;

    public string Contraseña { get; set; } = null!;

    public virtual Personal IdPersonalNavigation { get; set; } = null!;
}
