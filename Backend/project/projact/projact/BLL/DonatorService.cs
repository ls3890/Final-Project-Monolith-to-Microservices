using AutoMapper;
using projact.DAL;
using projact.models;
using projact.models.DTO;

namespace projact.BLL
{
    public class DonatorService : IDonatorService
    {
        private readonly IDonatorDal _donatorDal;

        public DonatorService(IDonatorDal donatorDal)
        {
            _donatorDal = donatorDal;
        }

        // Adding donator
        public async Task AddDonatorAsync(DonatorDto donatorDto)
        {
            if (string.IsNullOrWhiteSpace(donatorDto.Name))
                throw new Exception("Name is missing for the donator");

            if (string.IsNullOrWhiteSpace(donatorDto.Email))
                throw new Exception("Email is missing for the donator");

            var existing = await _donatorDal.GetByEmailDonatorAsync(donatorDto.Email);
            if (existing != null)
                throw new Exception("A donator with this address already exists");

            var donator = new Donator
            {
                Name = donatorDto.Name,
                Email = donatorDto.Email,
                Phone = donatorDto.Phone
            };

            await _donatorDal.AddDonatorAsync(donator);
        }

        public async Task<List<Donator>> GetAllDonatorAsync()
        {
            return await _donatorDal.GetAllDonatorAsync();
        }

        public async Task<Donator?> GetByEmailDonatorAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new Exception("Email is not valid");

            return await _donatorDal.GetByEmailDonatorAsync(email);
        }

        // Delete donator by email address
        public async Task RemoveDonatorAsync(string email)
        {
            var donator = await _donatorDal.GetByEmailDonatorAsync(email);
            if (donator == null)
                throw new Exception("Donator not found");

            // Calling DAL to handle cascading deletion
            await _donatorDal.RemoveDonatorAsync(donator);
        }

        // Update donator - fixing return type issue CS1061
        public async Task UpdateDonatorAsync(string email, DonatorDto donatorDto)
        {
            var existingDonator = await _donatorDal.GetByEmailDonatorAsync(email);
            if (existingDonator == null)
                throw new Exception("Donator to update not found");

            // Update fields
            existingDonator.Name = donatorDto.Name;
            existingDonator.Phone = donatorDto.Phone;

            // Special case: if client changed email, verify it's not already taken
            // We don't want duplicate email addresses
            if (existingDonator.Email != donatorDto.Email)
            {
                var emailTaken = await _donatorDal.GetByEmailDonatorAsync(donatorDto.Email);
                if (emailTaken != null) throw new Exception("The new email is already taken");
                existingDonator.Email = donatorDto.Email;
            }

            await _donatorDal.UpdateDonatorAsync(existingDonator);
        }
    }
}