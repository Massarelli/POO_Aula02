using POO_Aula02.Classes;

bool rodarSistema = true;

while (rodarSistema)
{
    Console.Clear();
    Console.WriteLine("=== SISTEMA DE GESTÃO ===");
    Console.WriteLine("1 - Cadastrar Produto e Gerenciar Estoque");
    Console.WriteLine("2 - Cadastrar Funcionário");
    Console.WriteLine("0 - Sair do Sistema");
    Console.Write("\nEscolha uma opção: ");
    
    string opcaoPrincipal = Console.ReadLine() ?? "";

    switch (opcaoPrincipal)
    {
        case "1":
            ExecutarFluxoProduto();
            break;
        case "2":
            ExecutarFluxoFuncionario();
            break;
        case "0":
            rodarSistema = false;
            Console.WriteLine("Encerrando...");
            break;
        default:
            Console.WriteLine("Opção inválida!");
            Thread.Sleep(1000); // Pausa de 1 segundo
            break;
    }
}

// --- MÉTODOS PARA ORGANIZAR O CÓDIGO ---

void ExecutarFluxoProduto()
{
    Console.Clear();
    Produto? meuProduto = null;
    while (meuProduto == null)
    {
        try
        {
            Console.WriteLine("--- Cadastro de Produto ---");
            Console.Write("Nome: ");
            string nome = Console.ReadLine() ?? "";
            Console.Write("Preço: ");
            double preco = double.Parse(Console.ReadLine() ?? "0");

            meuProduto = new Produto(nome, preco);
        }
        catch (Exception ex) { Console.WriteLine($"❌ {ex.Message}"); Aguardar(); }
    }

    bool gerenciar = true;
    while (gerenciar)
    {
        try
        {
            meuProduto.ApresentaInformacoes();
            Console.WriteLine("\n1-Adicionar | 2-Remover | 0-Voltar");
            string op = Console.ReadLine() ?? "";
            if (op == "0") break;

            Console.Write("Quantidade: ");
            int qtd = int.Parse(Console.ReadLine() ?? "0");

            if (op == "1") meuProduto.AdicionarEstoque(qtd);
            else if (op == "2") meuProduto.RemoverEstoque(qtd);
        }
        catch (Exception ex) { Console.WriteLine($"⚠️ {ex.Message}"); Aguardar(); }
    }
}

void ExecutarFluxoFuncionario()
{
    Console.Clear();
    Funcionario? func = null;
    while (func == null)
    {
        try
        {
            Console.WriteLine("--- Cadastro de Funcionário ---");
            Console.Write("Nome: ");
            string nome = Console.ReadLine() ?? "";
            Console.Write("Salário: ");
            double salario = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("Carga Horária: ");
            int carga = int.Parse(Console.ReadLine() ?? "0");

            func = new Funcionario(nome, salario, carga);
            func.ApresentaInformacoes();
            Aguardar();
        }
        catch (Exception ex) { Console.WriteLine($"⚠️ {ex.Message}"); Aguardar(); }
    }
}

void Aguardar()
{
    Console.WriteLine("\nPressione qualquer tecla...");
    Console.ReadKey();
    Console.Clear();
}
