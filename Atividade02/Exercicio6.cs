using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atividade02
{
    public partial class Exercicio6 : Form
    {
        public Exercicio6()
        {
            InitializeComponent();
        }

        private void btnAutenticar_Click(object sender, EventArgs e)
        {
			// Pegar usuario, senha e idade dos textboxs
			string usuarioValor = txtUsuario.Text;
			string senhaValor = txtSenha.Text;
			int idadeValor = Int32.Parse(txtIdade.Text);
			bool autorizacaoValor = chkAutorizacao.Checked;

			// Verificar se os valores coincidem a admin, 123 e idade maior ou igual a 18
			if (idadeValor >= 16)
			{
				if (autorizacaoValor == true) 
				{
					MessageBox.Show("Acesso garantido!");
				}
				else if (usuarioValor == "admin" && senhaValor == "123" && idadeValor >= 18)
				{
					MessageBox.Show("Acesso garantido!");
				}
			}
			else
			{
				MessageBox.Show("Acesso negado!");
			}
		}
    }
}
