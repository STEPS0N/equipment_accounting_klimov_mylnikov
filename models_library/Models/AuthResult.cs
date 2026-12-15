using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace models_library.Models
{
    public class AuthResult
    {
        public int UserId { get; set; }
        public string? FullName { get; set; }
        public string? Role { get; set; }
    }
}
