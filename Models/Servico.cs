namespace SistemaAgendamentos.Models;
public class Servico
{
    public int Id { get; set; }
    public string Nome { get; set; } = "Confirmado";
    public decimal Preco { get; set; }
    public int DuracaoMinutos { get; set; }

}