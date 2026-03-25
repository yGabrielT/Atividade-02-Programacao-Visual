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
    public partial class Atividade02 : Form
    {
        public Atividade02()
        {
            InitializeComponent();
        }

        private void btnExec1_Click(object sender, EventArgs e)
        {
            Exercicio1 exec1Form = new Exercicio1();
            exec1Form.ShowDialog();
        }

        private void btnExec2_Click(object sender, EventArgs e)
        {
			Exercicio2 exec2Form = new Exercicio2();
			exec2Form.ShowDialog();
		}

        private void btnExec3_Click(object sender, EventArgs e)
        {
			Exercicio3 exec3Form = new Exercicio3();
			exec3Form.ShowDialog();
		}

        private void btnExec4_Click(object sender, EventArgs e)
        {
			Exercicio4 exec4Form = new Exercicio4();
			exec4Form.ShowDialog();
		}

        private void btnExec5_Click(object sender, EventArgs e)
        {
			Exercicio5 exec5Form = new Exercicio5();
			exec5Form.ShowDialog();
		}

        private void btnExec6_Click(object sender, EventArgs e)
        {
			Exercicio6 exec6Form = new Exercicio6();
			exec6Form.ShowDialog();
		}
    }
}
