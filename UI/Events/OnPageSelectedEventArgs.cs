using Entities.Dtos.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.Events
{
    public class PageSelectedEventArgs : EventArgs
    {
        public UserControl SelectedPage { get; set; }
    }
}
