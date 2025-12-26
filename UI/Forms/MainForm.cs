using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI.Pages;

namespace UI.Forms
{
    public class MainForm : Form
    {
        private readonly MainPage _mainPage;

        public MainForm(MainPage mainPage)
        {
            this.Text = "Hastane Otomasyonu";
            
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterScreen;

            _mainPage = mainPage;
            _mainPage.Dock = DockStyle.Fill;

            this.Controls.Add(_mainPage);
        }
    }
}
