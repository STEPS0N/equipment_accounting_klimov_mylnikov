using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace wpf_equipment_accounting.Classes
{
    public static class SessionContext
    {
        public static int? CurrentUserId =>
            Application.Current?.Properties["CurrentUserId"] is int id ? id : null;

        public static string CurrentUserName =>
            Application.Current?.Properties["CurrentUserName"]?.ToString() ?? "Пользователь";

        public static string CurrentUserRole =>
            Application.Current?.Properties["CurrentUserRole"]?.ToString() ?? "MOL";

        public static bool IsAdmin =>
            string.Equals(CurrentUserRole, "Admin", StringComparison.OrdinalIgnoreCase);

        public static int? CurrentMolId
        {
            get
            {
                if (Application.Current?.Properties["CurrentEmployeeId"] is int empId)
                    return empId;

                return CurrentUserId;
            }
        }

        public static void SetSession(int? userId, string? fullName, string? role, int? employeeId = null)
        {
            Application.Current.Properties["CurrentUserId"] = userId;
            Application.Current.Properties["CurrentUserName"] = fullName;
            Application.Current.Properties["CurrentUserRole"] = role;
            Application.Current.Properties["CurrentEmployeeId"] = employeeId ?? userId;
        }

        public static void Clear()
        {
            Application.Current?.Properties.Remove("CurrentUserId");
            Application.Current?.Properties.Remove("CurrentUserName");
            Application.Current?.Properties.Remove("CurrentUserRole");
            Application.Current?.Properties.Remove("CurrentEmployeeId");
        }
    }
}
