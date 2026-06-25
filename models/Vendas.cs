using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loja_2bim_DS.models
{
    public class Vendas
    {
        public string forma_pagamento;
        public string status;
        public string desconto;
        public string valor_bruto;
        public string valor_liquido;
        public string hora_venda;
        public string nota_fiscal;
        public Estoque estoque;
        public Produtos products;
        public Vendedor sellers;


        public Vendas(string forma_pagamento, string status, string desconto, string valor_bruto, string valor_liquido, string hora_venda, string nota_fiscal,  Estoque estoque , Produtos products ,Vendedor sellers)
        {
            setForma_pagamento(forma_pagamento);
            setStatus(status);
            setDesconto(desconto);
            setValor_bruto(valor_bruto);
            setValor_liquido(valor_liquido);
            setHora_venda(hora_venda);
            setNota_fiscal(nota_fiscal);
           this.products = products;
            this.sellers = sellers;
            this.estoque = estoque;
            
        }


        public string getForma_pagamento()
        {
            return forma_pagamento;
        }


        public string getStatus()
        {
            return status;
        }

        public string getDesconto()
        {
            return desconto;
        }


        public string getValor_bruto()
        {
            return valor_bruto;
        }

        public string getValor_liquido()
        {
            return valor_liquido;
        }

        public string getHora_venda()
        {
            return hora_venda;
        }

        public string getNota_fiscal()
        {
            return nota_fiscal;
        }
      
        


        public void setForma_pagamento(string forma_pagamento)
        {
            this.forma_pagamento = forma_pagamento;
        }

        public void setStatus(string status)
        {
            this.status = status;
        }

        public void setDesconto(string desconto)
        {
            this.desconto = desconto;
        }

        public void setValor_bruto(string valor_bruto)
        {
            this.valor_bruto = valor_bruto;
        }

        public void setValor_liquido(string valor_liquido)
        {
            this.valor_liquido = valor_liquido;
        }

        public void setHora_venda(string hora_venda)
        {
            this.hora_venda = hora_venda;
        }

        public void setNota_fiscal(string nota_fiscal)
        {
            this.nota_fiscal = nota_fiscal;
        }


        

    

        public void setSellers (int id_vendedor, string dados_bancarios, string num_contrato , Usuario data_user)
        {
            this.sellers = new Vendedor ( id_vendedor, dados_bancarios, num_contrato ,  data_user);
        }
    }
}
