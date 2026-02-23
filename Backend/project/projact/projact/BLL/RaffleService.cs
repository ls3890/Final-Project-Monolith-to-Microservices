using Microsoft.Extensions.Logging;
using projact.models;
using projact.models.DTO;
using projact.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projact.BLL
{
    public class RaffleService : IRaffleService
    {
        private readonly IGiftDal _giftDal;
        private readonly ILogger<RaffleService> _logger;

        public RaffleService(IGiftDal giftDal, ILogger<RaffleService> logger)
        {
            _giftDal = giftDal;
            _logger = logger;
        }

        public async Task<RaffleResultDto?> RunRaffleAsync(int giftId)
        {
            try
            {
                _logger.LogInformation("Starting raffle process for Gift ID: {GiftId}", giftId);

                // 1. Get gift with all purchases and customer information through DAL
                var gift = await _giftDal.GetGiftWithPurchasesAsync(giftId);

                // 2. Validate gift exists
                if (gift == null)
                {
                    _logger.LogWarning("Raffle failed: Gift ID {GiftId} not found", giftId);
                    return null;
                }

                // 3. Validate gift has purchases
                if (gift.Purchases == null || !gift.Purchases.Any())
                {
                    _logger.LogWarning("Raffle failed: No purchases found for Gift ID {GiftId}, Gift Name: {GiftName}",
                        giftId, gift.Name);
                    return null;
                }

                // 4. Build list of candidates (all customers who purchased this gift)
                var candidates = gift.Purchases
                    .Where(p => p.Customer != null)
                    .Select(p => p.Customer)
                    .ToList();

                if (!candidates.Any())
                {
                    _logger.LogWarning("Raffle failed: No valid customers found for Gift ID {GiftId}", giftId);
                    return null;
                }

                _logger.LogInformation("Raffle for Gift ID {GiftId} has {CandidateCount} candidate(s)",
                    giftId, candidates.Count);

                // 5. Select random winner
                var random = new Random();
                var winnerIndex = random.Next(candidates.Count);
                var winner = candidates[winnerIndex];

                // 6. Update winner through DAL
                await _giftDal.UpdateWinnerAsync(giftId, winner.Id);

                _logger.LogInformation("Winner selected for Gift '{GiftName}' (ID: {GiftId}) - Winner: {WinnerName} (ID: {WinnerId}, Email: {WinnerEmail})",
                    gift.Name, giftId, winner.Name, winner.Id, winner.Email);

                // 7. Return DTO
                return new RaffleResultDto
                {
                    WinnerId = winner.Id,
                    WinnerName = winner.Name,
                    WinnerEmail = winner.Email,
                    GiftId = gift.Id,
                    GiftName = gift.Name
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during raffle process for Gift ID: {GiftId}", giftId);
                throw;
            }
        }
    }
}