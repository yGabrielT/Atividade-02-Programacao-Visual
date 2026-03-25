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
    public partial class Exercicio2 : Form
    {
        public Exercicio2()
        {
            InitializeComponent();
        }

        private void btnAutenticar_Click(object sender, EventArgs e)
        {
			// Pegar usuario e senha dos textboxs
			string usuarioValor = txtUsuario.Text;
			string senhaValor = txtSenha.Text;

			// Verificar se os valores coincidem a joao1 e 1234
			if (usuarioValor == "joao1" && senhaValor == "1234")
			{
				MessageBox.Show("Acesso garantido!");
			}
			else
			{
				MessageBox.Show("Acesso negado!");
			}
		}
    }
}
