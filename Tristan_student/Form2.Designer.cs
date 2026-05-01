namespace Agapito_bct
{
    partial class Form2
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
            this.closeBtn = new System.Windows.Forms.Button();
            this.MENU_BTNS = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.Container = new System.Windows.Forms.Panel();
            this.Enroll = new System.Windows.Forms.Panel();
            this.Grades = new System.Windows.Forms.Panel();
            this.Profile = new System.Windows.Forms.Panel();
            this.Course = new System.Windows.Forms.Panel();
            this.Close = new System.Windows.Forms.Button();
            this.MENU_BTNS.SuspendLayout();
            this.Container.SuspendLayout();
            this.SuspendLayout();
            // 
            // closeBtn
            // 
            this.closeBtn.BackColor = System.Drawing.Color.Transparent;
            this.closeBtn.FlatAppearance.BorderSize = 0;
            this.closeBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.closeBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.closeBtn.ForeColor = System.Drawing.Color.Black;
            this.closeBtn.Location = new System.Drawing.Point(868, 2);
            this.closeBtn.Name = "closeBtn";
            this.closeBtn.Size = new System.Drawing.Size(30, 35);
            this.closeBtn.TabIndex = 16;
            this.closeBtn.Text = "X";
            this.closeBtn.UseVisualStyleBackColor = false;
            this.closeBtn.Click += new System.EventHandler(this.closeBtn_Click);
            // 
            // MENU_BTNS
            // 
            this.MENU_BTNS.Controls.Add(this.Close);
            this.MENU_BTNS.Controls.Add(this.label1);
            this.MENU_BTNS.Controls.Add(this.button4);
            this.MENU_BTNS.Controls.Add(this.button3);
            this.MENU_BTNS.Controls.Add(this.button2);
            this.MENU_BTNS.Dock = System.Windows.Forms.DockStyle.Top;
            this.MENU_BTNS.Location = new System.Drawing.Point(0, 0);
            this.MENU_BTNS.Name = "MENU_BTNS";
            this.MENU_BTNS.Size = new System.Drawing.Size(900, 62);
            this.MENU_BTNS.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Noto Sans JP", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(99, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(178, 42);
            this.label1.TabIndex = 22;
            this.label1.Text = "Home Page";
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Noto Sans JP Medium", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(707, 9);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(95, 45);
            this.button4.TabIndex = 26;
            this.button4.Text = "Course";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Noto Sans JP Medium", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(505, 9);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(95, 45);
            this.button3.TabIndex = 25;
            this.button3.Text = "Grades";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Noto Sans JP Medium", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(606, 9);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(95, 45);
            this.button2.TabIndex = 24;
            this.button2.Text = "Profile";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // Container
            // 
            this.Container.Controls.Add(this.Enroll);
            this.Container.Controls.Add(this.Grades);
            this.Container.Controls.Add(this.Profile);
            this.Container.Controls.Add(this.Course);
            this.Container.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Container.Location = new System.Drawing.Point(0, 62);
            this.Container.Name = "Container";
            this.Container.Size = new System.Drawing.Size(900, 538);
            this.Container.TabIndex = 17;
            // 
            // Enroll
            // 
            this.Enroll.BackColor = System.Drawing.Color.Silver;
            this.Enroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Enroll.Location = new System.Drawing.Point(0, 0);
            this.Enroll.Name = "Enroll";
            this.Enroll.Size = new System.Drawing.Size(900, 538);
            this.Enroll.TabIndex = 18;
            // 
            // Grades
            // 
            this.Grades.BackColor = System.Drawing.Color.Silver;
            this.Grades.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Grades.Location = new System.Drawing.Point(0, 0);
            this.Grades.Name = "Grades";
            this.Grades.Size = new System.Drawing.Size(900, 538);
            this.Grades.TabIndex = 19;
            // 
            // Profile
            // 
            this.Profile.BackColor = System.Drawing.Color.Gray;
            this.Profile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Profile.Location = new System.Drawing.Point(0, 0);
            this.Profile.Name = "Profile";
            this.Profile.Size = new System.Drawing.Size(900, 538);
            this.Profile.TabIndex = 20;
            // 
            // Course
            // 
            this.Course.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Course.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Course.Location = new System.Drawing.Point(0, 0);
            this.Course.Name = "Course";
            this.Course.Size = new System.Drawing.Size(900, 538);
            this.Course.TabIndex = 21;
            // 
            // Close
            // 
            this.Close.BackColor = System.Drawing.Color.Transparent;
            this.Close.BackgroundImage = global::Agapito_bct.Properties.Resources.close_red;
            this.Close.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Close.FlatAppearance.BorderSize = 0;
            this.Close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Close.Font = new System.Drawing.Font("Noto Sans JP Medium", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Close.Location = new System.Drawing.Point(868, 6);
            this.Close.Name = "Close";
            this.Close.Size = new System.Drawing.Size(28, 25);
            this.Close.TabIndex = 27;
            this.Close.UseVisualStyleBackColor = false;
            this.Close.Click += new System.EventHandler(this.Close_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.Container);
            this.Controls.Add(this.MENU_BTNS);
            this.Controls.Add(this.closeBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form2";
            this.MENU_BTNS.ResumeLayout(false);
            this.MENU_BTNS.PerformLayout();
            this.Container.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button closeBtn;
        private System.Windows.Forms.Panel MENU_BTNS;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Panel Container;
        private System.Windows.Forms.Panel Enroll;
        private System.Windows.Forms.Panel Course;
        private System.Windows.Forms.Panel Profile;
        private System.Windows.Forms.Panel Grades;
        private System.Windows.Forms.Button Close;
    }
}