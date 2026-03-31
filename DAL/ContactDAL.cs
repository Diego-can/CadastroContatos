using CadastroContatos.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CadastroContatos.DAL
{
    public class ContactDAL
    {
        private string conection = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=|DataDirectory|\Banco\auebd.mdb;";
        public int ObterProximoId()
        {
            using (OleDbConnection conn = new OleDbConnection(conection))
            {
                conn.Open();
                string sql = "SELECT MAX(CodContato) FROM Contatos";
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                var result = cmd.ExecuteScalar();
                if (result == DBNull.Value)
                    return 1;
                return Convert.ToInt32(result) + 1;
            }
        }
        public List<Contact> Listar()
        {
            List<Contact> list = new List<Contact>();
            using (OleDbConnection conn = new OleDbConnection(conection))
            {
                conn.Open();
                string sql = "SELECT * FROM Contatos";
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Contact
                    {
                        CodContato = Convert.ToInt32(reader["CodContato"]),
                        Nome = reader["Nome"].ToString(),
                        Sexo = reader["Sexo"].ToString(),
                        Cidade = reader["Cidade"].ToString(),
                        Data = Convert.ToDateTime(reader["Data"])
                    });
                }
            }
            return list;
        }
        public void Inserir(Contact c)
        {
            using (OleDbConnection conn = new OleDbConnection(conection))
            {
                conn.Open();
                int novoId = ObterProximoId();
                string sql = "INSERT INTO Contatos (CodContato, Nome, Sexo, Data, Cidade) VALUES (?, ?, ?, ?, ?)";
                using (OleDbCommand cmd = new OleDbCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = sql;
                    cmd.Parameters.Add("?", OleDbType.Integer).Value = novoId;
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = c.Nome;
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = c.Sexo;
                    cmd.Parameters.Add("?", OleDbType.Date).Value = c.Data;
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = c.Cidade;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Excluir(int id)
        {
            using (OleDbConnection conn = new OleDbConnection(conection))
            {
                conn.Open();
                string sql = "DELETE FROM Contatos WHERE CodContato = ?";
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.Add("@CodContato", OleDbType.Integer).Value = id;
                cmd.Parameters.AddWithValue("@CodContato", id);
                cmd.ExecuteNonQuery();
            }
        }
        public void Atualizar(Contact c)
        {
            using (OleDbConnection conn = new OleDbConnection(conection))
            {
                conn.Open();
                string sql = "UPDATE Contatos SET Nome=?, Sexo=?, Data=?, Cidade=? WHERE CodContato=?";
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.Add("@Nome", OleDbType.VarChar).Value = c.Nome;
                cmd.Parameters.Add("@Sexo", OleDbType.VarChar).Value = c.Sexo;
                cmd.Parameters.Add("@Data", OleDbType.Date).Value = c.Data;
                cmd.Parameters.Add("@Cidade", OleDbType.VarChar).Value = c.Cidade;
                cmd.Parameters.Add("@CodContato", OleDbType.Integer).Value = c.CodContato;
                cmd.ExecuteNonQuery();
            }
        }
    } 
}
