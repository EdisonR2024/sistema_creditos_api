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
    public class OperacionesController : ControllerBase
    {
        private readonly CreditosDbContext _dbContext;

        public OperacionesController(CreditosDbContext context)
        {
            _dbContext = context;
        }

        [HttpGet]
        public async Task<ActionResult> ObtenerOperaciones()
        {
            //var operaciones = await _dbContext.Operaciones.ToListAsync();
            var operaciones = await _dbContext.Operaciones
            .Include(o => o.TipoCreditoRelacion)
            .Select(o => new OperacionConsultaDTO
            {
                OperacionID = o.OperacionID,
                Identificacion = o.Identificacion,
                Nombre = o.Nombre,
                TipoCredito = o.TipoCredito,
                TipoCreditoNombre = o.TipoCreditoRelacion != null ? o.TipoCreditoRelacion.Nombre : "",
                Monto = o.Monto,
                FechaInicio = o.FechaInicio,
                PlazoMeses = o.PlazoMeses,
                Aprobado = o.Aprobado,
                FechaRegistro = o.FechaRegistro
            })
            .ToListAsync();

            return Ok(operaciones);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> ObtenerOperacion(int id)
        {
            var operacion = await _dbContext.Operaciones
                .Include(o => o.TipoCreditoRelacion)
                .Select(o => new OperacionConsultaDTO
                    {
                        OperacionID = o.OperacionID,
                        Identificacion = o.Identificacion,
                        Nombre = o.Nombre,
                        TipoCredito = o.TipoCredito,
                        TipoCreditoNombre = o.TipoCreditoRelacion != null ? o.TipoCreditoRelacion.Nombre : "",
                        Monto = o.Monto,
                        FechaInicio = o.FechaInicio,
                        PlazoMeses = o.PlazoMeses,
                        Aprobado = o.Aprobado,
                        FechaRegistro = o.FechaRegistro
            }).FirstOrDefaultAsync(o => o.OperacionID == id);

            if (operacion == null)
            {
                return NotFound("No existe operación");
            }

            return Ok(operacion);
        }

        [HttpPost]
        public async Task<ActionResult> CrearOperacion(OperacionDTO operacionDTO)
        {
            var nuevaOperacion = new Operacion
            {
                Identificacion = operacionDTO.Identificacion,
                Nombre = operacionDTO.Nombre,
                TipoCredito = operacionDTO.TipoCredito,
                Monto = operacionDTO.Monto,
                FechaInicio = operacionDTO.FechaInicio,
                PlazoMeses = operacionDTO.PlazoMeses,
                Aprobado = operacionDTO.Aprobado,
                FechaRegistro = DateTime.Now
            };

            _dbContext.Operaciones.Add(nuevaOperacion);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(ObtenerOperacion), new { id = nuevaOperacion.OperacionID }, nuevaOperacion);
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarOperacion(int id, OperacionDTO operacionDTO)
        {
            var operacionExistente = await _dbContext.Operaciones.FindAsync(id);

            if (operacionExistente == null)
            {
                return NotFound("No existe operación");
            }

            operacionExistente.Identificacion = operacionDTO.Identificacion;
            operacionExistente.Nombre = operacionDTO.Nombre;
            operacionExistente.TipoCredito = operacionDTO.TipoCredito;
            operacionExistente.Monto = operacionDTO.Monto;
            operacionExistente.FechaInicio = operacionDTO.FechaInicio;
            operacionExistente.PlazoMeses = operacionDTO.PlazoMeses;
            operacionExistente.Aprobado = operacionDTO.Aprobado;

            await _dbContext.SaveChangesAsync();
            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarOperacion(int id)
        {
            var operacion = await _dbContext.Operaciones.FindAsync(id);
            if (operacion == null)
            {
                return NotFound("No existe operación");
            }

            _dbContext.Operaciones.Remove(operacion);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

    }
}
