using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromoManager.Application.DTOs
{
    // SRP - Clase unica que transformar datos
  
        public record CouponDto(string Code, string Kind, decimal Amount, bool IsActive, DateTime CreatedAt, DateTime? ExpiresAt);
    
}
