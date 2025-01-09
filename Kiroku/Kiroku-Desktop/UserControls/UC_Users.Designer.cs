namespace Kiroku_Desktop.UserControls
{
    partial class UC_Users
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
            panelContainer = new Panel();
            textBox_Anime = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            listBox_User = new ListBox();
            panel1 = new Panel();
            btn_ArchiveUser = new Button();
            btn_EditUser = new Button();
            panelContainer.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panelContainer
            // 
            panelContainer.Controls.Add(textBox_Anime);
            panelContainer.Controls.Add(label8);
            panelContainer.Controls.Add(label7);
            panelContainer.Controls.Add(label6);
            panelContainer.Controls.Add(label5);
            panelContainer.Controls.Add(label4);
            panelContainer.Controls.Add(label3);
            panelContainer.Controls.Add(label2);
            panelContainer.Controls.Add(label1);
            panelContainer.Controls.Add(listBox_User);
            panelContainer.Dock = DockStyle.Fill;
            panelContainer.Location = new Point(0, 0);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(845, 423);
            panelContainer.TabIndex = 8;
            // 
            // textBox_Anime
            // 
            textBox_Anime.Location = new Point(26, 35);
            textBox_Anime.Name = "textBox_Anime";
            textBox_Anime.Size = new Size(202, 23);
            textBox_Anime.TabIndex = 10;
            textBox_Anime.TextChanged += textBox_Anime_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.White;
            label8.Location = new Point(357, 156);
            label8.Name = "label8";
            label8.Size = new Size(0, 15);
            label8.TabIndex = 9;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.White;
            label7.Location = new Point(277, 156);
            label7.Name = "label7";
            label7.Size = new Size(69, 15);
            label7.TabIndex = 8;
            label7.Text = "Comments:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.White;
            label6.Location = new Point(357, 130);
            label6.Name = "label6";
            label6.Size = new Size(0, 15);
            label6.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(277, 130);
            label5.Name = "label5";
            label5.Size = new Size(57, 15);
            label5.TabIndex = 6;
            label5.Text = "Archived:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(360, 103);
            label4.Name = "label4";
            label4.Size = new Size(0, 15);
            label4.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(357, 75);
            label3.Name = "label3";
            label3.Size = new Size(0, 15);
            label3.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(277, 103);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 3;
            label2.Text = "Email:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(277, 75);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 2;
            label1.Text = "Name:";
            // 
            // listBox_User
            // 
            listBox_User.FormattingEnabled = true;
            listBox_User.ItemHeight = 15;
            listBox_User.Location = new Point(26, 75);
            listBox_User.Name = "listBox_User";
            listBox_User.Size = new Size(202, 304);
            listBox_User.TabIndex = 1;
            listBox_User.SelectedIndexChanged += listBox_User_SelectedIndexChanged;
            // 
            // panel1
            // 
            panel1.Controls.Add(btn_ArchiveUser);
            panel1.Controls.Add(btn_EditUser);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(636, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(209, 423);
            panel1.TabIndex = 9;
            // 
            // btn_ArchiveUser
            // 
            btn_ArchiveUser.BackColor = Color.FromArgb(255, 128, 128);
            btn_ArchiveUser.Cursor = Cursors.Hand;
            btn_ArchiveUser.FlatStyle = FlatStyle.Flat;
            btn_ArchiveUser.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_ArchiveUser.Location = new Point(31, 30);
            btn_ArchiveUser.Name = "btn_ArchiveUser";
            btn_ArchiveUser.Size = new Size(161, 37);
            btn_ArchiveUser.TabIndex = 3;
            btn_ArchiveUser.Text = "Archive User";
            btn_ArchiveUser.UseVisualStyleBackColor = false;
            btn_ArchiveUser.Click += btn_ArchiveUser_Click;
            // 
            // btn_EditUser
            // 
            btn_EditUser.BackColor = Color.LightCyan;
            btn_EditUser.Cursor = Cursors.Hand;
            btn_EditUser.FlatStyle = FlatStyle.Flat;
            btn_EditUser.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_EditUser.Location = new Point(31, 85);
            btn_EditUser.Name = "btn_EditUser";
            btn_EditUser.Size = new Size(161, 37);
            btn_EditUser.TabIndex = 4;
            btn_EditUser.Text = "Edit User";
            btn_EditUser.UseVisualStyleBackColor = false;
            // 
            // UC_Users
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(panelContainer);
            Name = "UC_Users";
            Size = new Size(845, 423);
            panelContainer.ResumeLayout(false);
            panelContainer.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelContainer;
        private Panel panel1;
        private Button btn_ArchiveUser;
        private Button btn_EditUser;
        private ListBox listBox_User;
        private Label label2;
        private Label label1;
        private Label label4;
        private Label label3;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox textBox_Anime;
    }
}
