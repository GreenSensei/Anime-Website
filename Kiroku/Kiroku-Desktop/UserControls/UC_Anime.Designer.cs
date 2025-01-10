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
            textBox_Anime = new TextBox();
            richTextBox_Anime = new RichTextBox();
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
            btn_EditAnime.Location = new Point(31, 84);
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
            btn_ArchiveAnime.Location = new Point(31, 137);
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
            panel1.Controls.Add(btn_ArchiveAnime);
            panel1.Controls.Add(btn_EditAnime);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(636, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(209, 423);
            panel1.TabIndex = 6;
            // 
            // panelContainer
            // 
            panelContainer.Controls.Add(textBox_Anime);
            panelContainer.Controls.Add(richTextBox_Anime);
            panelContainer.Controls.Add(listBox_Anime);
            panelContainer.Dock = DockStyle.Fill;
            panelContainer.Location = new Point(0, 0);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(636, 423);
            panelContainer.TabIndex = 7;
            // 
            // textBox_Anime
            // 
            textBox_Anime.Location = new Point(26, 35);
            textBox_Anime.Name = "textBox_Anime";
            textBox_Anime.Size = new Size(202, 23);
            textBox_Anime.TabIndex = 11;
            textBox_Anime.TextChanged += textBox_Anime_TextChanged;
            // 
            // richTextBox_Anime
            // 
            richTextBox_Anime.Location = new Point(313, 35);
            richTextBox_Anime.Name = "richTextBox_Anime";
            richTextBox_Anime.Size = new Size(256, 344);
            richTextBox_Anime.TabIndex = 7;
            richTextBox_Anime.Text = "";
            // 
            // listBox_Anime
            // 
            listBox_Anime.FormattingEnabled = true;
            listBox_Anime.ItemHeight = 15;
            listBox_Anime.Location = new Point(26, 75);
            listBox_Anime.Name = "listBox_Anime";
            listBox_Anime.Size = new Size(202, 304);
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
            panelContainer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btn_AddAnime;
        private Button btn_EditAnime;
        private Button btn_ArchiveAnime;
        private Panel panel1;
        private Panel panelContainer;
        private ListBox listBox_Anime;
        private RichTextBox richTextBox_Anime;
        private TextBox textBox_Anime;
    }
}
