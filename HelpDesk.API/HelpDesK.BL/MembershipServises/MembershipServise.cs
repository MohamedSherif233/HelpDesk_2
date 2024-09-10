using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.BL.MembershipServises
{
    public class MembershipServise
    {
        private readonly HelpDesk.DAL.HelpDesk_DbContext _context;
        public MembershipServise(HelpDesk.DAL.HelpDesk_DbContext context)
        {
            _context = context;
        }

        //public List<HelpDesk.CORE.aspnet_Users> GetAllUsers()
        //{
        //    return _context.aspnet_Users.ToList();
        //}

        //public List<HelpDesk.CORE.aspnet_Roles> GetAllRoles()
        //{
        //    return _context.aspnet_Roles.ToList();
        //}
        //public List<HelpDesk.CORE.aspnet_Applications> GetApplications()
        //{
        //    return _context.aspnet_Applications.ToList();
        //}
        //public Guid CreateRole(Guid applicationId, string roleName, string loweredRoleName, string description)
        //{
        //    using (var transaction = _context.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            var newRole = new HelpDesk.CORE.aspnet_Roles
        //            {
        //                ApplicationId = applicationId,
        //                RoleId = Guid.NewGuid(),
        //                RoleName = roleName,
        //                LoweredRoleName = loweredRoleName,
        //                Description = description,
        //            };
        //            _context.aspnet_Roles.Add(newRole);
        //            _context.SaveChanges();

        //            transaction.Commit();
        //            return newRole.RoleId;
        //        }
        //        catch (Exception)
        //        {
        //            transaction.Rollback();
        //            throw;
        //        }

        //    }
        //}

        //// Updated method to get the user's role
        //public string GetUserRole(string username)
        //{
        //    // Retrieve the user based on the username
        //    var user = _context.aspnet_Users.Include("aspnet_Roles")
        //                                    .FirstOrDefault(u => u.UserName == username);
        //    if (user == null)
        //    {
        //        return null;
        //    }

        //    // Get the role name from the user's roles
        //    var role = user.aspnet_Roles.Select(r => r.RoleName).FirstOrDefault();
        //    return role;
        //}

        //public List<string> GetUserRoles(string username)
        //{
        //    // Retrieve the user based on the username
        //    var user = _context.aspnet_Users.Include("aspnet_Roles")
        //                                    .FirstOrDefault(u => u.UserName == username);
        //    if (user == null)
        //    {
        //        return new List<string>();
        //    }

        //    // Get all role names associated with the user
        //    var roles = user.aspnet_Roles.Select(r => r.RoleName).ToList();
        //    return roles;
        //}

    }
}
