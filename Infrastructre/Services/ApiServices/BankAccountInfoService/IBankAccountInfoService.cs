
using Infrastructre.Dtos.BankAccountInfo;
using Infrastructre.Shared;

namespace Infrastructre.Services.ApiServices.BankAccountInfoService
{
    public interface IBankAccountInfoService
    {
        public Task<Result<BankAccountInfoDto>> GetBankAccountInfoAsync();
    }
}
