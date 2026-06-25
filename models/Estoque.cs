using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loja_2bim_DS.models
{
    public class Estoque
    {
        private string data_ultima_entrada;
        private string data_ultima_saida;
        private int qnt_max;
        private int qnt_min;
        private int qnt_atual;
        private int id_estoque;


        public Estoque(int id_estoque, string data_ultima_entrada, string data_ultima_saida, int qnt_max, int qnt_min,  int qnt_atual)
        {
            setId_estoque(id_estoque);
            setQnt_max(qnt_max);
            setQnt_min(qnt_min);
            setQnt_atual(qnt_atual);
            setData_ultima_entrada(data_ultima_entrada);
            setData_ultima_saida(data_ultima_saida);

        }



        public int getId_estoque()
        {
            return id_estoque;
        }

        public string getData_ultima_entrada()
        {
            return data_ultima_entrada;
        }

        public string getData_ultima_saida()
        {
            return data_ultima_saida;
        }

        public int getQnt_max()
        {
            return qnt_max;
        }

        public int getQnt_min()
        {
            return qnt_min;
        }

        public int getQnt_atual()
        {
            return qnt_atual;
        }


        public void setQnt_atual(int qnt_atual)
        {
            this.qnt_atual = qnt_atual;
        }

        public void setQnt_max(int qnt_max)
        {
            this.qnt_max = qnt_max;
        }

        public void setQnt_min(int qnt_min)
        {
            this.qnt_min = qnt_min;
        }

        public void setData_ultima_entrada(string data_ultima_entrada)
        {
            this.data_ultima_entrada = data_ultima_entrada;
        }

        public void setData_ultima_saida(string data_ultima_saida)
        {
            this.data_ultima_saida = data_ultima_saida;
        }

        public void setId_estoque(int id_estoque)
        {
            this.id_estoque = id_estoque;
        }



    }
}
