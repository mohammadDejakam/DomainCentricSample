namespace Application.Contract.Model.Command;

public class PlaceBidReqest
{
    public long AuctionId { get; set; }
    public long BidderId { get; set; }
    public decimal Amount { get; set; }
}