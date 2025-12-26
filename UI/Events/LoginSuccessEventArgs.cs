using Entities.Dtos.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.Events
{
    public class LoginSuccessEventArgs : EventArgs
    {
        public UserInfoDto User { get; set; }
    }
}
