using JBFerramentas.Data;
using JBFerramentas.DTOs;
using JBFerramentas.Model;

namespace JBFerramentas.Service
{
    public class FerramentasService
    {
        public string CreateFerramenta(FerramentasDTO dadosFerramentas)
        {
            var ferramenta = new Ferramentas
            {
                Nome = dadosFerramentas.Nome,
                Descricao = dadosFerramentas.Descricao,
                Atributo = dadosFerramentas.Atributo,
                Voltagem = dadosFerramentas.Voltagem,
                DataCadastro = DateTime.Now
            };

            int tamanhoLista = MockListaFerramentas.ListadeFerramentas.Count;

            MockListaFerramentas.ListadeFerramentas.Add(ferramenta);

            int tamanhoListaAtualizada = MockListaFerramentas.ListadeFerramentas.Count;

            if (tamanhoListaAtualizada > tamanhoLista)
            {
                return "Ferramenta criada com sucesso!";
            }
            else
            {
                return "Erro ao criar a ferramenta.";
            }
        }

    }

    
}
