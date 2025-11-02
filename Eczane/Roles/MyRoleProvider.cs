using Eczane.Context;
using System;
using System.Linq;
using System.Web.Security;

namespace Eczane.Roles
{
    public class MyRoleProvider : RoleProvider
    {
        public override string[] GetRolesForUser(string username)
        {
            using (var context = new EczaneContext())
            {
                var kullanici = context.Kullanicilar
                    .Include("Rol")
                    .FirstOrDefault(x => x.Email == username);

                if (kullanici != null)
                {
                    return new[] { kullanici.Rol.RolAd }; // Örn: "Admin"
                }

                return new string[] { };
            }
        }

        public override bool IsUserInRole(string username, string roleName)
        {
            using (var context = new EczaneContext())
            {
                var kullanici = context.Kullanicilar
                    .Include("Rol")
                    .FirstOrDefault(x => x.Email == username);

                return kullanici != null && kullanici.Rol.RolAd == roleName;
            }
        }

        public override void CreateRole(string roleName) => throw new NotImplementedException();
        public override bool RoleExists(string roleName) => throw new NotImplementedException();
        public override void AddUsersToRoles(string[] usernames, string[] roleNames) => throw new NotImplementedException();
        public override string[] GetUsersInRole(string roleName) => throw new NotImplementedException();
        public override string[] GetAllRoles() => throw new NotImplementedException();
        public override void RemoveUsersFromRoles(string[] usernames, string[] roleNames) => throw new NotImplementedException();

        public override bool DeleteRole(string roleName, bool throwOnPopulatedRole) => throw new NotImplementedException();

        public override string[] FindUsersInRole(string roleName, string usernameToMatch) => throw new NotImplementedException();

        public override string ApplicationName { get; set; }
    }
}
