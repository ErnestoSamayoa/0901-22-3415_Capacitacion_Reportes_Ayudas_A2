using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reportes
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Btn_ver_reportes_Click(object sender, EventArgs e)
        {
            //Abrir Formulario
            Reporte frm = new Reporte();
            frm.Show();

        }
    }
}
