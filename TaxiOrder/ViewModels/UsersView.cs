using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaxiOrder.Models;

namespace TaxiOrder.ViewModels
{
    public class UsersView
    {
        public ICollection<User> Users { get; set; }
        public List<IdentityRole<Guid>> AllRoles { get; set; }
        public IList<string> UserRoles { get; set; }
        public PageView PageView { get; set; }
    }
}
