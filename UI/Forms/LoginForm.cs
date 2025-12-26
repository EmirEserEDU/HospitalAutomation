using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI.Infrastructure;
using UI.Pages;

using Business.Abstract;
using Entities.Dtos.Auth;
using UI.Events;
using UI.Factories.Abstract;

namespace UI.Forms
{
    public class LoginForm : Form
    {
        private readonly LoginPage _loginPage;
        private readonly IMainFormFactory _mainFormFactory;

        public LoginForm(
            LoginPage loginPage,
            IMainFormFactory mainFormFactory
            )
        {
            // dependency injection
            _loginPage = loginPage;
            _mainFormFactory = mainFormFactory;

            this.Text = "Hastane Otomasyonu Giriş Sayfası";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(465, 640);
            
            _loginPage.LoginSuccess += Page_LoginSuccess;

            this.Controls.Add(_loginPage);
        }

        public void Page_LoginSuccess(object sender, LoginSuccessEventArgs e)
        {
            Session.CurrentUser = e.User;

            this.Hide();

            var mainForm = _mainFormFactory.Create();

            mainForm.FormClosed += (s, args) => Application.Exit();

            mainForm.Show();
        }
    }
}
