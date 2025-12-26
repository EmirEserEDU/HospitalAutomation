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
    public class UsersPageFactory : IUsersPageFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public UsersPageFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public UsersPage Create()
        {
            return _serviceProvider.GetRequiredService<UsersPage>();
        }
    }
}
