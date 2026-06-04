using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using HotelBookingApi.Models;
using HotelBookingApi.DTOs;
using HotelBookingApi.Repositories;
using HotelBookingApi.Data;
using HotelBookingApi.Services;

namespace HotelBookingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OffersController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly IGenericRepository<Offer> _offerRepo;
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public OffersController(
            IBookingService bookingService,
            IGenericRepository<Offer> offerRepo,
            ApplicationDbContext context,
            IMapper mapper)
        {
            _bookingService = bookingService;
            _offerRepo = offerRepo;
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OfferDto>>> GetActiveOffers()
        {
            var offers = await _context.Offers
                .Where(o => o.IsActive && o.EndDate >= DateTime.UtcNow)
                .ToListAsync();

            return Ok(_mapper.Map<List<OfferDto>>(offers));
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<OfferDto>>> GetAllOffers()
        {
            var offers = await _offerRepo.GetAllAsync();
            return Ok(_mapper.Map<List<OfferDto>>(offers));
        }

        [HttpGet("validate")]
        public async Task<ActionResult<OfferDto>> ValidateCoupon([FromQuery] string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return BadRequest("Coupon code is required.");

            var offer = await _bookingService.ValidateCouponAsync(code.Trim());
            if (offer == null) return NotFound("Coupon code is invalid, inactive, or expired.");

            return Ok(offer);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<OfferDto>> CreateOffer([FromBody] CreateOfferDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (await _context.Offers.AnyAsync(o => o.CouponCode.ToLower() == dto.CouponCode.ToLower()))
            {
                return BadRequest("Coupon code already exists.");
            }

            var offer = _mapper.Map<Offer>(dto);
            await _offerRepo.AddAsync(offer);
            await _offerRepo.SaveAsync();

            return CreatedAtAction(nameof(ValidateCoupon), new { code = offer.CouponCode }, _mapper.Map<OfferDto>(offer));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<OfferDto>> UpdateOffer(int id, [FromBody] CreateOfferDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var offer = await _offerRepo.GetByIdAsync(id);
            if (offer == null) return NotFound("Offer not found.");

            _mapper.Map(dto, offer);
            _offerRepo.Update(offer);
            await _offerRepo.SaveAsync();

            return Ok(_mapper.Map<OfferDto>(offer));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteOffer(int id)
        {
            var offer = await _offerRepo.GetByIdAsync(id);
            if (offer == null) return NotFound("Offer not found.");

            _offerRepo.Delete(offer);
            await _offerRepo.SaveAsync();
            return NoContent();
        }
    }
}
