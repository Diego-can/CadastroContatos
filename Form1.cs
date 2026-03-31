using CadastroContatos.DAL;
using CadastroContatos.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CadastroContatos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            rbMasculino.Checked = true;
            CarregarContatos();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow == null)
            {
                MessageBox.Show("Selecione um registro!");
                return;
            }
            int id = Convert.ToInt32(dgvContacts.CurrentRow.Cells["CodContato"].Value);
            if (MessageBox.Show("Deseja excluir?", "Confirmação",
        MessageBoxButtons.YesNo) == DialogResult.No)
            {
                return;
            }
            new ContactDAL().Excluir(id);
            MessageBox.Show("Excluído!");
            CarregarContatos();
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow == null)
            {
                MessageBox.Show("Selecione um registro!");
                return;
            }
            string sexo = rbMasculino.Checked ? "M" : "F";

            int id = Convert.ToInt32(dgvContacts.CurrentRow.Cells["CodContato"].Value);
            DateTime dataOriginal = Convert.ToDateTime(
            dgvContacts.CurrentRow.Cells["Data"].Value
            );

            var c = new Contact
            {
                CodContato = id,
                Nome = txtNome.Text,
                Cidade = txtCidade.Text,
                Sexo = sexo,
                Data = dataOriginal
            };

            new ContactDAL().Atualizar(c);
            MessageBox.Show("Atualizado!");
            CarregarContatos();
        }

        private void btnInserir_Click(object sender, EventArgs e)
        {
            string sexo = rbMasculino.Checked ? "M" : "F";

            var c = new Contact
            {
                Nome = txtNome.Text,
                Cidade = txtCidade.Text,
                Sexo = sexo,
                Data = DateTime.Now
            };
            new ContactDAL().Inserir(c);
            MessageBox.Show("Inserido!");
            CarregarContatos();
            txtNome.Clear();
            txtCidade.Clear();
            rbMasculino.Checked = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var contacts = new ContactDAL().Listar();
            if (contacts.Count == 0)
            {
                txtRelatorio.Text = "Nenhum contato cadastrado.";
                return;
            }
            var sb = new System.Text.StringBuilder();
            int total = contacts.Count;
            int homens = contacts.Count(c => c.Sexo == "M");
            int mulheres = contacts.Count(c => c.Sexo == "F");
            sb.AppendLine("Analise dos contatos:");
            sb.AppendLine($". Número de contatos no banco de dados: {total}, sendo {homens} homens e {mulheres} mulheres");
            var porCidade = contacts.GroupBy(c => c.Cidade);

            foreach (var cidade in porCidade)
            {
                sb.AppendLine($". Contatos em {cidade.Key.ToUpper()}:");
                var porMes = cidade
                .GroupBy(c => c.Data.Month)
                .OrderBy(g => g.Key);
                foreach (var mes in porMes)
                {
                    string nomeMes = new DateTime(1, mes.Key, 1).ToString("MMMM");
                    int totalMes = mes.Count();
                    int h = mes.Count(c => c.Sexo == "M");
                    int m = mes.Count(c => c.Sexo == "F");
                    sb.AppendLine($". {nomeMes}: {totalMes}, {h} homens e {m} mulheres");
                }
            }
            txtRelatorio.Text = sb.ToString();
        }

        private void CarregarContatos()
        {
            dgvContacts.DataSource = new ContactDAL().Listar();

        }

        private void dgvContacts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvContacts.CurrentRow != null)
            {
                txtNome.Text = dgvContacts.CurrentRow.Cells["Nome"].Value.ToString();
                txtCidade.Text = dgvContacts.CurrentRow.Cells["Cidade"].Value.ToString();
                string sexo = dgvContacts.CurrentRow.Cells["Sexo"].Value.ToString();

                rbMasculino.Checked = sexo == "M";
                rbFeminino.Checked = sexo == "F";
            }
        }
    }
}
