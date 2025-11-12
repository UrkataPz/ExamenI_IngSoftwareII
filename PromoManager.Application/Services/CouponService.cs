using PromoManager.Application.DTOs;
using PromoManager.Application.Mappers;
using PromoManager.Domain.Entities;
using PromoManager.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromoManager.Application.Services
{
    // SRP - Clase que coordinar casos de uso
    public class CouponService
    {
        private readonly ICouponRepository _repo;

        // DIP - Inyección de dependencia por constructor
        public CouponService(ICouponRepository repo)
        {
            _repo = repo;
        }

        public async Task<CouponDto> CreateAsync(CreateCoupon request)
        {
            var coupon = new Coupon(request.Kind, request.Amount, request.ExpiresAt);
            await _repo.AddAsync(coupon);
            await _repo.SaveChangesAsync();
            return coupon.ToDto();
        }

        public async Task<IEnumerable<CouponDto>> ListAsync()
            => (await _repo.GetAllAsync()).Select(c => c.ToDto());

        public async Task<CouponDto?> GetByCodeAsync(string code)
            => (await _repo.GetByCodeAsync(code))?.ToDto();

        //  Desactiva un cupon
        public async Task<CouponDto> DeactivateAsync(string code)
        {
            var coupon = await _repo.GetByCodeAsync(code) ?? throw new KeyNotFoundException();
            coupon.Deactivate();
            await _repo.SaveChangesAsync();
            return coupon.ToDto();
        }
        //  Borra un cupon
        public async Task DeleteAsync(string code)
        {
            await _repo.DeleteAsync(code);
            await _repo.SaveChangesAsync();
        }
        //  Valida un cupon
        public async Task<(bool valid, string? reason)> ValidateAsync(string code)
        {
            var coupon = await _repo.GetByCodeAsync(code);
            if (coupon == null) return (false, "Cupón no encontrado.");
            return coupon.Validate(DateTime.UtcNow);
        }
    }
}
