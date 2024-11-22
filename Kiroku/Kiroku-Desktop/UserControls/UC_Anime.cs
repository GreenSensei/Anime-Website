using Logic_Layer_Entity;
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
        private List<Anime> _allAnime;

        public UC_Anime(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            Load += Anime_Load;
        }

        private void Anime_Load(object sender, EventArgs e)
        {
            LoadAnimeList();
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
            if (listBox_Anime.SelectedItem != null)
            {
                string selectedAnimeTitle = listBox_Anime.SelectedItem.ToString();
                var selectedAnime = _allAnime.FirstOrDefault(a => a.Title == selectedAnimeTitle);

                if (selectedAnime != null)
                {
                    var animeService = (AnimeService)_serviceProvider.GetService(typeof(AnimeService));

                    if (animeService != null)
                    {
                        var editAnimeControl = new UC_EditAnime(animeService, selectedAnime);
                        addUserControl(editAnimeControl);
                    }
                    else
                    {
                        MessageBox.Show("Error: Unable to load the anime service.");
                    }
                }
                else
                {
                    MessageBox.Show("Error: Could not retrieve anime details.");
                }
            }
            else
            {
                MessageBox.Show("Please select an anime to edit.");
            }
        }

        private void LoadAnimeList()
        {
            var animeService = (AnimeService)_serviceProvider.GetService(typeof(AnimeService));

            if (animeService != null)
            {
                _allAnime = animeService.GetAllAnime();
                listBox_Anime.Items.Clear();

                foreach (var anime in _allAnime)
                {
                    listBox_Anime.Items.Add(anime.Title);
                }
            }
            else
            {
                MessageBox.Show("Error: Unable to load anime list. Anime service is unavailable.");
            }
        }

        private void btn_SelectAnime_Click(object sender, EventArgs e)
        {
            if (listBox_Anime.SelectedItem != null)
            {
                string selectedAnimeTitle = listBox_Anime.SelectedItem.ToString();
                MessageBox.Show($"Selected Anime: {selectedAnimeTitle}");
            }
            else
            {
                MessageBox.Show("Please select an anime from the list.");
            }
        }

        private void listBox_Anime_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox_Anime.SelectedItem != null)
            {
                string selectedAnimeTitle = listBox_Anime.SelectedItem.ToString();

                var selectedAnime = _allAnime.FirstOrDefault(a => a.Title == selectedAnimeTitle);

                if (selectedAnime != null)
                {
                    richTextBox_Anime.Text = $"Title: {selectedAnime.Title}\n" +
                                             $"Genre: {selectedAnime.Demographic}\n" +
                                             $"Episodes: {selectedAnime.Episodes}\n" +
                                             $"Status: {selectedAnime.Status}\n" +
                                             $"Description: {selectedAnime.Description}\n";
                }
                else
                {
                    richTextBox_Anime.Text = "Error: Could not retrieve anime details.";
                }
            }
        }


        private void richTextBox_Anime_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_ArchiveAnime_Click(object sender, EventArgs e)
        {
            if (listBox_Anime.SelectedItem != null)
            {
                string selectedAnimeTitle = listBox_Anime.SelectedItem.ToString();
                var selectedAnime = _allAnime.FirstOrDefault(a => a.Title == selectedAnimeTitle);

                if (selectedAnime != null)
                {
                    var animeService = (AnimeService)_serviceProvider.GetService(typeof(AnimeService));

                    if (animeService != null)
                    {
                        animeService.ArchiveAnime(selectedAnime.ID);
                        MessageBox.Show($"{selectedAnime.Title} has been archived.");
                        LoadAnimeList();
                    }
                    else
                    {
                        MessageBox.Show("Error: Unable to archive anime. Anime service is unavailable.");
                    }
                }
                else
                {
                    MessageBox.Show("Error: Could not retrieve anime details.");
                }
            }
            else
            {
                MessageBox.Show("Please select an anime to archive.");
            }
        }

    }
}
