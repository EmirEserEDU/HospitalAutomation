using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI.Factories.Abstract;
using UI.Infrastructure;
using UI.Events;

namespace UI.Components
{
    public class PageHeader : UserControl
    {
        private readonly IPolyclinicsPageFactory _polyclinicsPageFactory;
        private readonly IUsersPageFactory _usersPageFactory;

        public event EventHandler<PageSelectedEventArgs> PageSelected;

        private Button _btnReferences;
        private ContextMenuStrip _menuReferences;

        public PageHeader(
            IPolyclinicsPageFactory polyclinicsPageFactory,
            IUsersPageFactory usersPageFactory
            )
        {
            _polyclinicsPageFactory = polyclinicsPageFactory;
            _usersPageFactory = usersPageFactory;

            this.Height = 50;
            this.BackColor = Color.Orange;

            InitializeUI();
        }

        public void InitializeUI()
        {
            _menuReferences = new ContextMenuStrip();
            _menuReferences.Font = Theme.Fonts.Body;
            _menuReferences.ShowImageMargin = false;

            ToolStripMenuItem itemPolyclinics = new ToolStripMenuItem("Poliklinikler");
            itemPolyclinics.Click += ItemPolyclinics_Click;
            _menuReferences.Items.Add(itemPolyclinics);

            ToolStripMenuItem itemUsers = new ToolStripMenuItem("Kullanıcılar");
            itemUsers.Click += ItemUsers_Click;
            _menuReferences.Items.Add(itemUsers);


            _btnReferences = new Button();
            _btnReferences.Text = "Referanslar ▼";
            _btnReferences.AutoSize = true;
            _btnReferences.Font = Theme.Fonts.SubHeader;
            _btnReferences.ForeColor = Theme.Colors.Button;
            _btnReferences.FlatStyle = FlatStyle.Flat;
            _btnReferences.FlatAppearance.BorderSize = 0;
            _btnReferences.Cursor = Cursors.Hand;
            int centerY = (this.Height - _btnReferences.Height) / 2;
            _btnReferences.Location = new Point(10, centerY);

            _btnReferences.Click += _menuButton_Click;

            this.Controls.Add(_btnReferences);
        }

        private void _menuButton_Click(object sender, EventArgs e)
        {
            if(sender is Button)
            {
                var button = sender as Button;

                _menuReferences.Show(button, new Point(0, button.Height));
            }
        }

        private void ItemPolyclinics_Click(object sender, EventArgs e)
        {
            var polyclinicsPage = _polyclinicsPageFactory.Create();
            var eventArgs = new PageSelectedEventArgs { SelectedPage = polyclinicsPage };

            PageSelected?.Invoke(this, eventArgs);
        }

        private void ItemUsers_Click(object sender, EventArgs e)
        {
            var usersPage = _usersPageFactory.Create();
            var eventArgs = new PageSelectedEventArgs { SelectedPage = usersPage };
            PageSelected?.Invoke(this, eventArgs);
        }
    }
}
