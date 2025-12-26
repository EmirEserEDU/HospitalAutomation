using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.Pages
{
    public class PolyclinicsPage : UserControl
    {
        private Label _lblWelcome;

        public PolyclinicsPage()
        {
            this.BackColor = Color.Green;
            InitializeUI();
        }

        public void InitializeUI()
        {
            _lblWelcome = new Label();
            _lblWelcome.Text = "Welcome to the Polyclinics Page!";
            _lblWelcome.AutoSize = true;
            this.Controls.Add(_lblWelcome);
        }
    }
}
