
using Application.Contract.Model.Command;

namespace Application.Contract;

public interface IAuctionService
{
    public void CreateAuction(CreateAuctionRequest req);
    public void OpenAuction(OpenAuctionRequest req);
    public void PlaceBid(PlaceBidReqest req);

}