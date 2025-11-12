using PromoManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromoManager.Domain.Interfaces
{
    // Interface enfocada en operaciones completas (lectura/escritura)
    public interface ICouponRepository : ICouponReadOnly
    {
        Task AddAsync(Entities.Coupon coupon);
        Task DeleteAsync(string code);
        Task SaveChangesAsync();
    }
}
