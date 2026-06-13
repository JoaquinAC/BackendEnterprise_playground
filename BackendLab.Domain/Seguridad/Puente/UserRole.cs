using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackendLab.Domain.Seguridad.Puente
{
    internal class UserRole
    {
        // FK hacia Users
        public Guid UserId { get; private set; }

        // FK hacia Roles
        public int RoleId { get; private set; }

        // Propiedades de navegación - para no solo tener los ids de referencias si no tambien el registro cacheado
        public User User { get; private set; } = null!;

        public Roles Role { get; private set; } = null!;

        private UserRole()
        {
            // Required by EF Core
        }

        public UserRole(Guid userId, int roleId)
        {
            UserId = userId;
            RoleId = roleId;
        }
    }
}
