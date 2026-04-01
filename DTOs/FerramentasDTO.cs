namespace JBFerramentas.DTOs
{
    public class FerramentasDTO
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Atributo { get; set; } = string.Empty;

        public string Voltagem { get; set; } = string.Empty;

        public DateTime? DataCriacao { get; set; } = DateTime.MinValue;
    }
}
