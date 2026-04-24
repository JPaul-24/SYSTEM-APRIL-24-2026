namespace CRUD_APP
{
    partial class Dashboard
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
            btnRegisterStudent = new Button();
            btnStudentList = new Button();
            btnLogout = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // btnRegisterStudent
            // 
            btnRegisterStudent.Font = new Font("Segoe UI Emoji", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegisterStudent.Location = new Point(54, 12);
            btnRegisterStudent.Name = "btnRegisterStudent";
            btnRegisterStudent.Size = new Size(353, 170);
            btnRegisterStudent.TabIndex = 0;
            btnRegisterStudent.Text = "REGISTER STUDENT";
            btnRegisterStudent.UseVisualStyleBackColor = true;
            btnRegisterStudent.Click += btnRegisterStudent_Click;
            // 
            // btnStudentList
            // 
            btnStudentList.Font = new Font("Segoe UI Emoji", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStudentList.Location = new Point(54, 198);
            btnStudentList.Name = "btnStudentList";
            btnStudentList.Size = new Size(353, 170);
            btnStudentList.TabIndex = 1;
            btnStudentList.Text = "STUDENT LIST";
            btnStudentList.UseVisualStyleBackColor = true;
            btnStudentList.Click += btnStudentList_Click;
            // 
            // btnLogout
            // 
            btnLogout.Font = new Font("Segoe UI Emoji", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.Location = new Point(73, 526);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(306, 58);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "LOG-OUT";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnAdmin_Click;
            // 
            // button1
            // 
            button1.Location = new Point(55, 387);
            button1.Name = "button1";
            button1.Size = new Size(350, 98);
            button1.TabIndex = 3;
            button1.Text = "TEACHER\r\n\r\n\r\n";
            button1.UseVisualStyleBackColor = true;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(454, 641);
            Controls.Add(button1);
            Controls.Add(btnLogout);
            Controls.Add(btnStudentList);
            Controls.Add(btnRegisterStudent);
            Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Margin = new Padding(4);
            Name = "Dashboard";
            Text = "Dashboard";
            ResumeLayout(false);
        }

        #endregion

        private Button btnRegisterStudent;
        private Button btnStudentList;
        private Button btnLogout;
        private Button button1;
    }
}