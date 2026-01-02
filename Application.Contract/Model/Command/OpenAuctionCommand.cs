using AuctionManagement.Framework.Application;

namespace Application.Contract.Model.Command;

public class OpenAuctionCommand : ICommand
{
    public string Product { get; set; }
    public DateTime StartingDateTime { get; set; }
    public int StartingPrice { get; set; }
}