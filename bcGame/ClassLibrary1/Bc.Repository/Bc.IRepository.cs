using Microsoft.EntityFrameworkCore.Scaffolding.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bc.Models;

namespace Bc.Repository
{
    public interface IRepository
    {
        bool Create<TEntityType>(TEntityType newEntity) where TEntityType : class, IDatabaseModel;

        TEntityType? Read<TEntityType>(int entityId) where TEntityType : class, IDatabaseModel;

        IQueryable<TEntityType> Read<TEntityType>() where TEntityType : class, IDatabaseModel;

        bool Update<TEntityType>(int entityId, TEntityType updatePayload) where TEntityType : class, IDatabaseModel;

        bool Delete<TEntityType>(int entityId) where TEntityType : class, IDatabaseModel;
    }
}
