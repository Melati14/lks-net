using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LKS_NET
{
    public static class UserSession
    {
        // Properti ini akan diisi saat proses Login berhasil 
        public static int CurrentUserID { get; set; }
        public static string CurrentUsername { get; set; }
        public static string CurrentUserRole { get; set; }
    }
}
