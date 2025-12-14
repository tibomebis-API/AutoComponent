using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tekla.Common.Geometry;
using Tekla.Structures;


namespace v1_AutoComponent
{
    public partial class v1AutoComponent : Form
    {
        public v1AutoComponent()
        {
            InitializeComponent();
        }

        private void button_OK_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
