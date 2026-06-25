using Loja_2bim_DS.models;

class Program
{
    static void Main(string[] args)
    {
        
        Logradouro endereco = new Logradouro(1, "12345-678", "Rua das Flores", "São Paulo", "Próximo ao metrô", "Centro", 100);
        Usuario usuarioVendedor = new Usuario("vendedor@email.com", "senha123", "Julia Berbet", "123.456.789-00", 10, endereco);
        Usuario usuarioCliente = new Usuario("cliente@email.com", "senha456", "Gabi Gutierrez", "987.654.321-11", 11, endereco);
        Vendedor vendedor = new Vendedor(1, "Banco Julinhas.corp- Ag 1234 - CC 56789", "CONTRATO-2026-001", usuarioVendedor);
        Cliente cliente = new Cliente(1);
        cliente.setData_user("cliente@email.com", "senha456", "Ana Souza", "987.654.321-11", 11, endereco);
        Produtos produto = new Produtos(101, "Unidade", "150.00", "90.00", "Sistema bem feito (Julinha trabalha certo)");
        Estoque estoqueProduto = new Estoque(501, "25/06/2026", "25/06/2026", 100, 10, 50);
        Vendas novaVenda = new Vendas(
            "Cartão de Crédito", 
            "Concluída", 
            "10.00", 
            "150.00", 
            "140.00", 
            "20:15", 
            "NF-99823", 
            estoqueProduto, 
            produto, 
            vendedor
        );

       
        Console.WriteLine($"Venda realizada por: {novaVenda.sellers.getData_user().getName()}");
        Console.WriteLine($"Produto vendido: {novaVenda.products.getCategoria()}");
    }
}