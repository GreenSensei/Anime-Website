using Logic_Layer_Service;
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
        private readonly IServiceProvider _serviceProvider;

        public UC_Anime(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        private void addUserControl(UserControl userControl)
        {
            panelContainer.Controls.Clear();
            panelContainer.Controls.Add(userControl);
            userControl.BringToFront();
        }

        private void btn_AddAnime_Click(object sender, EventArgs e)
        {
            var animeService = (AnimeService)_serviceProvider.GetService(typeof(AnimeService));

            UC_AddAnime uc = new UC_AddAnime(animeService);
            addUserControl(uc);
        }

        private void btn_EditAnime_Click(object sender, EventArgs e)
        {
            UC_EditAnime uc = new UC_EditAnime();
            addUserControl(uc);
        }
    }
}
