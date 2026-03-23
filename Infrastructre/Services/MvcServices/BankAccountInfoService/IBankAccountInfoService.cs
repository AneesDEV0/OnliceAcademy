
using Infrastructre.Dtos.BankAccountInfo;

namespace Infrastructre.Services.MvcServices.BankAccountInfoService
{
    public interface IBankAccountInfoService
    {
        public Task<BankAccountInfoDto> GetBankAccountInfoAsync();

        public Task<OperationResult> UpdateAsync(UpdateBankAccountInfoDto input);
    }
}
