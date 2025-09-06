using BussPassApi.Models;

namespace BussPassApi.Interfaces
{
    public interface IBulkRegistrationRepository
    {
        int RegisterBulk(BulkRegistrationDto dto);
    }
}
