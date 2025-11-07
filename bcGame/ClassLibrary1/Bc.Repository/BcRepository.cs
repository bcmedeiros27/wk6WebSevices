


/*
    using bc.Persistance;
    using Bc.Models;
    using Microsoft.EntityFrameworkCore.Scaffolding.Metadata;

    namespace Bc.Repository
    {
       public class BcRepository
       {
           private GameContext _context = null!;
           public BcRepository()
           {
               RefreshContext();
           }
           public int Create(Rental newRental, out bool result)
           {
               try
               {
                   RefreshContext();
                   _context.Add(newRental);
                   _context.SaveChanges();
                   result = true;
                   return newRental.RentalID;

               }
               catch (Exception)
               {
                   result = false;
                   return -1;
               }

           }
           public Rental? Read(int rentalID, out bool result)
           {
               result = false;
               Rental? foundRental = null;
               try
               { 
                   if (_context.Set<Rental>().Local.Any(r => r.RentalID == rentalID))
                   {
                       foundRental = _context.Set<Rental>().Local.SingleOrDefault(r => r.RentalID == rentalID);
                   }
                   else
                   {
                       foundRental = _context.Set<Rental>().SingleOrDefault(r => r.RentalID == rentalID);
                   }
                   result = foundRental != null;
                   return foundRental;
               }
               catch (Exception)
               {
                   return null;
               }

           }

           public List<Rental>? Read(out int count)
           {
               count = 0;
               try 
               {
                   List<Rental> fndRentals =
                       _context.Set<Rental>().ToList();
                   count = fndRentals.Count;
                   return fndRentals;
               }
               catch (Exception)
               {
                   count = -1;
                   return null;
               }

           }
           public bool Update(Rental updatedRental)
           {
               try
               {
                   RefreshContext();
                   Rental? trackedRental = Read(updatedRental.RentalID, out _);
                   if (trackedRental != null)
                   {
                       trackedRental.CustomerID = updatedRental.CustomerID;
                       trackedRental.StaffID = updatedRental.StaffID;
                       trackedRental.GameStockID = updatedRental.GameStockID;
                       trackedRental.PaymentMethodID = updatedRental.PaymentMethodID;
                       trackedRental.RentalDate = updatedRental.RentalDate;
                       trackedRental.ReturnDate = updatedRental.ReturnDate;
                       trackedRental.DueDate = updatedRental.DueDate;
                       trackedRental.TotalCost = updatedRental.TotalCost;
                       trackedRental.LateFee = updatedRental.LateFee;
                       _context.SaveChanges();
                       return true;
                   }
                   else
                   {
                       return false;
                   }
               }
               catch (Exception)
               {
                   return false;
               }
           }
           public bool Delete(int rentalIDToDelete)
           {
               bool result = false;
               try
               {
                   RefreshContext();
                   Rental? trackedRental = Read(rentalIDToDelete, out result);
                   if (trackedRental != null)
                   {
                       _context.Remove(trackedRental);
                       _context.SaveChanges();
                       return true;
                   }
                   else
                   {
                       return false;
                   }
               }
               catch (Exception)
               {
                   return false;
               }
           }












           private void RefreshContext()
           {
               if (_context == null)
               {
                   _context = new GameContext();
               }
               else
               {
                   _context.Dispose();
                   _context = new GameContext();
               }
           }
       }
    }
    */
