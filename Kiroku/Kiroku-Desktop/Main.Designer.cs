namespace Kiroku_Desktop
{
    partial class Main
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            panel1 = new Panel();
            btn_RouteUsers = new Button();
            btn_RouteComments = new Button();
            btn_RouteAnime = new Button();
            panelMain = new Panel();
            panel_DisplayProfileIcon = new Panel();
            panel3 = new Panel();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(30, 31, 49);
            panel1.Controls.Add(btn_RouteUsers);
            panel1.Controls.Add(btn_RouteComments);
            panel1.Controls.Add(btn_RouteAnime);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 38);
            panel1.Name = "panel1";
            panel1.Size = new Size(139, 423);
            panel1.TabIndex = 2;
            // 
            // btn_RouteUsers
            // 
            btn_RouteUsers.BackColor = Color.FromArgb(0, 196, 181);
            btn_RouteUsers.BackgroundImageLayout = ImageLayout.Zoom;
            btn_RouteUsers.Cursor = Cursors.Hand;
            btn_RouteUsers.Dock = DockStyle.Top;
            btn_RouteUsers.FlatStyle = FlatStyle.Flat;
            btn_RouteUsers.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_RouteUsers.Image = (Image)resources.GetObject("btn_RouteUsers.Image");
            btn_RouteUsers.ImageAlign = ContentAlignment.MiddleRight;
            btn_RouteUsers.Location = new Point(0, 72);
            btn_RouteUsers.Name = "btn_RouteUsers";
            btn_RouteUsers.Size = new Size(139, 36);
            btn_RouteUsers.TabIndex = 3;
            btn_RouteUsers.Text = "Users";
            btn_RouteUsers.TextAlign = ContentAlignment.MiddleLeft;
            btn_RouteUsers.UseVisualStyleBackColor = false;
            btn_RouteUsers.Click += btn_RouteUsers_Click;
            // 
            // btn_RouteComments
            // 
            btn_RouteComments.BackColor = Color.FromArgb(0, 196, 181);
            btn_RouteComments.BackgroundImageLayout = ImageLayout.Zoom;
            btn_RouteComments.Cursor = Cursors.Hand;
            btn_RouteComments.Dock = DockStyle.Top;
            btn_RouteComments.FlatStyle = FlatStyle.Flat;
            btn_RouteComments.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_RouteComments.Image = (Image)resources.GetObject("btn_RouteComments.Image");
            btn_RouteComments.ImageAlign = ContentAlignment.MiddleRight;
            btn_RouteComments.Location = new Point(0, 36);
            btn_RouteComments.Name = "btn_RouteComments";
            btn_RouteComments.Size = new Size(139, 36);
            btn_RouteComments.TabIndex = 2;
            btn_RouteComments.Text = "Comments";
            btn_RouteComments.TextAlign = ContentAlignment.MiddleLeft;
            btn_RouteComments.UseVisualStyleBackColor = false;
            btn_RouteComments.Click += btn_RouteComments_Click;
            // 
            // btn_RouteAnime
            // 
            btn_RouteAnime.BackColor = Color.FromArgb(0, 196, 181);
            btn_RouteAnime.BackgroundImageLayout = ImageLayout.Zoom;
            btn_RouteAnime.Cursor = Cursors.Hand;
            btn_RouteAnime.Dock = DockStyle.Top;
            btn_RouteAnime.FlatStyle = FlatStyle.Flat;
            btn_RouteAnime.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_RouteAnime.Image = (Image)resources.GetObject("btn_RouteAnime.Image");
            btn_RouteAnime.ImageAlign = ContentAlignment.MiddleRight;
            btn_RouteAnime.Location = new Point(0, 0);
            btn_RouteAnime.Name = "btn_RouteAnime";
            btn_RouteAnime.Size = new Size(139, 36);
            btn_RouteAnime.TabIndex = 1;
            btn_RouteAnime.Text = "Anime";
            btn_RouteAnime.TextAlign = ContentAlignment.MiddleLeft;
            btn_RouteAnime.UseVisualStyleBackColor = false;
            btn_RouteAnime.Click += btn_RouteAnime_Click;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(32, 31, 49);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(139, 38);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(845, 423);
            panelMain.TabIndex = 1;
            // 
            // panel_DisplayProfileIcon
            // 
            panel_DisplayProfileIcon.BackColor = Color.FromArgb(30, 31, 49);
            panel_DisplayProfileIcon.BackgroundImage = (Image)resources.GetObject("panel_DisplayProfileIcon.BackgroundImage");
            panel_DisplayProfileIcon.BackgroundImageLayout = ImageLayout.Stretch;
            panel_DisplayProfileIcon.Location = new Point(3, 3);
            panel_DisplayProfileIcon.Name = "panel_DisplayProfileIcon";
            panel_DisplayProfileIcon.Size = new Size(136, 32);
            panel_DisplayProfileIcon.TabIndex = 10;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(30, 31, 49);
            panel3.Controls.Add(panel_DisplayProfileIcon);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(984, 38);
            panel3.TabIndex = 1;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 461);
            Controls.Add(panelMain);
            Controls.Add(panel1);
            Controls.Add(panel3);
            Name = "Main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Main";
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panelMain;
        private Panel panel_DisplayProfileIcon;
        private Panel panel3;
        private Button btn_RouteAnime;
        private Button btn_RouteUsers;
        private Button btn_RouteComments;
    }
}