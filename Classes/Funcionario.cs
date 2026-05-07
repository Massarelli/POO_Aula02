namespace POO_Aula02.Classes;

public class Funcionario
{
    private string Nome = string.Empty;
    private double Salario;
    private int CargaHoraria;

    public Funcionario(string nome, double salario, int cargaHoraria)
    {
        
        // Valida primeiro
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome inválido");
        // Usamos os Setters aqui para evitar repetição de código de validação
        SetNome(nome);
        SetSalario(salario);
        SetCargaHoraria(cargaHoraria);
    }

    public void ApresentaInformacoes()
    {
        Console.WriteLine($"\n✅ DADOS REGISTRADOS:");
        Console.WriteLine($"NOME: {Nome} | SALÁRIO: R$ {Salario:F2} | CARGA HORÁRIA: {CargaHoraria}h");
    }

    public void SetNome(string novoNome)
    {
        if (string.IsNullOrWhiteSpace(novoNome))
            throw new ArgumentException("O nome não pode estar vazio.");
        Nome = novoNome;
    }

    public void SetSalario(double novoSalario)
    {
        if (novoSalario < 0)
            throw new ArgumentException("O salário não pode ser negativo.");
        Salario = novoSalario;
    }

    public void SetCargaHoraria(int novaCarga)
    {
        if (novaCarga < 1 || novaCarga > 12)
            throw new ArgumentException("A carga horária deve ser entre 1 e 12 horas.");
        CargaHoraria = novaCarga;
    }
}