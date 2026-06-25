using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loja_2bim_DS.models
{
    public class Vendedor
    {
        public int id_vendedor;
        public string dados_bancarios;
        public string num_contrato;
        private Usuario data_user;


        public Vendedor(int id_vendedor, string dados_bancarios, string num_contrato , Usuario data_user)
        {
            setId_vendedor(id_vendedor);
            setDados_bancarios(dados_bancarios);
            setNum_contrato(num_contrato);
          this.data_user = data_user;
        }

        public int getId_vendedor()
        {
            return id_vendedor;
        }

        public string getDados_bancarios()
        {
            return dados_bancarios;
        }

        public string getNum_contrato()
        {
            return num_contrato;
        }

        public void setId_vendedor(int id_vendedor)
        {
            this.id_vendedor = id_vendedor;
        }

        public void setDados_bancarios(string dados_bancarios)
        {
            this.dados_bancarios = dados_bancarios;
        }

        public void setNum_contrato(string num_contrato)
        {
            this.num_contrato = num_contrato;
        }


        public Usuario getData_user()
        {
            return data_user;
        }

        public void setData_user(string email, string password, string name, string cpf, int id_usuario, Logradouro address)
        {
            this.data_user = new Usuario(email, password, name, cpf, id_usuario, address);
        }

    }
}
