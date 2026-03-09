using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNetDz4
{

    public static class DatabaseControl
    {
        public static List<Phone> GetAllPhones()
        {
            using (var context = new AppDbContext())
            {
                return context.Phones.Include(p => p.Company).ToList();
            }
        }

        public static void AddPhone(Phone phone)
        {
            using (var context = new AppDbContext())
            {
                context.Phones.Add(phone);
                context.SaveChanges();
            }
        }

        public static bool UpdatePhone(int id, Phone updatedPhone)
        {
            using (var context = new AppDbContext())
            {
                var ExistingPhone = context.Phones.FirstOrDefault(p => p.Id == id);
                if (ExistingPhone == null)
                  
                 return false;

                ExistingPhone.Title = updatedPhone.Title;
                ExistingPhone.CompanyId = updatedPhone.CompanyId;
                ExistingPhone.Price = updatedPhone.Price;
                context.SaveChanges();
                return true;
            }
        }

        public static bool DeletePhone(int id)
        {
            using (var context = new AppDbContext())
            {
                var phone = context.Phones.Find(id);
                if (phone == null) return false;

                context.Phones.Remove(phone);
                context.SaveChanges();
                return true;
            }
        }

        public static List<Company> GetCompanies()
        {
            using (var context = new AppDbContext())
            {
                return context.Companies.ToList();
            }
        }
    }
}

