namespace Kiroku_Desktop.UserControls
{
    partial class UC_Anime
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
            btn_AddAnime = new Button();
            btn_EditAnime = new Button();
            btn_ArchiveAnime = new Button();
            panel1 = new Panel();
            panelContainer = new Panel();
            richTextBox_Anime = new RichTextBox();
            btn_SelectAnime = new Button();
            listBox_Anime = new ListBox();
            panel1.SuspendLayout();
            panelContainer.SuspendLayout();
            SuspendLayout();
            // 
            // btn_AddAnime
            // 
            btn_AddAnime.BackColor = Color.FromArgb(192, 255, 192);
            btn_AddAnime.Cursor = Cursors.Hand;
            btn_AddAnime.FlatStyle = FlatStyle.Flat;
            btn_AddAnime.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_AddAnime.Location = new Point(31, 30);
            btn_AddAnime.Name = "btn_AddAnime";
            btn_AddAnime.Size = new Size(161, 37);
            btn_AddAnime.TabIndex = 3;
            btn_AddAnime.Text = "Add Anime";
            btn_AddAnime.UseVisualStyleBackColor = false;
            btn_AddAnime.Click += btn_AddAnime_Click;
            // 
            // btn_EditAnime
            // 
            btn_EditAnime.BackColor = Color.LightCyan;
            btn_EditAnime.Cursor = Cursors.Hand;
            btn_EditAnime.FlatStyle = FlatStyle.Flat;
            btn_EditAnime.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_EditAnime.Location = new Point(31, 85);
            btn_EditAnime.Name = "btn_EditAnime";
            btn_EditAnime.Size = new Size(161, 37);
            btn_EditAnime.TabIndex = 4;
            btn_EditAnime.Text = "Edit Anime";
            btn_EditAnime.UseVisualStyleBackColor = false;
            btn_EditAnime.Click += btn_EditAnime_Click;
            // 
            // btn_ArchiveAnime
            // 
            btn_ArchiveAnime.BackColor = Color.LightCoral;
            btn_ArchiveAnime.Cursor = Cursors.Hand;
            btn_ArchiveAnime.FlatStyle = FlatStyle.Flat;
            btn_ArchiveAnime.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_ArchiveAnime.Location = new Point(31, 142);
            btn_ArchiveAnime.Name = "btn_ArchiveAnime";
            btn_ArchiveAnime.Size = new Size(161, 37);
            btn_ArchiveAnime.TabIndex = 5;
            btn_ArchiveAnime.Text = "Archive Anime";
            btn_ArchiveAnime.UseVisualStyleBackColor = false;
            btn_ArchiveAnime.Click += btn_ArchiveAnime_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(btn_AddAnime);
            panel1.Controls.Add(btn_EditAnime);
            panel1.Controls.Add(btn_ArchiveAnime);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(636, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(209, 423);
            panel1.TabIndex = 6;
            // 
            // panelContainer
            // 
            panelContainer.Controls.Add(richTextBox_Anime);
            panelContainer.Controls.Add(btn_SelectAnime);
            panelContainer.Controls.Add(listBox_Anime);
            panelContainer.Dock = DockStyle.Fill;
            panelContainer.Location = new Point(0, 0);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(636, 423);
            panelContainer.TabIndex = 7;
            // 
            // richTextBox_Anime
            // 
            richTextBox_Anime.Location = new Point(312, 30);
            richTextBox_Anime.Name = "richTextBox_Anime";
            richTextBox_Anime.Size = new Size(244, 317);
            richTextBox_Anime.TabIndex = 7;
            richTextBox_Anime.Text = "";
            richTextBox_Anime.TextChanged += richTextBox_Anime_TextChanged;
            // 
            // btn_SelectAnime
            // 
            btn_SelectAnime.BackColor = Color.FromArgb(192, 192, 255);
            btn_SelectAnime.Cursor = Cursors.Hand;
            btn_SelectAnime.FlatStyle = FlatStyle.Flat;
            btn_SelectAnime.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_SelectAnime.Location = new Point(40, 363);
            btn_SelectAnime.Name = "btn_SelectAnime";
            btn_SelectAnime.Size = new Size(161, 37);
            btn_SelectAnime.TabIndex = 6;
            btn_SelectAnime.Text = "Select";
            btn_SelectAnime.UseVisualStyleBackColor = false;
            btn_SelectAnime.Click += btn_SelectAnime_Click;
            // 
            // listBox_Anime
            // 
            listBox_Anime.FormattingEnabled = true;
            listBox_Anime.ItemHeight = 15;
            listBox_Anime.Location = new Point(26, 28);
            listBox_Anime.Name = "listBox_Anime";
            listBox_Anime.Size = new Size(191, 319);
            listBox_Anime.TabIndex = 0;
            listBox_Anime.SelectedIndexChanged += listBox_Anime_SelectedIndexChanged;
            // 
            // UC_Anime
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelContainer);
            Controls.Add(panel1);
            Name = "UC_Anime";
            Size = new Size(845, 423);
            panel1.ResumeLayout(false);
            panelContainer.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btn_AddAnime;
        private Button btn_EditAnime;
        private Button btn_ArchiveAnime;
        private Panel panel1;
        private Panel panelContainer;
        private Button btn_SelectAnime;
        private ListBox listBox_Anime;
        private RichTextBox richTextBox_Anime;
    }
}
