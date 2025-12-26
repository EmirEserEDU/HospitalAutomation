using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.Pages
{
    public class UsersPage : UserControl
    {
        private Label _lblWelcome;

        public UsersPage()
        {
            this.BackColor = Color.Red;
            InitializeUI();
        }

        public void InitializeUI()
        {
            _lblWelcome = new Label();
            _lblWelcome.Text = "Welcome to the Users Page!";
            _lblWelcome.AutoSize = true;

            this.Controls.Add(_lblWelcome);
        }
    }
}
