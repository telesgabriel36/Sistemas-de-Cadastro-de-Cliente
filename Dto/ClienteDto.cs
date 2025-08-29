namespace Dto;


public class ClienteDto
{ 
     public int? Id { get; set; }
    public string? Nome { get; set; }
    public string? Cpf { get; set; }
    public DateOnly DataNascimento { get; set; }
    public DateTime DataCadastro { get; set; }
    public decimal Desconto { get; set; }
}