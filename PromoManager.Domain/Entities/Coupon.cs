using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromoManager.Domain.Entities
{
    public class Coupon
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Code { get; private set; }
        public string Kind { get; private set; }
        public decimal Amount { get; private set; }
        public bool IsActive { get; private set; } = true;
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime? ExpiresAt { get; private set; }

        // SRP - La clase Coupon se encarga solo de mantener la logica y reglas del dominio del cupon
        public Coupon(string kind, decimal amount, DateTime? expiresAt)
        {
            if (kind != "PERCENT" && kind != "FIXED")
                throw new ArgumentException("Tipo de cupón inválido.");
            if (amount <= 0)
                throw new ArgumentException("Monto inválido.");

            Code = Guid.NewGuid().ToString("N")[..8].ToUpper();
            Kind = kind;
            Amount = amount;
            ExpiresAt = expiresAt;
        }
        // SRP - metodos que validan y desactivan el cupon
        public void Deactivate()
        {
            if (!IsActive)
                throw new InvalidOperationException("Cupón ya inactivo.");
            IsActive = false;
        }

        public (bool valid, string? reason) Validate(DateTime now)
        {
            if (!IsActive)
                return (false, "Cupón inactivo.");
            if (ExpiresAt.HasValue && ExpiresAt < now)
                return (false, "Cupón expirado.");
            return (true, null);
        }

    }
}
}
