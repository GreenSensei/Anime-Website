using Data_Access_Layer;
using Logic_Layer;
using Logic_Layer_Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Kiroku_Desktop.UserControls
{
    public partial class UC_Users : UserControl
    {
        private readonly IServiceProvider _serviceProvider;
        private List<User> _users;

        public UC_Users(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            Load += UC_Users_Load;
        }

        private void UC_Users_Load(object sender, EventArgs e)
        {
            LoadUsers(); // Load all users initially
        }

        private void LoadUsers(string searchTerm = null)
        {
            var userService = (UserService)_serviceProvider.GetService(typeof(UserService));

            if (userService != null)
            {
                listBox_User.Items.Clear(); // Clear the list before loading new data

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    _users = userService.SearchUsers(searchTerm); // Load filtered users

                    foreach (var user in _users)
                    {
                        string displayText = $"{user.Username}";
                        listBox_User.Items.Add(displayText);
                    }
                }
                else
                {
                    _users = new List<User>(); // Clear the users list when searchTerm is empty
                }
            }
            else
            {
                MessageBox.Show("Error: Unable to load users. User service is unavailable.");
            }
        }

        private void listBox_User_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox_User.SelectedItem != null)
            {
                string selectedUsername = listBox_User.SelectedItem.ToString();

                // Find the selected user by Username
                var selectedUser = _users.FirstOrDefault(u => u.Username == selectedUsername);

                if (selectedUser != null)
                {
                    label3.Text = selectedUser.Name;  // Update label3 with the user's name
                    label4.Text = selectedUser.Email; // Update label4 with the user's email

                    // Update label6 with the archived status
                    label6.Text = selectedUser.IsArchived ? "Yes" : "No";

                    // Get the comment count for the user
                    var commentService = (CommentService)_serviceProvider.GetService(typeof(CommentService));
                    if (commentService != null)
                    {
                        int commentCount = commentService.GetCommentCountByUserId(selectedUser.ID);
                        label8.Text = commentCount.ToString();
                    }
                    else
                    {
                        label8.Text = "Error: Unable to retrieve comment count.";
                    }
                }
                else
                {
                    label3.Text = "Error: Could not retrieve user details.";
                    label4.Text = string.Empty;
                    label6.Text = string.Empty;
                    label8.Text = string.Empty;
                }
            }
            else
            {
                label3.Text = string.Empty;
                label4.Text = string.Empty;
                label6.Text = string.Empty;
                label8.Text = string.Empty;
            }
        }

        private void btn_ArchiveUser_Click(object sender, EventArgs e)
        {
            if (listBox_User.SelectedItem != null)
            {
                string selectedUsername = listBox_User.SelectedItem.ToString();

                // Find the selected user by Username
                var selectedUser = _users.FirstOrDefault(u => u.Username == selectedUsername);

                if (selectedUser != null)
                {
                    var userService = (UserService)_serviceProvider.GetService(typeof(UserService));

                    if (userService != null)
                    {
                        try
                        {
                            // Archive the user using the UserService
                            userService.ArchiveUser(selectedUser.ID);

                            MessageBox.Show($"The user {selectedUser.Name} has been archived.");

                            // Reload the user list to reflect the changes
                            LoadUsers();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error: Unable to archive user. {ex.Message}");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Error: User service is unavailable.");
                    }
                }
                else
                {
                    MessageBox.Show("Error: Could not retrieve user details.");
                }
            }
            else
            {
                MessageBox.Show("Please select a user to archive.");
            }
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            string searchTerm = textBox_Anime.Text.Trim(); // Retrieve the search term from the input box
            LoadUsers(searchTerm); // Reload the user list based on the search term
        }

        private void textBox_Anime_TextChanged(object sender, EventArgs e)
        {
            // Optional: Perform live search as the user types
            string searchTerm = textBox_Anime.Text.Trim();
            LoadUsers(searchTerm);
        }
    }
}
