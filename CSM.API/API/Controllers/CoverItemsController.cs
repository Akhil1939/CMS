using CSM.Common.Models;
using CSM.service.DTOs.CoverItem;
using CSM.Service.DTOs.CoverItem;
using CSM.Service.Interfaces;
using CSM.Service.Record;
using Microsoft.AspNetCore.Mvc;
using static CSM.Common.Constants.Constant;

namespace CSM.API.Controllers;

public class CoverItemsController(ICoverItemService coverItemService) : BaseController

{
    private readonly ICoverItemService _coverItemService = coverItemService;
    [HttpPost("search")]
    public async Task<IActionResult> Search(CoverItemSearchDTO dto, CancellationToken cancellationToken)
    {
        PageResponseRecord<CoverItemDTO> data = await _coverItemService.Search(dto, cancellationToken);
        return Ok(new ApiResponse()
        {
            Data = data,
        });
    }

    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        CoverItemDTO item = await _coverItemService.GetById(id, cancellationToken);
        return Ok(new ApiResponse()
        {
            Data = item,
        });
    }

    [HttpPost]
    public async Task<IActionResult> Post(CoverItemDTO dto, CancellationToken cancellationToken)
    {
        await _coverItemService.Post(dto, cancellationToken);
        return Ok(new ApiResponse()
        {
            Message = string.Format(SuccessMessages.AddedSuccessfully, "Item")
        });
    }


    [HttpPut]
    public async Task<IActionResult> Update(CoverItemDTO dto, CancellationToken cancellationToken)
    {
        await _coverItemService.Update(dto, cancellationToken);
        return Ok(new ApiResponse()
        {
            Message = string.Format(SuccessMessages.UpdatedSuccessfully, "Item")
        });
    }


    [HttpDelete("{id:int:min(1)}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {

        await _coverItemService.Delete(id, cancellationToken);
        return Ok(new ApiResponse()
        {
            Message = string.Format(SuccessMessages.DeletedSuccessfully, "Item")
        });
    }
}
