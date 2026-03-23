
using AutoMapper;
using Data.DbContext;
using Infrastructre.Dtos.BankAccountInfo;
using Infrastructre.MvcResources;

namespace Infrastructre.Services.MvcServices.BankAccountInfoService
{
    public class BankAccountInfoService : IBankAccountInfoService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;

        public BankAccountInfoService(
            ApplicationDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<BankAccountInfoDto> GetBankAccountInfoAsync()
        {
            // There should be a single record for bank account info with id=1
            var bankInfo = await _dbContext.BankAccountInfo.FindAsync(1);

            if (bankInfo == null)
                return new BankAccountInfoDto();

            return _mapper.Map<BankAccountInfoDto>(bankInfo);
        }

        public async Task<OperationResult> UpdateAsync(UpdateBankAccountInfoDto input)
        {
            var result = new OperationResult();

            try
            {
                var existingBankInfo = await _dbContext
                    .BankAccountInfo.FindAsync(1);

                if (existingBankInfo == null)
                {
                    result.Message = Global.NotFound;
                    return result;
                }

                _mapper.Map(input, existingBankInfo);

                _dbContext.BankAccountInfo.Update(existingBankInfo);
                await _dbContext.SaveChangesAsync();

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }
    }
}
