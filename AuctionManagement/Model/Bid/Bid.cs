using System.Security.AccessControl;

namespace AuctionManagement.Model.Bid;

public class Bid
{
    public long AuctionId { get; set; }
    public long Bidder { get; set; }
    public decimal Amount { get; set; }
}