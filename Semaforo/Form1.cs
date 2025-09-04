using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Semaforo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
           
            InitializeComponent();
        }

        int segundos = 0;

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
            pctSemaforo.Image = Properties.Resources.semaforo_vermelho;
        }

        private void btnLigar_Click(object sender, EventArgs e)
        {
            tempo.Start();
            
        }

        private void tempo_Tick(object sender, EventArgs e)
        {
            segundos++;
            if (segundos == 5)
            {
                pctSemaforo.Image = Properties.Resources.semaforo_verde;
            }
            else if (segundos == 10)
            {
                pctSemaforo.Image = Properties.Resources.semaforo_amarelo;
            }
            else if (segundos == 13)
            {
                pctSemaforo.Image = Properties.Resources.semaforo_vermelho;
                segundos = 0;
            }
        }

        private void btnDesligar_Click(object sender, EventArgs e)
        {
            tempo.Stop();
        }
    }
}
