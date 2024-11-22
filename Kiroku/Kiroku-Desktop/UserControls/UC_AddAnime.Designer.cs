namespace Kiroku_Desktop.UserControls
{
    partial class UC_AddAnime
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
            btn_ImportAnime = new Button();
            btn_AnimeImage = new Button();
            label6 = new Label();
            pic_Anime = new PictureBox();
            label5 = new Label();
            combo_Demographic = new ComboBox();
            combo_Status = new ComboBox();
            label4 = new Label();
            numeric_Episodes = new NumericUpDown();
            label3 = new Label();
            txt_Description = new TextBox();
            txt_Title = new TextBox();
            label2 = new Label();
            label1 = new Label();
            label7 = new Label();
            txt_Aired = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pic_Anime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numeric_Episodes).BeginInit();
            SuspendLayout();
            // 
            // btn_ImportAnime
            // 
            btn_ImportAnime.BackColor = Color.FromArgb(0, 196, 181);
            btn_ImportAnime.Cursor = Cursors.Hand;
            btn_ImportAnime.FlatStyle = FlatStyle.Flat;
            btn_ImportAnime.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_ImportAnime.Location = new Point(235, 335);
            btn_ImportAnime.Name = "btn_ImportAnime";
            btn_ImportAnime.Size = new Size(161, 37);
            btn_ImportAnime.TabIndex = 27;
            btn_ImportAnime.Text = "Import Anime";
            btn_ImportAnime.UseVisualStyleBackColor = false;
            btn_ImportAnime.Click += btn_ImportAnime_Click;
            // 
            // btn_AnimeImage
            // 
            btn_AnimeImage.Location = new Point(412, 273);
            btn_AnimeImage.Name = "btn_AnimeImage";
            btn_AnimeImage.Size = new Size(155, 23);
            btn_AnimeImage.TabIndex = 26;
            btn_AnimeImage.Text = "import image";
            btn_AnimeImage.UseVisualStyleBackColor = true;
            btn_AnimeImage.Click += btn_AnimeImage_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.White;
            label6.Location = new Point(72, 273);
            label6.Name = "label6";
            label6.Size = new Size(40, 15);
            label6.TabIndex = 25;
            label6.Text = "Image";
            // 
            // pic_Anime
            // 
            pic_Anime.Location = new Point(412, 51);
            pic_Anime.Name = "pic_Anime";
            pic_Anime.Size = new Size(155, 205);
            pic_Anime.SizeMode = PictureBoxSizeMode.Zoom;
            pic_Anime.TabIndex = 24;
            pic_Anime.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(70, 246);
            label5.Name = "label5";
            label5.Size = new Size(79, 15);
            label5.TabIndex = 23;
            label5.Text = "Demographic";
            // 
            // combo_Demographic
            // 
            combo_Demographic.FormattingEnabled = true;
            combo_Demographic.Items.AddRange(new object[] { "Shonen", "Shojo", "Seinen", "Action", "Romance", "Comedy", "Drama", "Horror", "Thriller", "Sci-fi", "Adventure", "Mystery" });
            combo_Demographic.Location = new Point(173, 243);
            combo_Demographic.Name = "combo_Demographic";
            combo_Demographic.Size = new Size(121, 23);
            combo_Demographic.TabIndex = 22;
            // 
            // combo_Status
            // 
            combo_Status.FormattingEnabled = true;
            combo_Status.Items.AddRange(new object[] { "Completed", "Ongoing" });
            combo_Status.Location = new Point(173, 176);
            combo_Status.Name = "combo_Status";
            combo_Status.Size = new Size(121, 23);
            combo_Status.TabIndex = 21;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(70, 176);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 20;
            label4.Text = "Status";
            // 
            // numeric_Episodes
            // 
            numeric_Episodes.Location = new Point(173, 133);
            numeric_Episodes.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            numeric_Episodes.Name = "numeric_Episodes";
            numeric_Episodes.Size = new Size(120, 23);
            numeric_Episodes.TabIndex = 19;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(70, 135);
            label3.Name = "label3";
            label3.Size = new Size(53, 15);
            label3.TabIndex = 18;
            label3.Text = "Episodes";
            // 
            // txt_Description
            // 
            txt_Description.Location = new Point(173, 89);
            txt_Description.Name = "txt_Description";
            txt_Description.Size = new Size(100, 23);
            txt_Description.TabIndex = 17;
            // 
            // txt_Title
            // 
            txt_Title.Location = new Point(173, 51);
            txt_Title.Name = "txt_Title";
            txt_Title.Size = new Size(100, 23);
            txt_Title.TabIndex = 16;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(70, 92);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 15;
            label2.Text = "Description";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(70, 54);
            label1.Name = "label1";
            label1.Size = new Size(29, 15);
            label1.TabIndex = 14;
            label1.Text = "Title";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.White;
            label7.Location = new Point(70, 216);
            label7.Name = "label7";
            label7.Size = new Size(35, 15);
            label7.TabIndex = 28;
            label7.Text = "Aired";
            // 
            // txt_Aired
            // 
            txt_Aired.Location = new Point(173, 208);
            txt_Aired.Name = "txt_Aired";
            txt_Aired.Size = new Size(100, 23);
            txt_Aired.TabIndex = 29;
            // 
            // UC_AddAnime
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txt_Aired);
            Controls.Add(label7);
            Controls.Add(btn_ImportAnime);
            Controls.Add(btn_AnimeImage);
            Controls.Add(label6);
            Controls.Add(pic_Anime);
            Controls.Add(label5);
            Controls.Add(combo_Demographic);
            Controls.Add(combo_Status);
            Controls.Add(label4);
            Controls.Add(numeric_Episodes);
            Controls.Add(label3);
            Controls.Add(txt_Description);
            Controls.Add(txt_Title);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "UC_AddAnime";
            Size = new Size(636, 423);
            ((System.ComponentModel.ISupportInitialize)pic_Anime).EndInit();
            ((System.ComponentModel.ISupportInitialize)numeric_Episodes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_ImportAnime;
        private Button btn_AnimeImage;
        private Label label6;
        private PictureBox pic_Anime;
        private Label label5;
        private ComboBox combo_Demographic;
        private ComboBox combo_Status;
        private Label label4;
        private NumericUpDown numeric_Episodes;
        private Label label3;
        private TextBox txt_Description;
        private TextBox txt_Title;
        private Label label2;
        private Label label1;
        private Label label7;
        private TextBox txt_Aired;
    }
}
