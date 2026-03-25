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
    public partial class Exercicio5 : Form
    {
        public Exercicio5()
        {
            InitializeComponent();
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
			// Pegar texto do número e converter para int
			int numeroValor = Int32.Parse(txtNumero.Text);

			// Verificar se o valor é multiplo de 5 ou é maior que 50
			if (numeroValor > 50 && numeroValor % 5 == 0) 
			{
				MessageBox.Show("O valor " + numeroValor + " é maior que 50 e multiplo de 5!");
			}
			// Verificar se o valor é maior que 50
			else if (numeroValor > 50)
			{
				MessageBox.Show("O valor " + numeroValor + " é maior que 50!");
			}
			// Verificar se o valor é multiplo de 5
			else if (numeroValor % 5 == 0)
			{
				MessageBox.Show("O valor " + numeroValor + " é multiplo de 5!");
			}
			// Se não entrar em nenhuma condição o valor não é multiplo de 5 nem maior que 50
			else
			{
				MessageBox.Show("O valor " + numeroValor + " não é multiplo de 5 ou maior que 50!");
			}
		}
    }
}
