
using AutoMapper;
using Data.DbContext;
using Infrastructre.Dtos.BankAccountInfo;
using Infrastructre.Shared;
using Infrastructure.ApiResources;
using System.Net;

namespace Infrastructre.Services.ApiServices.BankAccountInfoService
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

        public async Task<Result<BankAccountInfoDto>> GetBankAccountInfoAsync()
        {
            // There should be a single record for bank account info with id=1
            var bankAccountInfo = await _dbContext.BankAccountInfo.FindAsync(1);

            if (bankAccountInfo == null)
                return Result<BankAccountInfoDto>.Fail(
                    ApiResources.NotFound, (int)HttpStatusCode.NotFound);

            var bankAccountInfoDto = _mapper.Map<BankAccountInfoDto>(bankAccountInfo);

            return Result<BankAccountInfoDto>.Success(bankAccountInfoDto);
        }
    }
}
