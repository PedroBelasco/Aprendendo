using EquipeLib;
using PilotoLib;
using VendaLib;

PilotoModel piloto1 = new("Larissa", 16);
PilotoModel piloto2 = new("Livia", 17);


EquipeModel equipe = new("Ferrari");
equipe.AdicionarPiloto(piloto1);
equipe.AdicionarPiloto(piloto2);

foreach(var piloto in equipe.Pilotos) 
{ 
    Console.WriteLine("Equipe " + piloto.Nome);
    Console.WriteLine("Nome " + piloto.Nome);
    Console.WriteLine("Idade " + piloto.Idade);
}



