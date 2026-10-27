using BankDepositsApi.Data;
using BankDepositsApi.Models;
using BankDepositsApi.Models.Abstractions;
using BankDepositsApi.Models.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RestAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly ICommonService<Client, int> _clientsService;

    public ClientsController(ICommonService<Client, int> clientsService)
    {
        _clientsService = clientsService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Client>>> GetAll()
    {
        var clients = await _clientsService.GetAll();
        return Ok(clients);
    }

    [HttpPost]
    public IActionResult Create(Client client)
    {
        var success = _clientsService.Create(client);
        if (!success) return BadRequest("Не удалось создать клиента");
        return CreatedAtAction(nameof(Get), new { id = client.Id }, client);
    }


    [HttpGet("{id:int}")]
    public async Task<ActionResult<Client>> Get(int id)
    {
        var client = await _clientsService.Get(id);
        if (client == null) return NotFound("Клиент не найден");
        return Ok(client);
    }

    [HttpPut]
    public IActionResult Update(Client client)
    {
        var success = _clientsService.Update(client);
        if (!success) return BadRequest("Не удалось обновить данные клиента");
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete([FromRoute] int id)
    {
        var success = _clientsService.Delete(id);
        if (!success) return NotFound("Клиент не найден");
        return NoContent();
    }

}
