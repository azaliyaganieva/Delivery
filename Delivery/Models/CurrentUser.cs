using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Models
{
   
        public class CurrentUser
        {
            public static int UserID { get; set; }
            public static string FirstName { get; set; }
            public static string RoleName { get; set; }
            public static int RoleID { get; set; }
        }
    
}
