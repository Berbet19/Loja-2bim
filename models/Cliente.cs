using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loja_2bim_DS.models
{
    public class Cliente
    {
        private int id_cliente;
        private Usuario data_user;


        public Cliente(int id_cliente)
        {
            setId_cliente(id_cliente);

        }

        public int getId_cliente()
        {
            return id_cliente;

        }

        public void setId_cliente(int id_cliente)
        {
            this.id_cliente = id_cliente;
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
