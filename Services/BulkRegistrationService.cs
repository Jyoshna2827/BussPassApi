using BussPassApi.Models;
using BussPassApi.Interfaces;


namespace BussPassApi.Services
{
    public class BulkRegistrationService : IBulkRegistrationService
    {
        private readonly IBulkRegistrationRepository _repository;

        public BulkRegistrationService(IBulkRegistrationRepository repository)
        {
            _repository = repository;
        }

        public int RegisterBulk(BulkRegistrationDto dto)
        {
            return _repository.RegisterBulk(dto);
        }
    }
}
