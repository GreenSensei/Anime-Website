using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kiroku_Desktop.UserControls
{
    public partial class UC_Anime : UserControl
    {
        public UC_Anime()
        {
            InitializeComponent();
        }
        private void addUserControl(UserControl userControl)
        {
            panelContainer.Controls.Clear();
            panelContainer.Controls.Add(userControl);
            userControl.BringToFront();
        }
        private void btn_AddAnime_Click(object sender, EventArgs e)
        {
            UC_AddAnime uc = new UC_AddAnime();
            addUserControl(uc);
        }

        private void btn_EditAnime_Click(object sender, EventArgs e)
        {
            UC_EditAnime uc = new UC_EditAnime();
            addUserControl(uc);
        }
    }
}
