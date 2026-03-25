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
    public partial class Exercicio4 : Form
    {
        public Exercicio4()
        {
            InitializeComponent();
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
			// Pegar texto do número e converter para int
			int idadeValor = Int32.Parse(txtIdade.Text);

			// Verificar se a idade é maior ou igual a 16 e menor que 70
			if (idadeValor >= 16 && idadeValor < 70)
			{
				MessageBox.Show("Você tem idade suficiente para votar!");
			}
			// Caso for maior de 70
			else if (idadeValor >= 70) 
			{
				MessageBox.Show("Você tem idade suficiente para votar porém é opcional!");
			}
			// Caso seja menor de 18
			else
			{
				MessageBox.Show("Você não tem idade suficiente para votar!");
			}
		}
    }
}
