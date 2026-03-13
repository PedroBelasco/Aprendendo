using System;
using System.Collections.Generic;
using System.Text;

namespace VendaLib
{
    public class VendaModel
    {
        public string NomeCliente { get; set; }
        private List<IngressoVendidoModel> _ingressos = [];

        public VendaModel(string nomeCliente)
        {
            NomeCliente = nomeCliente;
        }

        public IReadOnlyList<IngressoVendidoModel> Ingressos => _ingressos;
        public void GerarIngresso(string descricao, decimal valor) 
        { 
            if(valor < 0)
            {
                throw new ArgumentException("O valor nao pode ser menor do que zero");
            }
            IngressoVendidoModel dados = new(descricao, valor);
            _ingressos.Add(dados);
        }
    }
}
