using AuctionManagement.Model.Auction;

namespace AuctionManagement.IRepository;

public interface IAuctionRepository
{
    Auction GetById(long id);
    void Add(Auction auction);
}