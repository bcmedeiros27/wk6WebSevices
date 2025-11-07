namespace Bc.BusinessLogic
{

        public interface IDataTransferService<TDataTransferObjectType, TModelType>        
        {
            //GenericRepository GetRepositoryInstance();
            TDataTransferObjectType ConvertToDto(TModelType model);
            TModelType ConvertToModel(TDataTransferObjectType dto);
        }
 }

