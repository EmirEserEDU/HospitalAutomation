using Core.DataAccess;
using Entities.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Abstract
{
    public interface IPolyclinicDal : IEntityRepository<Polyclinic>
    {
    }
}
