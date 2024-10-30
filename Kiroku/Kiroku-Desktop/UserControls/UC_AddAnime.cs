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
    public partial class UC_AddAnime : UserControl
    {
        public UC_AddAnime()
        {
            InitializeComponent();
        }

        private void btn_AnimeImage_Click(object sender, EventArgs e)
        {
            string imageLocation = "";
            try
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "jpg files(.*jpg)|*.jpg| PNG files(.*png)|*.png| All Files(*.*)|*.*";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    imageLocation = dialog.FileName;
                    pic_Anime.ImageLocation = imageLocation;
                }
            }
            catch
            {
                MessageBox.Show("An Error Occured", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_ImportAnime_Click(object sender, EventArgs e)
        {
            string animeName = txt_Title.Text.Trim();
            if (string.IsNullOrEmpty(animeName))
            {
                MessageBox.Show("Please enter the anime title.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(pic_Anime.ImageLocation))
            {
                MessageBox.Show("Please select an image for the anime.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SaveImage(pic_Anime.ImageLocation, animeName);
                MessageBox.Show("Anime and image imported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Save the anime to the database (assuming you have a method for this)
                /*                SaveAnimeToDatabase(animeName, $"img/{animeName}{Path.GetExtension(pic_Anime.ImageLocation)}");
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while saving the image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveImage(string sourceImagePath, string animeName)
        {
            string wwwrootPath = @"..\..\..\..\Kiroku\wwwroot\img";
            string extension = Path.GetExtension(sourceImagePath);
            string destinationPath = Path.Combine(wwwrootPath, $"{animeName}{extension}");

            File.Copy(sourceImagePath, destinationPath, true);
        }
    }
}
