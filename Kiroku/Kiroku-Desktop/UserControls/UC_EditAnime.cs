using Logic_Layer_Entity;
using Logic_Layer_Service;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Kiroku_Desktop.UserControls
{
    public partial class UC_EditAnime : UserControl
    {
        private readonly AnimeService _animeService;
        private Anime _animeToEdit;

        public UC_EditAnime(AnimeService animeService, Anime animeToEdit)
        {
            InitializeComponent();
            _animeService = animeService;
            _animeToEdit = animeToEdit;

            Load += UC_EditAnime_Load;
        }

        private void UC_EditAnime_Load(object sender, EventArgs e)
        {
            if (_animeToEdit != null)
            {
                txt_EditTitle.Text = _animeToEdit.Title;
                txt_EditDescription.Text = _animeToEdit.Description;
                numeric_EditEpisodes.Value = _animeToEdit.Episodes;
                combo_EditStatus.SelectedItem = _animeToEdit.Status;
                combo_EditDemographic.SelectedItem = _animeToEdit.Demographic;
            }
            else
            {
                MessageBox.Show("Error: Unable to load anime details for editing.");
            }
        }

        private void btn_EditAnime_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                _animeToEdit.Title = txt_EditTitle.Text.Trim();
                _animeToEdit.Description = txt_EditDescription.Text.Trim();
                _animeToEdit.Episodes = (int)numeric_EditEpisodes.Value;
                _animeToEdit.Status = combo_EditStatus.SelectedItem.ToString();
                _animeToEdit.Demographic = combo_EditDemographic.SelectedItem.ToString();

                try
                {
                    _animeService.UpdateAnime(_animeToEdit);
                    MessageBox.Show($"{_animeToEdit.Title} has been successfully updated.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while updating the anime: {ex.Message}");
                }
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txt_EditTitle.Text))
            {
                MessageBox.Show("Please enter a title.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txt_EditDescription.Text))
            {
                MessageBox.Show("Please enter a description.");
                return false;
            }

            if (combo_EditStatus.SelectedItem == null)
            {
                MessageBox.Show("Please select a status.");
                return false;
            }

            if (combo_EditDemographic.SelectedItem == null)
            {
                MessageBox.Show("Please select a demographic.");
                return false;
            }

            return true;
        }
    }
}
