using projact.models.DTO;
using System.Threading.Tasks;

namespace projact.BLL
{
    public interface IRaffleService
    {
        Task<RaffleResultDto?> RunRaffleAsync(int giftId);
    }
}