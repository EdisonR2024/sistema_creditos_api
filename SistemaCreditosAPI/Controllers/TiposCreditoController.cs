using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaCreditosAPI.Data;
using SistemaCreditosAPI.DTOs;
using SistemaCreditosAPI.Models;

namespace SistemaCreditosAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TiposCreditoController : ControllerBase
    {
        private readonly CreditosDbContext _dbContext;

        public TiposCreditoController(CreditosDbContext context)
        {
            _dbContext = context;
        }


        [HttpGet]
        public async Task<IActionResult> ObtenerTiposCredito() {
            var tiposCredito = await _dbContext.TipoCredito.ToListAsync();
            return Ok(tiposCredito);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> ObtenerTipoCredito(string id)
        {
            var tipoCredito = await _dbContext.TipoCredito.FindAsync(id);

            if (tipoCredito == null)
            {
                return NotFound("Tipo de Crédito no existe");
            }

            return Ok(tipoCredito);
        }

        [HttpPost]
        public async Task<ActionResult> CrearTipoCredito(TipoCredito tipoCredito)
        {
            var nuevoTipoCredito = new TipoCredito
            {
                Codigo = tipoCredito.Codigo,
                Nombre = tipoCredito.Nombre
            };

            _dbContext.TipoCredito.Add(nuevoTipoCredito);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(ObtenerTipoCredito), new { id = tipoCredito.Codigo }, tipoCredito);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarTipoCredito(string id, TipoCreditoDTO tipoCreditoDTO)
        {
            var tipoCreditoExistente = await _dbContext.TipoCredito.FindAsync(id);
            if (tipoCreditoExistente == null)
            {
                return NotFound("Tipo de Crédito no existe");
            }

            tipoCreditoExistente.Nombre = tipoCreditoDTO.Nombre;
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarTipoCredito(string id)
        {
            var tipoCredito = await _dbContext.TipoCredito.FindAsync(id);
            if (tipoCredito == null)
            {
                return NotFound("Tipo de Crédito no existe");
            }

            _dbContext.TipoCredito.Remove(tipoCredito);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
