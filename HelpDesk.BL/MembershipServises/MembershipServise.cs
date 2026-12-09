using System;
using System.Collections.Generic;
using System.Linq;

namespace HelpDesk.BL.MembershipServises
{
    public class MembershipServise
    {
        private readonly HelpDesk.Db.Giza _context;
        private readonly HelpDesk.Db.Membership.Con_GIZA _con_Gza;


        public MembershipServise(HelpDesk.Db.Giza context , HelpDesk.Db.Membership.Con_GIZA  con_GIZA)
        {
            _context = context;
            _con_Gza = con_GIZA;
        }

        public List<HelpDesk.Db.Membership.aspnet_Users> GetAllUsers()
        {
            return _con_Gza.aspnet_Users.ToList();
        }

        public List<HelpDesk.Db.aspnet_Roles> GetAllRoles()
        {
            return _context.aspnet_Roles.ToList();
        }

        public List<HelpDesk.Db.aspnet_Applications> GetApplications()
        {
            return _context.aspnet_Applications.ToList();
        }

        public Guid CreateRole(Guid applicationId, string roleName, string loweredRoleName, string description)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var newRole = new HelpDesk.Db.aspnet_Roles
                    {
                        ApplicationId = applicationId,
                        RoleId = Guid.NewGuid(),
                        RoleName = roleName,
                        LoweredRoleName = loweredRoleName,
                        Description = description,
                    };
                    _context.aspnet_Roles.Add(newRole);
                    _context.SaveChanges();

                    transaction.Commit();
                    return newRole.RoleId;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public string GetUserRole(string username)
        {
            var user = _context.aspnet_Users.Include("aspnet_Roles")
                                            .FirstOrDefault(u => u.UserName == username);
            if (user == null)
            {
                return null;
            }

            var role = user.aspnet_Roles.Select(r => r.RoleName).FirstOrDefault();
            return role;
        }

        public List<string> GetUserRoles(string username)
        {
            var user = _context.aspnet_Users.Include("aspnet_Roles")
                                            .FirstOrDefault(u => u.UserName == username);
            if (user == null)
            {
                return new List<string>();
            }

            var roles = user.aspnet_Roles.Select(r => r.RoleName).ToList();
            return roles;
        }
    }
}