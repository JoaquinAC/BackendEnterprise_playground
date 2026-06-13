using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackendLab.Domain.Seguridad
{
    internal class Roles
    {
        public Guid RoleId { get; private set; } // PK

        public string Name { get; private set; } = string.Empty;

        public ICollection<UsuarioRoles> UsuarioRoles { get; private set; }
            = new List<UsuarioRoles>();

        public ICollection<RolPermisos> RolPermisos { get; private set; }
            = new List<RolPermisos>();


        public void ChangeName(string newName)
        {
            Name = newName;
        }

        private Roles()
        {   
        }   

        public Roles(
            string name
            )
        {
            RoleId = Guid.NewGuid();
            Name = name;
        }

    }
}
