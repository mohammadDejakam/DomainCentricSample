using AuctionManagement.Framework.Application;

namespace Application.Contract.Model.Command;

public class PlaceBidCommand : ICommand
{
    public long Id { get; set; }
    public long BidderId { get; set; }
    public decimal Amount { get; set; }
}