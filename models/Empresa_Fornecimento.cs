using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loja_2bim_DS.models
{
    public class Empresa_Fornecimento
    {
        private int id_empresa_fornecimento;
        private string cnpj;
        private string inscricao_estadual;
        public Logradouro address;

        public Empresa_Fornecimento(int id_empresa_fornecimento, string cnpj, string inscricao_estadual,  Logradouro address)
        {
            setId_empresa_fornecimento(id_empresa_fornecimento);
            setCnpj(cnpj);
            setInscricao_estadual(inscricao_estadual);
            this.address = address;
        }

        public int getId_empresa_fornecimento()
        {
            return id_empresa_fornecimento;
        }

        public string getCnpj()
        {
            return cnpj;
        }

        public string getInscricao_estadual()
        {
            return inscricao_estadual;
        }


        public void setId_empresa_fornecimento(int id_empresa_fornecimento)
        {
            this.id_empresa_fornecimento = id_empresa_fornecimento;
        }


        public void setCnpj(string cnpj)
        {
            this.cnpj = cnpj;
        }

        public void setInscricao_estadual(string inscricao_estadual)
        {
            this.inscricao_estadual = inscricao_estadual;
        }

        public  Logradouro getaddress(){
            return address;

        }

public void setAddress(Logradouro address)
{
    this.address = address;
}

        public void setAddress(int id_logradouro, string cep, string rua, string cidade, string descricao, string bairro, int numero)
        {
            this.address = new Logradouro(id_logradouro, cep, rua, cidade, descricao, bairro, numero);
        }
    }
}
