using Application.Contract.Model.Command;
using AuctionManagement.Framework.Application;

namespace CommandPattern01.Application;

public class PlaceBidCommandHandler : ICommandHandler<PlaceBidCommand>
{
    public Task Handle(PlaceBidCommand command)
    {
        Console.WriteLine("PlaceBidCommandHandler.Handle");
        return Task.CompletedTask;
    }
}