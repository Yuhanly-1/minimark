using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MINIMARKET
{
    public partial class carga : Form
    {
        public carga()
        {
            InitializeComponent();
        }

        int conteo = 0;

        private void tmr_Tick(object sender, EventArgs e)
        {
            conteo++;

            lblPorcentaje.Text = conteo + "%";

            if(conteo == 100)
            {
                tmr.Stop();
                new inicio().Show();
                this.Hide();
                
            }
        }

        private void carga_Load(object sender, EventArgs e)
        {

        }

        private void lblPorcentaje_Click(object sender, EventArgs e)
        {

        }
    }
}
