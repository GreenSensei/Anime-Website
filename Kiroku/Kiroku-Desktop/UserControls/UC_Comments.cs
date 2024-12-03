using Data_Access_Layer;
using Logic_Layer;
using Logic_Layer_Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Kiroku_Desktop.UserControls
{
    public partial class UC_Comments : UserControl
    {
        private readonly IServiceProvider _serviceProvider;
        private List<Comment> _comments;

        public UC_Comments(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            Load += Comments_Load;
        }

        private void Comments_Load(object sender, EventArgs e)
        {
            LoadComments();
        }

        private void LoadComments()
        {
            var commentService = (CommentService)_serviceProvider.GetService(typeof(CommentService));

            if (commentService != null)
            {
                _comments = commentService.GetAllComments();

                listBox_Comments.Items.Clear();

                foreach (var comment in _comments)
                {
                    string displayText = $"{comment.Anime.Title} - {comment.User.Name}";
                    listBox_Comments.Items.Add(displayText);
                }
            }
            else
            {
                MessageBox.Show("Error: Unable to load comments. Comment service is unavailable.");
            }
        }

        private void listBox_Comments_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox_Comments.SelectedItem != null)
            {
                string selectedCommentText = listBox_Comments.SelectedItem.ToString();

                var selectedComment = _comments.FirstOrDefault(c =>
                    $"{c.Anime.Title} - {c.User.Name}" == selectedCommentText);

                if (selectedComment != null)
                {
                    richTextBox_Comments.Text = selectedComment.Comment_Text;
                }
                else
                {
                    richTextBox_Comments.Text = "Error: Could not retrieve the comment details.";
                }
            }
            else
            {
                richTextBox_Comments.Clear();
            }
        }

        private void btn_ArchiveComment_Click(object sender, EventArgs e)
        {
            if (listBox_Comments.SelectedItem != null)
            {
                string selectedCommentText = listBox_Comments.SelectedItem.ToString();

                var selectedComment = _comments.FirstOrDefault(c =>
                    $"{c.Anime.Title} - {c.User.Name}" == selectedCommentText);

                if (selectedComment != null)
                {
                    var commentService = (CommentService)_serviceProvider.GetService(typeof(CommentService));

                    if (commentService != null)
                    {
                        commentService.ArchiveComment(selectedComment.ID);
                        MessageBox.Show($"The comment by {selectedComment.User.Name} has been archived.");
                        LoadComments();
                    }
                    else
                    {
                        MessageBox.Show("Error: Unable to archive comment. Comment service is unavailable.");
                    }
                }
                else
                {
                    MessageBox.Show("Error: Could not retrieve comment details.");
                }
            }
            else
            {
                MessageBox.Show("Please select a comment to archive.");
            }
        }
    }
}
