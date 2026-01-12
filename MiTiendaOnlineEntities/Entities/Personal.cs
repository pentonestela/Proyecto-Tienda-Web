using System;
using System.Collections.Generic;

namespace MiTiendaOnlineEntities.Entities;

public partial class Personal
{
    public int IdPersonal { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public string Sexo { get; set; } = null!;

    public int? IdJefe { get; set; }

    public virtual Personal? IdJefeNavigation { get; set; }

    public virtual ICollection<Personal> InverseIdJefeNavigation { get; } = new List<Personal>();

    public virtual ICollection<PersonalProducto> PersonalProductos { get; } = new List<PersonalProducto>();

    public virtual PersonalTelefono? PersonalTelefono { get; set; }

    public virtual ICollection<Usuario> Usuarios { get; } = new List<Usuario>();

    public virtual ICollection<Permiso> IdPermisos { get; } = new List<Permiso>();
}
