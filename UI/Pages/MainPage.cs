using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI.Components;
using UI.Events;
using UI.Infrastructure;

namespace UI.Pages
{
    public class MainPage : UserControl
    {
        private readonly PageHeader _pageHeader;
        private MainPageContent _mainPageContent;

        public MainPage(
            PageHeader pageHeader
            )
        {
            _pageHeader = pageHeader;

            this.BackColor = Theme.Colors.Background; 

            InitializeUI();
        }

        public void InitializeUI()
        {

            _pageHeader.PageSelected += PageHeader_PageSelected;
            _pageHeader.Dock = DockStyle.Top;
            this.Controls.Add(_pageHeader);

            _mainPageContent = new MainPageContent(null);
            _mainPageContent.Dock = DockStyle.Fill;
            this.Controls.Add(_mainPageContent);

            _pageHeader.SendToBack();

            int headerIndex = this.Controls.GetChildIndex(_pageHeader);
            int contentIndex = this.Controls.GetChildIndex(_mainPageContent);

            // Konsola yazdırıp bakabilirsin
            System.Diagnostics.Debug.WriteLine($"Header Index: {headerIndex}");
            System.Diagnostics.Debug.WriteLine($"Content Index: {contentIndex}");
        }

        public void PageHeader_PageSelected(object sender, PageSelectedEventArgs e)
        {
            _mainPageContent.SetPage(e.SelectedPage);
        }
    }
}
