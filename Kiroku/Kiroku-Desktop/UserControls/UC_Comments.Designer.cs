namespace Kiroku_Desktop.UserControls
{
    partial class UC_Comments
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            richTextBox_Comments = new RichTextBox();
            btn_ArchiveComment = new Button();
            listBox_Comments = new ListBox();
            SuspendLayout();
            // 
            // richTextBox_Comments
            // 
            richTextBox_Comments.Location = new Point(306, 25);
            richTextBox_Comments.Name = "richTextBox_Comments";
            richTextBox_Comments.Size = new Size(500, 319);
            richTextBox_Comments.TabIndex = 10;
            richTextBox_Comments.Text = "";
            // 
            // btn_ArchiveComment
            // 
            btn_ArchiveComment.BackColor = Color.LightCoral;
            btn_ArchiveComment.Cursor = Cursors.Hand;
            btn_ArchiveComment.FlatStyle = FlatStyle.Flat;
            btn_ArchiveComment.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_ArchiveComment.Location = new Point(39, 361);
            btn_ArchiveComment.Name = "btn_ArchiveComment";
            btn_ArchiveComment.Size = new Size(207, 37);
            btn_ArchiveComment.TabIndex = 9;
            btn_ArchiveComment.Text = "Archive Comment";
            btn_ArchiveComment.UseVisualStyleBackColor = false;
            btn_ArchiveComment.Click += btn_ArchiveComment_Click;
            // 
            // listBox_Comments
            // 
            listBox_Comments.FormattingEnabled = true;
            listBox_Comments.ItemHeight = 15;
            listBox_Comments.Location = new Point(39, 25);
            listBox_Comments.Name = "listBox_Comments";
            listBox_Comments.Size = new Size(207, 319);
            listBox_Comments.TabIndex = 8;
            listBox_Comments.SelectedIndexChanged += listBox_Comments_SelectedIndexChanged;
            // 
            // UC_Comments
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(richTextBox_Comments);
            Controls.Add(btn_ArchiveComment);
            Controls.Add(listBox_Comments);
            Name = "UC_Comments";
            Size = new Size(845, 423);
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox richTextBox_Comments;
        private Button btn_ArchiveComment;
        private ListBox listBox_Comments;
    }
}
