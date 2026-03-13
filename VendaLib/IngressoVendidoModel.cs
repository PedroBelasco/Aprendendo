namespace VendaLib;

public class IngressoVendidoModel
{
    internal IngressoVendidoModel(string descricao, decimal valor) 
    {
        Descricao = descricao;
        Valor = valor;
    }
    public string Descricao { get; set; }
    public decimal Valor { get; set; }
}
