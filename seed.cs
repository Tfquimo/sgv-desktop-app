using System;
using System.Data.SQLite;
using Dapper;

namespace SeedData
{
    class Program
    {
        static void Main()
        {
            string dbPath = @"c:\Users\Deoclecia\Documents\SGV\database.sqlite";
            string connectionString = $"Data Source={dbPath};Version=3;";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                // 1. Arroz (1kg)
                connection.Execute(@"INSERT INTO Produtos (CodigoInterno, CodigoBarras, Nome, Descricao, UnidadeMedida, PrecoCompra, PrecoVenda, QuantidadeEstoque, EstoqueMinimo, Ativo) 
                    VALUES ('PROD001', '123456001', 'Arroz Top 1kg', 'Arroz agulha 1kg', 'KG', 45.0, 65.0, 100, 10, 1)");

                // 2. Óleo (1L)
                connection.Execute(@"INSERT INTO Produtos (CodigoInterno, CodigoBarras, Nome, Descricao, UnidadeMedida, PrecoCompra, PrecoVenda, QuantidadeEstoque, EstoqueMinimo, Ativo) 
                    VALUES ('PROD002', '123456002', 'Óleo Alimentar 1L', 'Óleo vegetal refinado', 'L', 95.0, 130.0, 50, 5, 1)");

                // 3. Pão de Forma
                connection.Execute(@"INSERT INTO Produtos (CodigoInterno, CodigoBarras, Nome, Descricao, UnidadeMedida, PrecoCompra, PrecoVenda, QuantidadeEstoque, EstoqueMinimo, Ativo) 
                    VALUES ('PROD003', '123456003', 'Pão de Forma', 'Pão pack familiar', 'UN', 25.0, 45.0, 200, 20, 1)");

                // 4. Leite (1L)
                connection.Execute(@"INSERT INTO Produtos (CodigoInterno, CodigoBarras, Nome, Descricao, UnidadeMedida, PrecoCompra, PrecoVenda, QuantidadeEstoque, EstoqueMinimo, Ativo) 
                    VALUES ('PROD004', '123456004', 'Leite Longa Vida 1L', 'Leite UHT gordo', 'L', 60.0, 85.0, 150, 15, 1)");

                // 5. Açúcar (1kg)
                connection.Execute(@"INSERT INTO Produtos (CodigoInterno, CodigoBarras, Nome, Descricao, UnidadeMedida, PrecoCompra, PrecoVenda, QuantidadeEstoque, EstoqueMinimo, Ativo) 
                    VALUES ('PROD005', '123456005', 'Açúcar Castanho 1kg', 'Açúcar de cana', 'KG', 55.0, 75.0, 120, 12, 1)");

                Console.WriteLine("Produtos de teste inseridos com sucesso!");
            }
        }
    }
}
