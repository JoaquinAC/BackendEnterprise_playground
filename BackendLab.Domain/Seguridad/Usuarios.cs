using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackendLab.Domain.Seguridad
{
    internal class User
    {
        // UserID , es un ID segundario pero usado de Pk
        // LA BD tendra su id correlativo comun y corriente 
        // Guid es común en sistemas distribuidos.
        public Guid UserId { get; private set; } // PK

        public string Username { get; private set; } = string.Empty;

        public string Email { get; private set; } = string.Empty;

        public string PasswordHash { get; private set; } = string.Empty;

        public bool IsActive { get; private set; }

        public DateTime CreatedAt { get; private set; }

        /*
            Relación 1:N

            Un usuario puede tener muchos RefreshTokens.

            Users (1) -----> (N) RefreshTokens
        */
        public ICollection<RefreshToken> RefreshTokens { get; private set; }
            = new List<RefreshToken>();


        /*
            Relación 1:N

            Un usuario puede tener muchos registros
            de auditoría.

            Users (1) -----> (N) AuditLogs
        */
        public ICollection<AuditLog> AuditLogs { get; private set; }
            = new List<AuditLog>();


        /*
            Relación 1:N

            Un usuario puede tener múltiples registros
            en UserRoles.

            Users (1) -----> (N) UserRoles
        */
        public ICollection<UserRole> UserRoles { get; private set; }
            = new List<UserRole>();


        /*
            Relación 1:1

            Un usuario tiene un único Agent.

            Users (1) -----> (1) Agent
        */
        public Agent? Agent { get; private set; }

        // =====================================================
        // CONSTRUCTORES
        // =====================================================

        private User()  // Private para evitar que se modifique 
        {
            // EF Core necesita un constructor vacío , para que cuando traiga datos de la tabla , pueda armar su rompecabezas atraves de instancias.
        }

        public User(
            string username,
            string email,
            string passwordHash)
        {
            UserId = Guid.NewGuid();
            Username = username;
            Email = email;
            PasswordHash = passwordHash;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }

        // =====================================================
        // MÉTODOS DE DOMINIO - DE SEGURIDAD PARA EL SET
        // =====================================================

        public void ChangeEmail(string newEmail)
        {
            Email = newEmail;
        }

        public void ChangePassword(string newPasswordHash)
        {
            PasswordHash = newPasswordHash;
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        public void Activate()
        {
            IsActive = true;
        }
    }
}
