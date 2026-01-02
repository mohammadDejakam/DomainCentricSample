using Application.Contract;
using Application.Contract.Model.Command;
using Microsoft.AspNetCore.Mvc;
namespace Interface.Controller;

public class AuctionController : ControllerBase
{
    private readonly IAuctionService _auctionService;


    public AuctionController(IAuctionService  auctionService)
    {
        _auctionService = auctionService;
    }
    [HttpPost]
    public IActionResult Create()
    {
        _auctionService.CreateAuction(new CreateAuctionRequest());
        return Ok();
    }
    [HttpPost]
    public IActionResult Open()
    {
        _auctionService.OpenAuction(new OpenAuctionRequest());
        return Ok();
    }
    
    [HttpPost]
    public IActionResult PlaceBid()
    {
        _auctionService.PlaceBid(new PlaceBidReqest());
       
        return Ok();
    }
}