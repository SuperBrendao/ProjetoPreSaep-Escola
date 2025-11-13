using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EscolaPresSaep
{
    public partial class Form1 : Form
    {
        public Form1()
        { 
            InitializeComponent();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            TelaUser prof= new TelaUser("professor");
            prof.Show();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            TelaUser aluno = new TelaUser("aluno");
            aluno.Show();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            TelaTurma t = new TelaTurma();
            t.Show();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            TelaBoletim b = new TelaBoletim();
            b.Show();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            TelaMatricula t = new TelaMatricula();
            t.Show();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            TelaMateria m = new TelaMateria();
            m.Show();
        }

        
    }
}
