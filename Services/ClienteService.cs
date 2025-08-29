namespace Services;

using Models;
using Repository;
using Dto;
using Application.ServiceResult;

public class ClienteService
{
    private ClienteRepository _cliRepo = new ClienteRepository();
    public ServiceResult<Cliente> Cadastrar(string nome, DateOnly dataNascimento, string cpf)
    {

        var cli = new Cliente
        {
            Nome = nome,
            Cpf = cpf,
            DataNascimento = dataNascimento,
            DataCadastro = DateTime.Now,
        };

        var sucesso = _cliRepo.Cadastrar(cli);

        if (sucesso == null)
        {
            return ServiceResult<Cliente>.Fail("Não foi possível cadastrar o novo cliente. Verifique os dados e tente novamente.");
        }

        return ServiceResult<Cliente>.Ok(cli, $"Cliente: {cli.Nome} Cadastrado com sucesso!");
    }

    public List<ClienteDto> Listar()
    {
        var lista = _cliRepo.ListarClientes();

        List<ClienteDto> listaDto = new List<ClienteDto>();

        listaDto = (from cli in lista
                    select new ClienteDto
                    {
                        Nome = cli.Nome,
                        Cpf = cli.Cpf,
                        DataNascimento = cli.DataNascimento

                    }).ToList();

        return listaDto;
    }

    public ClienteDto? Buscar(string cpf)
    {
        var cliente = _cliRepo.BuscarCliente(cpf);

        if (cliente == null)
        {

            return null;

        }

        var dto = new ClienteDto
        {
            Nome = cliente.Nome,
            Cpf = cliente.Cpf,
            DataNascimento = cliente.DataNascimento,
            DataCadastro = cliente.DataCadastro
        };

        return dto;
    }

    public ClienteDto? EditarCliente(string cpfBusca, string nome, string cpf, DateOnly dataNascimento)
    {

        var clienteAtualizado = _cliRepo.EditarCliente(cpfBusca, nome, cpf, dataNascimento);

        if (clienteAtualizado == null)
        {
            return null;
        }

        var dto = new ClienteDto
        {
            Nome = clienteAtualizado.Nome,
            Cpf = clienteAtualizado.Cpf,
            DataNascimento = clienteAtualizado.DataNascimento
        };

        return dto;
    }

    public bool RemoverCliente(string cpf)
    {
        var removido = _cliRepo.RemoverCliente(cpf);

        return removido;
    }

}