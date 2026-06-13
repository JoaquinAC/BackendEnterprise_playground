using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackendLab.Domain.Seguridad
{
    internal class Permisos
    {
        public Guid PermisosID { get; private set; } // PK

        public string Name { get; private set; } = string.Empty;

        public ICollection<RolPermisos> RolPermisos { get; private set; }
            = new List<RolPermisos>();

        public void ChangeName(string newName)
        {
            Name = newName;
        }

        private Permisos()
        {
        }

        public Permisos(
            string name
            )
        {
            PermisosID = Guid.NewGuid();
            Name = name;
        }
    }



}
