using CopaHAS.Data;
using CopaHAS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CopaHAS.Controllers
{
[ApiController]
[Route("[controller]")]
    public class SelecoesController : ControllerBase
    {
        private readonly DataContext _context;

        public SelecoesController(DataContext context)
        {
            _context = context;
        }

       [HttpGet("GetAll")]
        public async Task<IActionResult> Get()
        {
            try
            {
                List<Selecao> lista = await _context.TB_SELECOES.ToListAsync();
                return Ok(lista);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message + " - " + ex.InnerException);
            }
        }

        [HttpGet("{id}")] 
        public async Task<IActionResult> GetSingle(int id)
        { 
            try 
            { 
            Selecao selecao = await _context.TB_SELECOES .FirstOrDefaultAsync(eBusca => eBusca.Id == id); 
            return Ok(selecao); 
            }
            catch (System.Exception ex) 
            { 
                return BadRequest(ex.Message + " - " + ex.InnerException); 
            } 
        }

        [HttpPost]
        public async Task<IActionResult> Add(Selecao novaSelecao)
        {
                await _context.TB_SELECOES.AddAsync(novaSelecao);
                await _context.SaveChangesAsync();

                return Ok(novaSelecao.Id);
            
        }

        [HttpPut("AtualizarPais/{id}")]
        public async Task<IActionResult> AtualizarPais(int id, string pais)
        {
            try
            {
                Selecao selecao = await _context.TB_SELECOES
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (selecao == null)
                    return NotFound("Seleção não encontrada.");
                selecao.Pais = pais;

                _context.TB_SELECOES.Update(selecao);
                await _context.SaveChangesAsync();

                return Ok(selecao);
            }
            catch (System.Exception ex) 
            { 
                return BadRequest(ex.Message + " - " + ex.InnerException); 
            } 
        }

        [HttpDelete("ExcluirPorPais/{pais}")]
        public async Task<IActionResult> ExcluirPorPais(string pais)
        {
            try
            {
                List<Selecao> selecoes = await _context.TB_SELECOES
                    .Where(s => s.Pais == pais)
                    .ToListAsync();

                if (!selecoes.Any())
                    return NotFound("Nenhuma seleção encontrada.");

                _context.TB_SELECOES.RemoveRange(selecoes);
                int linhasAfetadas = await _context.SaveChangesAsync();

                return Ok(linhasAfetadas);
            }
             catch (System.Exception ex) 
            { 
                return BadRequest(ex.Message + " - " + ex.InnerException); 
            } 
        }
    }
    }