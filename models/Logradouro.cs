using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loja_2bim_DS.models
{
    public class Logradouro
    {
        private int id_logradouro;
        private string cep;
        private string rua;
        private string cidade;
        private string descricao;
        private string bairro;
        private int numero;

        public Logradouro(int id_logradouro, string cep, string rua, string cidade, string descricao, string bairro, int numero)
        {
            setId_logradouro(id_logradouro);
            setCep(cep);
            setRua(rua);
            setCidade(cidade);
            setDescricao(descricao);
            setBairro(bairro);
            setNumero(numero);

        }


        public int getId_logradouro()
        {
            return id_logradouro;
        }
        public string getCep()
        {
            return cep;
        }

        public string getRua()
        {
            return rua;
        }

        public string getCidade()
        {
            return cidade;
        }

        public int getNumero()
        {
            return numero;
        }

        public string getDescricao()
        {
            return descricao;
        }

        public string getBairro()
        {
            return bairro;
        }

        public void setId_logradouro(int id_logradouro)
        {
            this.id_logradouro = id_logradouro;
        }

        public void setCep(string cep)
        {
            this.cep = cep;
        }

        public void setRua(string rua)
        {
            this.rua = rua;
        }

        public void setCidade(string cidade)
        {
            this.cidade = cidade;
        }

        public void setBairro(string bairro)
        {
            this.bairro = bairro;
        }

        public void setDescricao(string descricao)
        {
            this.descricao = descricao;
        }

        public void setNumero(int numero)
        {
            this.numero = numero;
        }
    }

}
