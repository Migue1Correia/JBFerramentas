using System.ComponentModel.DataAnnotations;

namespace JBFerramentas.Model
{
    public class Ferramentas
    {
        [Key]
        
        public Guid Id { get; set; }

        [Required(ErrorMessage ="Nome da Ferram,enta e Obrigatorio")] // Mensagem de erro personalizada para o campo Nome
        [StringLength(50, ErrorMessage ="Nome deve conter 50 caracter" )]
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Atributo { get; set; } = string.Empty;

        public string Voltagem { get; set; } = string.Empty;

        public DateTime DataCadastro { get; set; } = DateTime.Now;

        public Ferramentas(string nome, string descrição, string atributo, string voltage) // Construtor para inicializar as propriedades da classe
        {
            Id = Guid.NewGuid(); // Gerar um novo ID único para cada ferramenta
            DataCadastro = DateTime.Now; // Definir a data de cadastro como a data atual
            Nome = nome; // Atribuir o nome passado como parâmetro
            Atributo = atributo;
            Descricao = descrição;
            Voltagem = voltage;

        }

    }
}
