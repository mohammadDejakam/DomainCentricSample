using Application.Contract;
using Application.Contract.Model.Command;
using AuctionManagement.IRepository;
using AuctionManagement.Model.Auction;
using AuctionManagement.Model.Bid;

namespace AuctionManagement.Application;

public class AuctionService : IAuctionService
{
    private readonly IAuctionRepository _auctionRepository;

    public AuctionService(IAuctionRepository auctionRepository)
    {
        _auctionRepository = auctionRepository;
    }

    public void CreateAuction(CreateAuctionRequest req)
    {
        var auction = new Auction()
        {
        };
        _auctionRepository.Add(auction);
    }

    public void OpenAuction(OpenAuctionRequest req)
    {
    }

    public void PlaceBid(PlaceBidReqest req)
    {
        var auction = _auctionRepository.GetById(req.AuctionId);

        var bid = new Bid
        {
            AuctionId = req.AuctionId,
            Bidder = req.BidderId,
            Amount = req.Amount
        };
        
        auction.PlaceBid(bid);
        
        //update auction();
    }
}