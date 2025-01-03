using Kiroku_Desktop.UserControls;
using Logic_Layer_Service;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

namespace Kiroku_Desktop
{
    public partial class Main : Form
    {
        private readonly IServiceProvider _serviceProvider;

        public Main(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
            InitializeComponent();
        }

        private void addUserControl(UserControl userControl)
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(userControl);
            userControl.BringToFront();
        }

        private void btn_RouteAnime_Click(object sender, EventArgs e)
        {
            UC_Anime uc = new UC_Anime(_serviceProvider);
            addUserControl(uc);
        }

        private void btn_RouteComments_Click(object sender, EventArgs e)
        {
            UC_Comments uc = new UC_Comments(_serviceProvider);
            addUserControl(uc);
        }

        private void btn_RouteUsers_Click(object sender, EventArgs e)
        {
            UC_Users uc = new UC_Users(_serviceProvider);
            addUserControl(uc);
        }
    }
}
