using Business.Abstract;
using Entities.Data;
using Entities.Dtos.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI.Events;
using UI.Infrastructure;

namespace UI.Pages
{
    public class LoginPage : UserControl
    {
        // Services
        private readonly IAuthService _authService;

        // --- UI Components ---
        private Panel _pnlCard;
        private Label _lblTitle;
        private Label _lblSubTitle;
        private Label _lblUserName;
        private TextBox _txtUserName;
        private Panel _pnlUserLine;
        private Label _lblPassword;
        private TextBox _txtPassword;
        private Panel _pnlPasswordLine;
        private Button _btnLogin;

        // Event Handlers
        public event EventHandler<LoginSuccessEventArgs> LoginSuccess;
    
        public LoginPage(IAuthService authService)
        {
            // Dependency Injection
            _authService = authService;

            // UserControl Settings
            this.BackColor = Theme.Colors.Background;
            this.Dock = DockStyle.Fill; // encompass the parent form

            InitializeUI();
        }

        private void InitializeUI()
        {
            // Main card panel
            _pnlCard = new Panel();
            _pnlCard.Size = new Size(350, 450);
            _pnlCard.BackColor = Theme.Colors.Background;
            this.Controls.Add(_pnlCard);

            // Title
            _lblTitle = new Label();
            _lblTitle.Text = "Hastane Otomasyonu";
            _lblTitle.Font = Theme.Fonts.Header;
            _lblTitle.ForeColor = Theme.Colors.TextMain;
            _lblTitle.Size = new Size(_pnlCard.Width, 40);
            _lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            _lblTitle.Location = new Point(0, 30);
            _pnlCard.Controls.Add(_lblTitle);

            // Sub Title
            _lblSubTitle = new Label();
            _lblSubTitle.Text = "Oturum açmak için bilgilerinizi giriniz.";
            _lblSubTitle.Font = Theme.Fonts.Small;
            _lblSubTitle.ForeColor = Theme.Colors.TextSecondary;
            _lblSubTitle.Size = new Size(_pnlCard.Width, 20);
            _lblSubTitle.TextAlign = ContentAlignment.MiddleCenter;
            _lblSubTitle.Location = new Point(0, 70);
            _pnlCard.Controls.Add(_lblSubTitle);

            int startY = 130;
            int margin = 30;

            // User Name Input
            _lblUserName = new Label { Text = "Kullanıcı Adı", Font = Theme.Fonts.Small, ForeColor = Theme.Colors.TextSecondary, AutoSize = true, Location = new Point(margin, startY) };
            _pnlCard.Controls.Add(_lblUserName);

            _txtUserName = new TextBox { BorderStyle = BorderStyle.None, Font = Theme.Fonts.Body, ForeColor = Theme.Colors.TextMain, BackColor = Theme.Colors.Background, Location = new Point(margin, startY + 25), Width = _pnlCard.Width - (margin * 2) };
            _pnlCard.Controls.Add(_txtUserName);

            _pnlUserLine = new Panel { BackColor = Theme.Colors.Border, Height = 2, Location = new Point(margin, startY + 45), Width = _txtUserName.Width };
            _pnlCard.Controls.Add(_pnlUserLine);

            // Password Input
            int passwordY = startY + 70;
            _lblPassword = new Label { Text = "Şifre", Font = Theme.Fonts.Small, ForeColor = Theme.Colors.TextSecondary, AutoSize = true, Location = new Point(margin, passwordY) };
            _pnlCard.Controls.Add(_lblPassword);

            _txtPassword = new TextBox { BorderStyle = BorderStyle.None, UseSystemPasswordChar = true, Font = Theme.Fonts.Body, ForeColor = Theme.Colors.TextMain, BackColor = Theme.Colors.Background, Location = new Point(margin, passwordY + 25), Width = _pnlCard.Width - (margin * 2) };
            _pnlCard.Controls.Add(_txtPassword);

            _pnlPasswordLine = new Panel { BackColor = Theme.Colors.Border, Height = 2, Location = new Point(margin, passwordY + 45), Width = _txtPassword.Width };
            _pnlCard.Controls.Add(_pnlPasswordLine);

            // Login Button
            _btnLogin = new Button();
            _btnLogin.Text = "GİRİŞ YAP";
            _btnLogin.Font = Theme.Fonts.SubHeader;
            _btnLogin.BackColor = Theme.Colors.Button;
            _btnLogin.ForeColor = Theme.Colors.TextOnDark;
            _btnLogin.FlatStyle = FlatStyle.Flat;
            _btnLogin.FlatAppearance.BorderSize = 0;
            _btnLogin.Cursor = Cursors.Hand;
            _btnLogin.Size = new Size(_pnlCard.Width - (margin * 2), 45);
            _btnLogin.Location = new Point(margin, passwordY + 80);
            _btnLogin.Click += BtnLogin_Click;
            
            _pnlCard.Controls.Add(_btnLogin);

            this.Resize += LoginPage_Resize;

            _txtUserName.KeyDown += TxtInput_KeyDown;
            _txtPassword.KeyDown += TxtInput_KeyDown;
        }

        private void LoginPage_Resize(object sender, EventArgs e)
        {
            // Center the card panel
            if (_pnlCard != null)
            {
                _pnlCard.Location = new Point(
                    (this.Width - _pnlCard.Width) / 2,
                    (this.Height - _pnlCard.Height) / 2
                );
            }
        }

        private void TxtUserName_KeyDown(object sender , KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if(string.IsNullOrWhiteSpace(_txtPassword.Text))
                {
                    _txtPassword.Focus();
                }
                else
                {
                    BtnLogin_Click(this, EventArgs.Empty);
                }
            }
        }

        private void TxtInput_KeyDown(object sender , KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (string.IsNullOrWhiteSpace(_txtUserName.Text))
                {
                    _txtUserName.Focus();
                } 
                else if (string.IsNullOrEmpty(_txtPassword.Text))
                {
                    _txtPassword.Focus();
                }
                else
                {
                    BtnLogin_Click(this, EventArgs.Empty);
                }
            }
        }

        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtUserName.Text) || string.IsNullOrWhiteSpace(_txtPassword.Text))
            {
                MessageBox.Show("Lütfen alanları doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _btnLogin.Text = "Giriş Yapılıyor...";

            var loginRequest = new LoginRequestDto
            {
                UserName = _txtUserName.Text,
                Password = _txtPassword.Text,
            };

            var loginResponse = await _authService.LoginAsync(loginRequest);

            _btnLogin.Text = "Giriş Yap";

            if(!loginResponse.Success)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var loginSuccessEventArgs = new LoginSuccessEventArgs
            {
                User = loginResponse.User
            };

            LoginSuccess?.Invoke(this, loginSuccessEventArgs);
        }
    }

}
