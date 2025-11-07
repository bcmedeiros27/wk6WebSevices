    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using Bc.Models;
    using Bc.Dto;
    using Bc.Repository;



namespace Bc.BusinessLogic
{
    public class RentalService : IDataTransferService<RentalDTO, Rental>
    {
        private GenericRepository _repo = new GenericRepository();

        //public BcRepository GetRepositoryInstance() => _repo;

        public RentalDTO ConvertToDto(Rental model)
        {
            RentalDTO dto = new RentalDTO()
            {
                RentalID = model.RentalID,
                CustomerID = model.CustomerID,
                CustomerName = model.Customer?.CustomerName ?? string.Empty,
                Email = model.Customer?.Email ?? string.Empty,

                //StaffID = model.StaffID,
                //StaffName = model.Staff?.StaffName ?? string.Empty,

                GameStockID = model.GameStockID,
                //TitleName = model.GameStock?.Title?.TitleName ?? string.Empty,
                //PlatformName = model.GameStock?.Platform?.PlatformName ?? string.Empty,

                PaymentMethodID = model.PaymentMethodID,
                //PaymentMethodName = model.PaymentMethod?.MethodName ?? string.Empty,

                RentalDate = model.RentalDate,
                DueDate = model.DueDate,
                ReturnDate = model.ReturnDate,
                TotalCost = model.TotalCost,
                LateFee = model.LateFee
            };
            return dto;
        }

        public Rental ConvertToModel(RentalDTO dto)
        {
            Rental model = new Rental()
            {
                RentalID = dto.RentalID,
                CustomerID = dto.CustomerID,
                StaffID = dto.StaffID,
                GameStockID = dto.GameStockID,
                PaymentMethodID = dto.PaymentMethodID,

                RentalDate = dto.RentalDate,
                DueDate = dto.DueDate,
                ReturnDate = dto.ReturnDate,
                TotalCost = dto.TotalCost,
                LateFee = dto.LateFee
            };
            Customer? cust = _repo.Read<Customer>()?.FirstOrDefault(c => c.CustomerID == dto.CustomerID);
            model.Customer = cust ?? null!;
            if (cust == null)
            {
                model.Customer = new Customer
                {
                    CustomerID = dto.CustomerID,
                    CustomerName = dto.CustomerName,
                    Email = dto.Email

                };


            }
            else
            {
                model.Customer = cust;
            }
            return model;
        }
    }
}
