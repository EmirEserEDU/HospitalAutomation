using Core.Utilities.Mapping;
using Entities.Data;
using Entities.Dtos.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Mapping
{
    public class MappingService : IMappingService
    {
        public TDestination Map<TSource, TDestination>(TSource source)
        {
            if (typeof(TSource) == typeof(User) &&
                typeof(TDestination) == typeof(UserInfoDto)
            )
            {
                var entity = source as User;

                var dto = new UserInfoDto
                {
                    UserId = entity.Id,
                    UserName = entity.Username,
                    Role = entity.Role
                };

                return (TDestination)(object)dto;
            }

            return default(TDestination);
        }
    }
}
