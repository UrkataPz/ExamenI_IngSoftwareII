using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromoManager.Application.DTOs
{
    // SRP - Clase unica, recibe datos del request para crear cupon
    public record CreateCoupon(string Kind, decimal Amount, DateTime? ExpiresAt);
    
}
