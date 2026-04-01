using JBFerramentas.Model;

namespace JBFerramentas.Data
{
    public class MockListaFerramentas
    {
        public static List<Ferramentas> ListadeFerramentas = new List<Ferramentas>
        {
            new Ferramentas("Furadeira", "Furadeira de impacto", "Potente e versátil", "220V"),
            new Ferramentas("Parafusadeira", "Parafusadeira sem fio", "Leve e fácil de usar", "18V"),
            new Ferramentas("Serra Circular", "Serra circular portátil", "Corte preciso e eficiente", "220V"),
            new Ferramentas("Lixadeira", "Lixadeira orbital", "Acabamento suave e uniforme", "220V"),
            new Ferramentas("Esmerilhadeira", "Esmerilhadeira angular", "Ideal para corte e desbaste", "220V")
        };
    }
}
