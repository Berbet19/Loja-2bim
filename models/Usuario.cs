using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loja_2bim_DS.models
{
    public class Usuario
    {
        private string email;
        private string password;
        private string name;
        private string cpf;
        private int id_usuario;
        public Logradouro address;


        public Usuario(string email, string password, string name, string cpf, int id_usuario, Logradouro address)
        {
            setEmail(email);
            setPassword(password);
            setName(name);
            setCpf(cpf);
          this.id_usuario = id_usuario;
            
        }

        public string getEmail()
        {
            return email;
        }

        public void setEmail(string email)
        {
            this.email = email;
        }


        public string getPassword()
        {
            return password;
        }

        public void setPassword(string password)
        {
            this.password = password;
        }

        public string getName()
        {
            return name;
        }

        public void setName(string name)
        {
            this.name = name;
        }

        public string getCpf()
        {
            return cpf;
        }

        public void setCpf(string cpf)
        {
            this.cpf = cpf;
        }

        public int getId_usuario()
        {
            return id_usuario;
        }


        public void setLogradouro(int id_logradouro, string cep, string rua, string cidade, string descricao, string bairro, int numero)
        {
            this.address = new Logradouro(id_logradouro, cep, rua, cidade, descricao, bairro, numero);
        }




    }
}
