using Lista_Validação_de_dados_2.DTOs;
using Lista_Validação_de_dados_2.Models;
using Lista_Validação_de_dados_2.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace LojaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private readonly IProdutoRepository _repo;
        public ProdutoController(IProdutoRepository repo) => _repo = repo;

        [HttpGet]
        public ActionResult<IEnumerable<Produto>> GetAll() => Ok(_repo.GetAll());

        [HttpGet("{codigo}")]
        public ActionResult<Produto> GetByCodigo(string codigo)
        {
            var p = _repo.GetByCodigo(codigo);
            if (p == null) return NotFound();
            return Ok(p);
        }

        [HttpPost]
        public ActionResult Create([FromBody] ProdutoCreateDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var produto = new Produto
            {
                CodigoProduto = dto.CodigoProduto.Trim().ToUpperInvariant(),
                Descricao = dto.Descricao.Trim(),
                Preco = dto.Preco,
                Estoque = dto.Estoque
            };

            try
            {
                _repo.Add(produto);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }

            return CreatedAtAction(nameof(GetByCodigo), new { codigo = produto.CodigoProduto }, produto);
        }

        [HttpPut("{codigo}")]
        public ActionResult Update(string codigo, [FromBody] ProdutoUpdateDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var produto = new Produto
            {
                Descricao = dto.Descricao.Trim(),
                Preco = dto.Preco,
                Estoque = dto.Estoque
            };

            var updated = _repo.Update(codigo, produto);
            if (!updated) return NotFound();
            return NoContent();
        }

        [HttpDelete("{codigo}")]
        public ActionResult Delete(string codigo)
        {
            var removed = _repo.Remove(codigo);
            if (!removed) return NotFound();
            return NoContent();
        }
    }
}