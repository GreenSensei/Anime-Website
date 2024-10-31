using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Logic_Layer_Entity;
using Logic_Layer_Service;

namespace Kiroku_Desktop.UserControls
{
    public partial class UC_AddAnime : UserControl
    {
        public UC_AddAnime()
        {
            InitializeComponent();
        }

        private readonly string _connectionString = "Server=mssqlstud.fhict.local;Database=dbi526769;User Id=dbi526769;Password=Kab4gDrXFM;TrustServerCertificate=True;";

        private void btn_AnimeImage_Click(object sender, EventArgs e)
        {
            string imageLocation = "";
            try
            {
                using (OpenFileDialog dialog = new OpenFileDialog())
                {
                    dialog.Filter = "jpg files(.*jpg)|*.jpg|PNG files(.*png)|*.png|All Files(*.*)|*.*";

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        imageLocation = dialog.FileName;
                        pic_Anime.ImageLocation = imageLocation;
                    }
                }
            }
            catch
            {
                MessageBox.Show("An Error Occurred", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_ImportAnime_Click(object sender, EventArgs e)
        {
            string animeTitle = txt_Title.Text.Trim();
            string description = txt_Description.Text.Trim();
            string status = combo_Status.Text.Trim();
            string aired = txt_Aired.Text.Trim();
            string demographic = combo_Demographic.Text.Trim();
            string imageLocation = pic_Anime.ImageLocation;

            if (string.IsNullOrEmpty(animeTitle))
            {
                MessageBox.Show("Please enter the anime title.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(imageLocation))
            {
                MessageBox.Show("Please select an image for the anime.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(numeric_Episodes.Text, out int episodes) || episodes <= 0)
            {
                MessageBox.Show("Please enter a valid number of episodes.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string savedImagePath = SaveImage(imageLocation, animeTitle);

                AnimeService animeService = new AnimeService(_connectionString);

                var anime = new Anime(
                            id: 0,
                            title: animeTitle,
                            description: description,
                            episodes: episodes,
                            status: status,
                            aired: aired,
                            demographic: demographic,
                            image: savedImagePath
                        );

                animeService.SaveAnime(anime);

                MessageBox.Show("Anime and image imported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while saving the anime: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string SaveImage(string sourceImagePath, string animeName)
        {
            string wwwrootPath = @"..\..\..\..\Kiroku\wwwroot\img";
            string extension = Path.GetExtension(sourceImagePath);
            string destinationPath = Path.Combine(wwwrootPath, $"{animeName}{extension}");

            File.Copy(sourceImagePath, destinationPath, true);

            return $"img/{animeName}{extension}";
        }
    }
}
