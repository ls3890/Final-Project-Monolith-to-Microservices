using AutoMapper;
using Microsoft.EntityFrameworkCore;
using projact.DAL;
using projact.models;
using projact.models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projact.BLL
{
    public class GiftService : IGiftService
    {
        private readonly IGiftDal _giftDal;
        private readonly IDonatorDal _donatorDal;
        private readonly IMapper _mapper;

        
        public GiftService(IGiftDal giftDal, IDonatorDal donatorDal, IMapper mapper)
        {
            _giftDal = giftDal;
            _donatorDal = donatorDal;
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper), "Mapper is not initialized");
        }

        // 1. Add gift
        public async Task Add(GiftDto giftDto)
        {
            
            if (giftDto == null) throw new ArgumentNullException(nameof(giftDto));

            // 1. Basic validations
            if (string.IsNullOrWhiteSpace(giftDto.Name))
                throw new Exception("Gift name is a required field");
            if (giftDto.Price <= 0)
                throw new Exception("Price must be greater than 0");

            // 2. Check donator existence - verify this ID really exists in the table
            var donator = await _donatorDal.GetById(giftDto.DonatorId);
            if (donator == null)
                throw new Exception($"The donator with ID {giftDto.DonatorId} was not found in the system. Cannot add a gift without an existing donator.");

            // 3. Check if gift name is already taken
            var existingGifts = await _giftDal.SearchGiftsAsync(name: giftDto.Name);
            if (existingGifts != null && existingGifts.Any())
                throw new Exception("A gift with this name already exists");

            // 4. Map DTO to Entity
            var giftEntity = _mapper.Map<Gift>(giftDto);

            // אנחנו מוודאים שה-Entity Framework לא ינסה ליצור תורם חדש.
            // אנחנו אומרים לו: "התורם הוא null, תשתמש רק ב-DonatorId שכבר מופיע ב-Entity".
            giftEntity.Donator = null;
            giftEntity.DonatorId = giftDto.DonatorId;

            _giftDal.Add(giftEntity);
        }

        // 2. Remove gift
        public async Task Remove(Gift gift)
        {
            // Check that the gift exists before deletion
            if (gift == null) throw new ArgumentNullException(nameof(gift));
            
            _giftDal.Remove(gift);
            await Task.CompletedTask; // DAL משתמש ב-SaveChanges סינכרוני
        }

        // 3. Update gift
        public async Task updete(Gift gift)
        {
            if (gift.Id <= 0) throw new Exception("Invalid ID for update");

            // Check donator existence before update
            var donator = await _donatorDal.GetById(gift.DonatorId);
            if (donator == null)
                throw new Exception("The new specified donator was not found");

            _giftDal.updete(gift);
        }

        // 4. Get gifts by name - returns DTO including donator name
        public async Task<List<GiftDto>> GetByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("The search name cannot be empty");

            var gifts = await _giftDal.SearchGiftsAsync(name: name);
            return _mapper.Map<List<GiftDto>>(gifts);
        }

        // 5. Get all gifts - here the important mapping to Angular happens
        public async Task<List<GiftDto>> GetAllGifts()
        {
            var gifts = await _giftDal.GetAllGifts();
            if (gifts == null) return new List<GiftDto>();

            // Here AutoMapper takes the Include(g => g.Donator) from DAL 
            // and inserts Donator.Name into the DonatorName field in the DTO
            return _mapper.Map<List<GiftDto>>(gifts);
        }

        // 6. Get gifts by donator
        public async Task<List<GiftDto>> GetByDonator(string donatorName)
        {
            if (string.IsNullOrWhiteSpace(donatorName))
                throw new Exception("Donator name cannot be empty");

            var gifts = await _giftDal.SearchGiftsAsync(donatorName: donatorName);
            return _mapper.Map<List<GiftDto>>(gifts);
        }

        // Implementation of additional interface function if required
        public Gift? GetNumOfCostemes(int NumOfCostemes)
        {
            // Specific logic if required
            throw new NotImplementedException();
        }
    }
}