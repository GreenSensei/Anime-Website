using Logic_Layer_Entity;
using Logic_Layer_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Kiroku_Desktop.UserControls
{
    public partial class UC_Anime : UserControl
    {
        private readonly IServiceProvider _serviceProvider;
        private List<Anime> _filteredAnime;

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

            if (animeService != null)
            {
                UC_AddAnime uc = new UC_AddAnime(animeService);
                addUserControl(uc);
            }
            else
            {
                MessageBox.Show("Error: Anime service is unavailable.");
            }
        }

        private void btn_EditAnime_Click(object sender, EventArgs e)
        {
            if (listBox_Anime.SelectedItem != null)
            {
                string selectedAnimeTitle = listBox_Anime.SelectedItem.ToString();
                var selectedAnime = _filteredAnime.FirstOrDefault(a => a.Title == selectedAnimeTitle);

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

        private void btn_ArchiveAnime_Click(object sender, EventArgs e)
        {
            if (listBox_Anime.SelectedItem != null)
            {
                string selectedAnimeTitle = listBox_Anime.SelectedItem.ToString();
                var selectedAnime = _filteredAnime.FirstOrDefault(a => a.Title == selectedAnimeTitle);

                if (selectedAnime != null)
                {
                    var animeService = (AnimeService)_serviceProvider.GetService(typeof(AnimeService));

                    if (animeService != null)
                    {
                        animeService.ArchiveAnime(selectedAnime.ID);
                        MessageBox.Show($"{selectedAnime.Title} has been archived.");
                        LoadAnimeList(textBox_Anime.Text); // Refresh the list after archiving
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

        private void LoadAnimeList(string searchTerm)
        {
            var animeService = (AnimeService)_serviceProvider.GetService(typeof(AnimeService));

            if (animeService != null)
            {
                _filteredAnime = animeService.SearchAnimes(searchTerm);

                listBox_Anime.Items.Clear();

                foreach (var anime in _filteredAnime)
                {
                    listBox_Anime.Items.Add(anime.Title);
                }

                if (_filteredAnime.Count == 0)
                {
                    richTextBox_Anime.Text = "No animes found matching your search.";
                }
                else
                {
                    richTextBox_Anime.Clear();
                }
            }
            else
            {
                MessageBox.Show("Error: Unable to search anime. Anime service is unavailable.");
            }
        }

        private void listBox_Anime_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox_Anime.SelectedItem != null)
            {
                string selectedAnimeTitle = listBox_Anime.SelectedItem.ToString();

                var selectedAnime = _filteredAnime.FirstOrDefault(a => a.Title == selectedAnimeTitle);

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

        private void textBox_Anime_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = textBox_Anime.Text.Trim();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                LoadAnimeList(searchTerm);
            }
            else
            {
                MessageBox.Show("Please enter a search term.");
                listBox_Anime.Items.Clear();
                richTextBox_Anime.Clear();
            }
        }
    }
}
