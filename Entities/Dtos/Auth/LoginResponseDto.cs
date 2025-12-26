using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Dtos.Auth
{
    public class LoginResponseDto
    {
        public UserInfoDto User { get; set; } = new UserInfoDto();
        public string Message { get; set; } = string.Empty;
        public bool Success { get; set; }
    }
}
