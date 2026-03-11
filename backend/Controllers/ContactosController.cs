using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactosController : ControllerBase
{
    private readonly ContactoService _service = new();

    [HttpGet]
    public IActionResult GetAll() => Ok(_service.ObtenerTodos());

    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var c = _service.ObtenerPorId(id);
        return c == null ? NotFound() : Ok(c);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Contacto contacto) =>
        CreatedAtAction(nameof(GetById), new { id = contacto.Id }, _service.Crear(contacto));

    [HttpPut("{id}")]
    public IActionResult Update(Guid id, [FromBody] Contacto contacto) =>
        _service.Actualizar(id, contacto) ? Ok() : NotFound();

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id) =>
        _service.Eliminar(id) ? Ok() : NotFound();
}