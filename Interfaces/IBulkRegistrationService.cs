using BussPassApi.Models;

namespace BussPassApi.Interfaces
{
    public interface IBulkRegistrationService
    {
        int RegisterBulk(BulkRegistrationDto dto);
    }
}
