using bc.Persistance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Scaffolding.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bc.Models;

namespace Bc.Repository
{
    public class GenericRepository : IRepository
    {
        private GameContext _context;

        public GenericRepository()
        {
            _context = new GameContext();
        }

        public bool Create<TEntityType>(TEntityType newEntity)
            where TEntityType : class, IDatabaseModel
        {
            try
            {
                _context.Add(newEntity);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool Delete<TEntityType>(int entityId)
            where TEntityType : class, IDatabaseModel
        {
            try
            {
                TEntityType? objectToDelete = Read<TEntityType>(entityId);

                if (objectToDelete != null)
                {
                    _context.Remove(objectToDelete);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public TEntityType? Read<TEntityType>(int entityId)
            where TEntityType : class, IDatabaseModel
        {
            return _context.Find<TEntityType>(entityId);
        }

        public IQueryable<TEntityType> Read<TEntityType>()
            where TEntityType : class, IDatabaseModel
        {
            return _context.Set<TEntityType>();
        }

        public bool Update<TEntityType>(int entityId, TEntityType updatePayload)
            where TEntityType : class, IDatabaseModel
        {
            try
            {
                TEntityType? objectToUpdate = Read<TEntityType>(entityId);

                if (objectToUpdate != null)
                {
                    int updateObjectKey = objectToUpdate.GetPrimaryKey();
                    objectToUpdate = updatePayload;
                    objectToUpdate.SetPrimaryKey(updateObjectKey);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        //[Week 4 Addition]: Add optional output parameter for logging error message
        public bool PersistChanges(out string? errorMsg)
        {
            try
            {
                //throw new Exception("My Test Exception");
                _context.SaveChanges();
                errorMsg = null;
            }
            catch (AggregateException aggEx)
            {
                StringBuilder sb = new StringBuilder();

                foreach (var ex in aggEx.InnerExceptions)
                {
                    sb.AppendLine(ex.Message);
                }

                errorMsg = sb.ToString();
            }
            catch (Exception ex)
            {
                errorMsg = ex.Message;
            }

            //[WEEK 5-0-1]: Bugfix - change this to '=='
            return errorMsg == null;
        }


        public void SetTrackingState<TEntityType>(TEntityType entity, EntityState newState)
            where TEntityType : class, IDatabaseModel
        {
            var trackedEntry = _context.Entry(entity);

            trackedEntry.State = newState;
        }
    }
}

