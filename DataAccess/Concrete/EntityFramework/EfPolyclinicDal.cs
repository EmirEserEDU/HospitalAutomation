using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entities.Data;
using Entities.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfPolyclinicDal : EfEntityRepositoryBase<Polyclinic, HospitalAutomationDbContext>,  IPolyclinicDal
    {
    }
}
