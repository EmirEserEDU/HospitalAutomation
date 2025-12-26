using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UI.Factories.Abstract;
using UI.Forms;
using Microsoft.Extensions.DependencyInjection; 

namespace UI.Factories.Concrete
{
    public class MainFormFactory : IMainFormFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public MainFormFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public MainForm Create()
        {
            return _serviceProvider.GetRequiredService<MainForm>();
        }
    }
}
