using PilotoLib;

namespace EquipeLib;

public class EquipeModel
{
    public EquipeModel(string nome)
    {
        Nome = nome;
    }

    public string Nome { get; set; }
    private List<PilotoModel> _pilotos = [];
    public IReadOnlyList<PilotoModel> Pilotos => _pilotos;

    public void AdicionarPiloto(PilotoModel piloto) 
    { 
        if (_pilotos.Count >= 2) 
        {
            throw new ArgumentException("Limite de pilotos atingidos");
        }

        _pilotos.Add(piloto);
        Console.WriteLine(piloto.Nome + "entrou na equipe " + Nome);


    }
    
}
