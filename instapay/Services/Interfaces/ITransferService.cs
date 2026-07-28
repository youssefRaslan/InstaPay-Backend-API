using instapay.DTO;
using instapay.Services.Implementations;

namespace instapay.Services.Interfaces
{
    public interface ITransferService
    {
        Task<TransferResult> TransferAsync(string fromWalletNumber, TransferDto dto);
  
    }
}