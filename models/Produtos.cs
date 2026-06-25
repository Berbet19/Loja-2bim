using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loja_2bim_DS.models
{

    public class Produtos
    {
        public int id_produto;
        public string unidade_medida;
        public string preco_venda;
        public string custo;
        public string categoria;
       

        public Produtos(int id_produto, string unidade_medida, string preco_venda, string custo,string categoria )
        {
            setId_produto(id_produto);
            setUnidade_medida(unidade_medida);
            setPreco_venda(preco_venda);
            setCusto(custo);
            setCategoria(categoria);

        }

        public int getId_produto()
        {
            return id_produto;
        }

        public string getUnidade_medida()
        {
            return unidade_medida;
        }

        public string getPreco_venda()
        {
            return preco_venda;
        }

        public string getCusto()
        {
            return custo;
        }

        public string getCategoria()
{
    return categoria;
}

public void setCategoria(string categoria)
{
    this.categoria = categoria;
}



        public void setId_produto(int id_produto)
        {
            this.id_produto = id_produto;
        }

        public void setUnidade_medida(string unidade_medida)
        {
            this.unidade_medida = unidade_medida;
        }

        public void setPreco_venda(string preco_venda)
        {
            this.preco_venda = preco_venda;
        }

        public void setCusto(string custo)
        {
            this.custo = custo;
        }

        




    }
}
