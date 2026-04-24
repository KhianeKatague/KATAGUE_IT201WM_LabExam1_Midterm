using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KATAGUE_IT201WM_LabExam1_Midterm.Forms;

namespace KATAGUE_IT201WM_LabExam1_Midterm
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void jeePOSIncToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PosAdmin posAdminForm = new PosAdmin();
            posAdminForm.MdiParent = this;
            posAdminForm.Show();
        }

        private void jeePOSOrderingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PosOrdering posOrderingForm = new PosOrdering();
            posOrderingForm.MdiParent = this;
            posOrderingForm.Show();
        }

        private void simplePOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PosAdmin posAdminForm = new PosAdmin();
            posAdminForm.MdiParent = this;
            posAdminForm.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void jeePOSIncToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            PosAdmin posAdminForm = new PosAdmin();
            posAdminForm.MdiParent = this;
            posAdminForm.Show();
        }

        private void jeePOSOrderingToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            PosOrdering posOrderingForm = new PosOrdering();
            posOrderingForm.MdiParent = this;
            posOrderingForm.Show();
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }
    }
}
