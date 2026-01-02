using Application.Contract.Model.Command;
using AuctionManagement.Framework.Application;

namespace CommandPattern01.Application;

public class OpenAuctionCommandHandler : ICommandHandler<OpenAuctionCommand>
{
    public Task Handle(OpenAuctionCommand command)
    {
        Console.WriteLine("OpenAuctionCommandHandler.Handle");
        return Task.CompletedTask;
    }
}