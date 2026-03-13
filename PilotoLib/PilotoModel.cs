namespace PilotoLib;

public class PilotoModel
{
    public PilotoModel(string nome, int idade)
    {
        Nome = nome;
        Idade = idade;
    }

    public string Nome { get; set; }
    public int Idade { get; set; }
}
