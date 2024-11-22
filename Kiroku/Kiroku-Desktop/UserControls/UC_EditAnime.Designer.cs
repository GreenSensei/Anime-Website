namespace Kiroku_Desktop.UserControls
{
    partial class UC_EditAnime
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
            btn_EditAnime = new Button();
            btn_EditAnimeImage = new Button();
            label6 = new Label();
            pic_EditAnime = new PictureBox();
            label5 = new Label();
            combo_EditDemographic = new ComboBox();
            combo_EditStatus = new ComboBox();
            label4 = new Label();
            numeric_EditEpisodes = new NumericUpDown();
            label3 = new Label();
            txt_EditDescription = new TextBox();
            txt_EditTitle = new TextBox();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pic_EditAnime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numeric_EditEpisodes).BeginInit();
            SuspendLayout();
            // 
            // btn_EditAnime
            // 
            btn_EditAnime.BackColor = Color.FromArgb(0, 196, 181);
            btn_EditAnime.Cursor = Cursors.Hand;
            btn_EditAnime.FlatStyle = FlatStyle.Flat;
            btn_EditAnime.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_EditAnime.Location = new Point(235, 335);
            btn_EditAnime.Name = "btn_EditAnime";
            btn_EditAnime.Size = new Size(161, 37);
            btn_EditAnime.TabIndex = 27;
            btn_EditAnime.Text = "Save Changes";
            btn_EditAnime.UseVisualStyleBackColor = false;
            btn_EditAnime.Click += btn_EditAnime_Click;
            // 
            // btn_EditAnimeImage
            // 
            btn_EditAnimeImage.Location = new Point(412, 273);
            btn_EditAnimeImage.Name = "btn_EditAnimeImage";
            btn_EditAnimeImage.Size = new Size(155, 23);
            btn_EditAnimeImage.TabIndex = 26;
            btn_EditAnimeImage.Text = "import new image";
            btn_EditAnimeImage.UseVisualStyleBackColor = true;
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
            // pic_EditAnime
            // 
            pic_EditAnime.Location = new Point(412, 51);
            pic_EditAnime.Name = "pic_EditAnime";
            pic_EditAnime.Size = new Size(155, 205);
            pic_EditAnime.SizeMode = PictureBoxSizeMode.Zoom;
            pic_EditAnime.TabIndex = 24;
            pic_EditAnime.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(71, 220);
            label5.Name = "label5";
            label5.Size = new Size(79, 15);
            label5.TabIndex = 23;
            label5.Text = "Demographic";
            // 
            // combo_EditDemographic
            // 
            combo_EditDemographic.FormattingEnabled = true;
            combo_EditDemographic.Items.AddRange(new object[] { "Shonen", "Shojo", "Seinen", "Action", "Romance", "Comedy", "Drama", "Horror", "Thriller", "Sci-fi", "Adventure", "Mystery" });
            combo_EditDemographic.Location = new Point(174, 217);
            combo_EditDemographic.Name = "combo_EditDemographic";
            combo_EditDemographic.Size = new Size(121, 23);
            combo_EditDemographic.TabIndex = 22;
            // 
            // combo_EditStatus
            // 
            combo_EditStatus.FormattingEnabled = true;
            combo_EditStatus.Items.AddRange(new object[] { "Completed", "Ongoing" });
            combo_EditStatus.Location = new Point(173, 176);
            combo_EditStatus.Name = "combo_EditStatus";
            combo_EditStatus.Size = new Size(121, 23);
            combo_EditStatus.TabIndex = 21;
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
            // numeric_EditEpisodes
            // 
            numeric_EditEpisodes.Location = new Point(173, 133);
            numeric_EditEpisodes.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            numeric_EditEpisodes.Name = "numeric_EditEpisodes";
            numeric_EditEpisodes.Size = new Size(120, 23);
            numeric_EditEpisodes.TabIndex = 19;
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
            // txt_EditDescription
            // 
            txt_EditDescription.Location = new Point(173, 89);
            txt_EditDescription.Name = "txt_EditDescription";
            txt_EditDescription.Size = new Size(100, 23);
            txt_EditDescription.TabIndex = 17;
            // 
            // txt_EditTitle
            // 
            txt_EditTitle.Location = new Point(173, 51);
            txt_EditTitle.Name = "txt_EditTitle";
            txt_EditTitle.Size = new Size(100, 23);
            txt_EditTitle.TabIndex = 16;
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
            // UC_EditAnime
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btn_EditAnime);
            Controls.Add(btn_EditAnimeImage);
            Controls.Add(label6);
            Controls.Add(pic_EditAnime);
            Controls.Add(label5);
            Controls.Add(combo_EditDemographic);
            Controls.Add(combo_EditStatus);
            Controls.Add(label4);
            Controls.Add(numeric_EditEpisodes);
            Controls.Add(label3);
            Controls.Add(txt_EditDescription);
            Controls.Add(txt_EditTitle);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "UC_EditAnime";
            Size = new Size(636, 423);
            ((System.ComponentModel.ISupportInitialize)pic_EditAnime).EndInit();
            ((System.ComponentModel.ISupportInitialize)numeric_EditEpisodes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_EditAnime;
        private Button btn_EditAnimeImage;
        private Label label6;
        private PictureBox pic_EditAnime;
        private Label label5;
        private ComboBox combo_EditDemographic;
        private ComboBox combo_EditStatus;
        private Label label4;
        private NumericUpDown numeric_EditEpisodes;
        private Label label3;
        private TextBox txt_EditDescription;
        private TextBox txt_EditTitle;
        private Label label2;
        private Label label1;
    }
}
