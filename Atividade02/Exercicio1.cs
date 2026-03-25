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
    public partial class Exercicio1 : Form
    {
        public Exercicio1()
        {
            InitializeComponent();
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
			// Pegar texto do número e converter para int
			int numeroValor = Int32.Parse(txtNumero.Text);

			// Verificar se o valor esta entre 10 ou 50
			if (numeroValor >= 10 && numeroValor <= 50)
			{
				MessageBox.Show("O valor " + numeroValor + " está entre 10 e 50!");
			}
			else
			{
				MessageBox.Show("O valor " + numeroValor + " não está entre 10 e 50!");
			}
		}
    }
}
