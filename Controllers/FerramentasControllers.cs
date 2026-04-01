using JBFerramentas.Data;
using JBFerramentas.Model;
using JBFerramentas.Service;
using Microsoft.AspNetCore.Mvc;

namespace JBFFerramentas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FerramentasControllers : ControllerBase
    {
        private readonly FerramentasService _ferramentasService; // Injeção de dependência do serviço
        public FerramentasControllers() { } // Construtor vazio para evitar erros de injeção de dependência




        [HttpGet]
        public ActionResult<List<Ferramentas>> GetFerramentas()
        {
            return Ok(MockListaFerramentas.ListadeFerramentas);
        }

        [HttpPost]
        public IActionResult CreateFerramenta([FromBody] Ferramentas dadosFerramentas) // [FromBody] para indicar que os dados virão do corpo da requisição
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            Ferramentas dadosFerramentas1 = dadosFerramentas;
            bool response = _ferramentasService.CreateFerramenta(dadosFerramentas1);

            if (response)
            {
                return Ok("Ferramenta criada com sucesso.");
            }
            else
            {
                return BadRequest("Ocorreu um erro ao criar a ferramenta.");
            }

            

        }

            

        [HttpPut("Update/{id}")]
        public IActionResult UpdateFerramenta([FromBody] string id, [FromBody] Ferramentas dadosFerramentas)
        {
            Guid idConvertido = Guid.Parse(id);
            Ferramentas? ferramentaEncontrada = MockListaFerramentas.ListadeFerramentas.FirstOrDefault(f => f.Id == idConvertido);
            if (ferramentaEncontrada == null)
            {
                return NotFound($"A ferramenta com o id {id} não foi encontrada.");
            }
            ferramentaEncontrada.Nome = dadosFerramentas.Nome;
            ferramentaEncontrada.Descricao = dadosFerramentas.Descricao;
            ferramentaEncontrada.Atributo = dadosFerramentas.Atributo;
            ferramentaEncontrada.Voltagem = dadosFerramentas.Voltagem;
            return Ok($"A ferramenta com o id {id} foi atualizada com sucesso.");
        }







        [HttpDelete("Delete/{id}")]
        public IActionResult deleteFerramenta([FromBody] string id) 
        { 
            Guid idConvertido = Guid.Parse(id);
            Ferramentas? FerrametaEncontrada = MockListaFerramentas.ListadeFerramentas.FirstOrDefault(f => f.Id == idConvertido);
            if (FerrametaEncontrada == null)
            {
                return NotFound($"A ferramenta com o id {id} não foi encontrada.");
            }

            MockListaFerramentas.ListadeFerramentas.Remove(FerrametaEncontrada);
            return Ok($"A ferramenta com o id {id} foi deletada com sucesso.");

        }
    }
}