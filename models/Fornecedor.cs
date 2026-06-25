using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loja_2bim_DS.models
{
    public class Fornecedor
    {
        private int id_fornecedor;
        private string dados_bancarios;
        private string status;
        private Usuario data_user;

        public Fornecedor(int id_fornecedor, string dados_bancarios, string status)
        {
            setId_fornecedor(id_fornecedor);
            setDados_bancarios(dados_bancarios);
            setStatus(status);
        }

        public int getId_fornecedor()
        {
            return id_fornecedor;
        }

        public string getDados_bancarios()
        {
            return dados_bancarios;
        }

        public string getStatus()
        {
            return status;
        }

        public void setId_fornecedor(int id_fornecedor)
        {
            this.id_fornecedor = id_fornecedor;
        }

        public void setDados_bancarios(string dados_bancarios)
        {
            this.dados_bancarios = dados_bancarios;
        }

        public void setStatus(string status)
        {
            this.status = status;
        }

        public Usuario getData_user()
        {
            return data_user;
        }

        public void setData_user(string email, string password, string name, string cpf, int id_usuario, Logradouro address)
        {
            this.data_user = new Usuario (email, password, name, cpf, id_usuario, address);
        }







    }
}
