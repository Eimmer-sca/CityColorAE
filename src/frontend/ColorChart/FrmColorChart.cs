using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace colorchart
{
    public partial class FrmColorChart : Form
    {
        public FrmColorChart()
        {
            InitializeComponent();
        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
                zgcMain.GraphPane.CurveList.Clear();
                double[] x = { 1, 2, 3 };
                double[] y = { 10, 20, 15 };
                var pane = zgcMain.GraphPane;
                pane.AddBar("Demo", x, y, System.Drawing.Color.SteelBlue);
                zgcMain.AxisChange();
                zgcMain.Invalidate();
        }
    }
}
