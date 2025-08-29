using Services;
var clienteService = new ClienteService();

while (true)
{
    Menu();

    if (!int.TryParse(Console.ReadLine(), out int escolha))
    {
        Console.WriteLine("Opção inválida. Tente novamente.");
        Console.ReadKey();
        continue;
    }

    switch (escolha)
    {
        case 1:

            string nome;
            string dataNascimento;
            string cpf;

            Console.WriteLine("Cadastrar Cliente");


            Console.WriteLine("Nome Completo:");
            nome = Console.ReadLine();




            Console.WriteLine("Informe a data de nascimento: (dd/mm/aaaa)");
            dataNascimento = Console.ReadLine();



            Console.WriteLine("Informe seu CPF: (sem pontos ou traços)");
            cpf = Console.ReadLine();

            var cliente = clienteService.Cadastrar(nome, DateOnly.Parse(dataNascimento), cpf);

            if (!cliente.Sucesso)
            {
                Console.WriteLine(cliente.Mensagem);
                return;
            }

            Console.WriteLine(cliente.Mensagem);

            break;

        case 2:
            Console.WriteLine("Listar Clientes");

            var clientes = clienteService.Listar();

            if (clientes.Count <= 0)
            {
                Console.WriteLine("Não existem cliente cadastrados.");
                return;
            }

            Console.WriteLine("Clientes Cadastrados");

            foreach (var item in clientes)
            {
                Console.WriteLine($"Cliente: {item.Nome} Cpf: {item.Cpf} Data de Nascimento: {item.DataNascimento}");
            }

            break;

        case 3:
            Console.WriteLine("Buscar Cliente");

            Console.WriteLine("Insira o cpf do cliente que deseja buscar: ");
            string cpfBusca = Console.ReadLine();

            var clienteEncontrado = clienteService.Buscar(cpfBusca);

            if (clienteEncontrado == null)
            {
                Console.WriteLine($"Cpf {cpfBusca} não encontrado");
                return;
            }

            Console.WriteLine($"Nome: {clienteEncontrado.Nome}");
            Console.WriteLine($"CPF: {clienteEncontrado.Cpf}");
            Console.WriteLine($"Data de Nascimento: {clienteEncontrado.DataNascimento}");
            Console.WriteLine($"Data de Cadastro: {clienteEncontrado.DataCadastro}");

            break;

        case 4:
            Console.WriteLine("Editar cliente: ");

            Console.WriteLine("Insira o cpf do cliente que deseja editar: (sem pontos ou traços)");
            string cpfBuscaEdicao = Console.ReadLine();

            var encontrado = clienteService.Buscar(cpfBuscaEdicao);

            if (encontrado == null)
            {
                Console.WriteLine($"Cpf {cpfBuscaEdicao} não encontrado");
                return;
            }

            Console.WriteLine($"Cliente encontrado: {encontrado.Nome} Cpf: {encontrado.Cpf} data de Nascimento: {encontrado.DataNascimento}");

            Console.WriteLine("Insira as novas informações: ");

            Console.WriteLine("Novo nome: ");
            string novoNome = Console.ReadLine();

            Console.WriteLine("Novo Cpf: ");
            string novoCpf = Console.ReadLine();

            Console.WriteLine("Nova data de nascimento: (dd/mm/aaaa)");
            String novaDataDeNascimento = Console.ReadLine();

            var clienteAtualizado = clienteService.EditarCliente(cpfBuscaEdicao, novoNome, novoCpf, DateOnly.Parse(novaDataDeNascimento));

            if (clienteAtualizado == null)
            {
                Console.WriteLine("Não foi possível realizar a atualização. Tente Novamente");
                return;
            }

            Console.WriteLine("Atualização realizada com sucesso!.");
            Console.WriteLine($"Cliente: {clienteAtualizado.Nome} CPF: {clienteAtualizado.Cpf} Data de Nascimento: {clienteAtualizado.DataNascimento}");

            break;

        case 5:
            {
                Console.WriteLine("Insira o cpf do cliente que deseja remover");
                string cpfRemocao = Console.ReadLine();

                var removido = clienteService.RemoverCliente(cpfRemocao);

                if (!removido)
                {
                    Console.WriteLine("Não foi possível remover o cliente");
                    return;
                }

                Console.WriteLine("Cliente removido com sucesso!");

                break;
            }
    }

    Console.ReadKey();
}


static void Menu()
{
    Console.Clear();

    Console.WriteLine("=== MENU PRINCIPAL ===");
    Console.WriteLine("1 - Cadastrar Clientes");
    Console.WriteLine("2 - Exibir Clientes");
    Console.WriteLine("3 - Buscar Cliente");
    Console.WriteLine("4 - Editar Cliente");
    Console.WriteLine("4 - Excluir Clientes");
    Console.WriteLine("5 - Sair");
    Console.Write("\nEscolha uma opção: ");
}
