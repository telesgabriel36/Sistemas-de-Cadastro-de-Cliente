namespace Repository;

using Models;
using Services;

public class ClienteRepository
{
    private List<Cliente> _ClientesCadastrados = new List<Cliente>();

    public Cliente Cadastrar(Cliente cliente)
    {
        if (cliente != null)
        {
            cliente.Id = _ClientesCadastrados.Count + 1;
            _ClientesCadastrados.Add(cliente);
            return cliente;
        }

        return null;
    }

    public List<Cliente> ListarClientes()
    {
        return _ClientesCadastrados;
    }

    public Cliente? BuscarCliente(string cpf)
    {
        Cliente? cliente = _ClientesCadastrados.FirstOrDefault(cli => cli.Cpf == cpf);

        if (cliente == null)
        {
            return null;
        }

        return cliente;
    }

    public Cliente? EditarCliente(string cpfBusca, string nome, string cpf, DateOnly dataNascimento)
    {
        var cliente = _ClientesCadastrados.FirstOrDefault(cli => cli.Cpf == cpfBusca);

        if (cliente != null)
        {

            cliente.Nome = nome;
            cliente.Cpf = cpf;
            cliente.DataNascimento = dataNascimento;
        }

        return cliente;

    }

    public bool RemoverCliente(string cpf)
    {
        var cliente = _ClientesCadastrados.FirstOrDefault(cli => cli.Cpf == cpf);

        if (cliente != null)
        {
            _ClientesCadastrados.Remove(cliente);
            return true;
        }

        return false;

    }


}