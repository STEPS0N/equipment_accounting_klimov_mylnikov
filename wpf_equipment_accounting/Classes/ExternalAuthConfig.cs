using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wpf_equipment_accounting.Classes
{
    public static class ExternalAuthConfig
    {
        //public static string BaseUrl { get; set; } = "http://10.111.66.32:5150";
        public static string BaseUrl { get; set; } = "http://localhost:5101";
        public static string EmployeeEndpoint { get; set; } = "/api/integration/employee";
        public static string EmployeesEndpoint { get; set; } = "/api/Employees";
        //public static string RoomsBaseUrl { get; set; } = "http://10.111.66.32:5001";
        public static string RoomsBaseUrl { get; set; } = "http://localhost:5101";
        public static string RoomsEndpoint { get; set; } = "/api/Rooms";

        public static string BuildUrl(string endpoint)
        {
            var basePart = (BaseUrl ?? string.Empty).Trim().TrimEnd('/');
            var pathPart = (endpoint ?? string.Empty).Trim();
            if (!pathPart.StartsWith("/"))
                pathPart = "/" + pathPart;
            return basePart + pathPart;
        }

        public static string BuildRoomsUrl()
        {
            var basePart = (RoomsBaseUrl ?? string.Empty).Trim().TrimEnd('/');
            var pathPart = (RoomsEndpoint ?? string.Empty).Trim();
            if (!pathPart.StartsWith("/"))
                pathPart = "/" + pathPart;
            return basePart + pathPart;
        }
    }
}
