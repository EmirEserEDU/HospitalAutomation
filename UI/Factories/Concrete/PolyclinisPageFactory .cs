using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UI.Factories.Abstract;
using UI.Pages;
using Microsoft.Extensions.DependencyInjection; 

namespace UI.Factories.Concrete
{
    public class PolyclinicsPageFactory : IPolyclinicsPageFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public PolyclinicsPageFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public PolyclinicsPage Create()
        {
            return _serviceProvider.GetRequiredService<PolyclinicsPage>();
        }
    }
}
