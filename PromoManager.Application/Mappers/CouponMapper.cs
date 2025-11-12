using PromoManager.Application.DTOs;
using PromoManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromoManager.Application.Mappers
{
    public static class CouponMapper
    {
        public static CouponDto ToDto(this Coupon c) =>
       new(c.Code, c.Kind, c.Amount, c.IsActive, c.CreatedAt, c.ExpiresAt);
    }
}
