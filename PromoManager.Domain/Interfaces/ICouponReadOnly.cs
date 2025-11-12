using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromoManager.Domain.Interfaces
{
    // ISP  - Interfacesolo para operaciones de lectura
    public interface ICouponReadOnly
    {
        Task<IEnumerable<Entities.Coupon>> GetAllAsync();
        Task<Entities.Coupon?> GetByCodeAsync(string code);
    }
}
