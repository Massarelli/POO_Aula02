namespace POO_Aula02.Classes;

public class Produto
{
    private string Nome = string.Empty;
    private double Preco;
    private int Estoque;

    public Produto(string nome, double preco)
    {
        SetNome(nome);
        SetPreco(preco);
        Estoque = 0; // Começa zerado conforme a regra
    }

    public void SetNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome do produto é obrigatório.");
        Nome = nome;
    }

    public void SetPreco(double preco)
    {
        if (preco <= 0)
            throw new ArgumentException("O preço deve ser maior que zero.");
        Preco = preco;
    }

    public void AdicionarEstoque(int quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("A quantidade para adicionar deve ser maior que zero.");
        
        Estoque += quantidade;
    }

    public void RemoverEstoque(int quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("A quantidade para remover deve ser maior que zero.");
        
        if (quantidade > Estoque)
            throw new ArgumentException($"Estoque insuficiente! Você tentou remover {quantidade}, mas só existem {Estoque} em estoque.");

        Estoque -= quantidade;
    }

    public void ApresentaInformacoes()
    {
        Console.WriteLine($"\n📦 PRODUTO: {Nome} | PREÇO: R$ {Preco:F2} | ESTOQUE: {Estoque} un");
    }

    // Getters
    public string GetNome() => Nome;
    public double GetPreco() => Preco;
    public int GetEstoque() => Estoque;
}