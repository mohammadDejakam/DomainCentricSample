using AuctionManagement.IRepository;
using AuctionManagement.Model.Auction;

namespace AuctionManagement.Persistence.EF;

public class EFAuctionRepository : IAuctionRepository
{
    public Auction GetById(long id)
    {
        throw new NotImplementedException();
    }

    public void Add(Auction auction)
    {
        throw new NotImplementedException();
    }
}