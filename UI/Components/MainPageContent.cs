using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.Components
{
    public class MainPageContent : UserControl
    {
        private UserControl _page;

        public MainPageContent(
            UserControl page
            )
        {
            _page = page;

            this.BackColor = Color.Blue;

            InitializeUI();
        }

        public void SetPage(UserControl page)
        {
            this.Controls.Clear();
            _page = page;
            InitializeUI();
        }

        public void InitializeUI()
        {
            if(_page != null)
            {
                _page.Dock = DockStyle.Fill;
                this.Controls.Add(_page);
            }
        }
    }
}
