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
    public partial class Exercicio3 : Form
    {
        public Exercicio3()
        {
            InitializeComponent();
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
			// Pegar texto do número e converter para int
			int numeroValor = Int32.Parse(txtNumero.Text);

            // Verificar se o valor é par e é maior que 100


            if (numeroValor > 100 && numeroValor % 2 == 0)
            {
                MessageBox.Show("O valor " + numeroValor + " é par e maior que 100!");
            }
            else
            {
                MessageBox.Show("O valor " + numeroValor + " não é par e maior que 100!");
            }
		}

        private void txtNumero_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblNumero_Click(object sender, EventArgs e)
        {

        }
    }
}
