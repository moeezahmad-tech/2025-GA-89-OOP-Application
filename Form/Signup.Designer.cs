namespace Application_GUI.Forms
{
    partial class Signup
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 


        private void InitializeComponent()
        {
            this.Page_Title = new System.Windows.Forms.Label();
            this.Signup_Button = new System.Windows.Forms.Button();
            this.Email_Input = new System.Windows.Forms.TextBox();
            this.Password_Input = new System.Windows.Forms.TextBox();
            this.Login_Label = new System.Windows.Forms.Label();
            this.Password_Label = new System.Windows.Forms.Label();
            this.Age_Label = new System.Windows.Forms.Label();
            this.Age_Input = new System.Windows.Forms.TextBox();
            this.Area_Label = new System.Windows.Forms.Label();
            this.Area_Input = new System.Windows.Forms.TextBox();
            this.PN_Label = new System.Windows.Forms.Label();
            this.PN_Input = new System.Windows.Forms.TextBox();
            this.CNIC_Label = new System.Windows.Forms.Label();
            this.CNIC_Input = new System.Windows.Forms.TextBox();
            this.Name_Label = new System.Windows.Forms.Label();
            this.Name_Input = new System.Windows.Forms.TextBox();
            this.Error_Message = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Page_Title
            // 
            this.Page_Title.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Page_Title.AutoSize = true;
            this.Page_Title.Font = new System.Drawing.Font("Arial Rounded MT Bold", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Page_Title.Location = new System.Drawing.Point(119, 46);
            this.Page_Title.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Page_Title.Name = "Page_Title";
            this.Page_Title.Size = new System.Drawing.Size(287, 75);
            this.Page_Title.TabIndex = 0;
            this.Page_Title.Text = "SIGNUP";
            this.Page_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Signup_Button
            // 
            this.Signup_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Signup_Button.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Signup_Button.Location = new System.Drawing.Point(132, 643);
            this.Signup_Button.Margin = new System.Windows.Forms.Padding(2);
            this.Signup_Button.Name = "Signup_Button";
            this.Signup_Button.Size = new System.Drawing.Size(216, 40);
            this.Signup_Button.TabIndex = 3;
            this.Signup_Button.Text = "SIGNUP";
            this.Signup_Button.UseVisualStyleBackColor = true;
            this.Signup_Button.Click += new System.EventHandler(this.Signup_Button_Click);
            // 
            // Email_Input
            // 
            this.Email_Input.Location = new System.Drawing.Point(128, 244);
            this.Email_Input.Margin = new System.Windows.Forms.Padding(2);
            this.Email_Input.Name = "Email_Input";
            this.Email_Input.Size = new System.Drawing.Size(632, 20);
            this.Email_Input.TabIndex = 4;
            // 
            // Password_Input
            // 
            this.Password_Input.Location = new System.Drawing.Point(128, 317);
            this.Password_Input.Margin = new System.Windows.Forms.Padding(2);
            this.Password_Input.Name = "Password_Input";
            this.Password_Input.Size = new System.Drawing.Size(632, 20);
            this.Password_Input.TabIndex = 5;
            // 
            // Login_Label
            // 
            this.Login_Label.AutoSize = true;
            this.Login_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Login_Label.Location = new System.Drawing.Point(124, 212);
            this.Login_Label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Login_Label.Name = "Login_Label";
            this.Login_Label.Size = new System.Drawing.Size(66, 24);
            this.Login_Label.TabIndex = 6;
            this.Login_Label.Text = "EMAIL";
            this.Login_Label.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // Password_Label
            // 
            this.Password_Label.AutoSize = true;
            this.Password_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Password_Label.Location = new System.Drawing.Point(124, 285);
            this.Password_Label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Password_Label.Name = "Password_Label";
            this.Password_Label.Size = new System.Drawing.Size(118, 24);
            this.Password_Label.TabIndex = 7;
            this.Password_Label.Text = "PASSWORD";
            this.Password_Label.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // Age_Label
            // 
            this.Age_Label.AutoSize = true;
            this.Age_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Age_Label.Location = new System.Drawing.Point(128, 428);
            this.Age_Label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Age_Label.Name = "Age_Label";
            this.Age_Label.Size = new System.Drawing.Size(50, 24);
            this.Age_Label.TabIndex = 10;
            this.Age_Label.Text = "AGE";
            this.Age_Label.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // Age_Input
            // 
            this.Age_Input.Location = new System.Drawing.Point(132, 460);
            this.Age_Input.Margin = new System.Windows.Forms.Padding(2);
            this.Age_Input.Name = "Age_Input";
            this.Age_Input.Size = new System.Drawing.Size(632, 20);
            this.Age_Input.TabIndex = 9;
            // 
            // Area_Label
            // 
            this.Area_Label.AutoSize = true;
            this.Area_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Area_Label.Location = new System.Drawing.Point(128, 498);
            this.Area_Label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Area_Label.Name = "Area_Label";
            this.Area_Label.Size = new System.Drawing.Size(62, 24);
            this.Area_Label.TabIndex = 12;
            this.Area_Label.Text = "AREA";
            this.Area_Label.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // Area_Input
            // 
            this.Area_Input.Location = new System.Drawing.Point(132, 530);
            this.Area_Input.Margin = new System.Windows.Forms.Padding(2);
            this.Area_Input.Name = "Area_Input";
            this.Area_Input.Size = new System.Drawing.Size(632, 20);
            this.Area_Input.TabIndex = 11;
            // 
            // PN_Label
            // 
            this.PN_Label.AutoSize = true;
            this.PN_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PN_Label.Location = new System.Drawing.Point(128, 570);
            this.PN_Label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.PN_Label.Name = "PN_Label";
            this.PN_Label.Size = new System.Drawing.Size(164, 24);
            this.PN_Label.TabIndex = 15;
            this.PN_Label.Text = "PHONE NUMBER";
            this.PN_Label.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // PN_Input
            // 
            this.PN_Input.Location = new System.Drawing.Point(132, 602);
            this.PN_Input.Margin = new System.Windows.Forms.Padding(2);
            this.PN_Input.Name = "PN_Input";
            this.PN_Input.Size = new System.Drawing.Size(632, 20);
            this.PN_Input.TabIndex = 14;
            // 
            // CNIC_Label
            // 
            this.CNIC_Label.AutoSize = true;
            this.CNIC_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CNIC_Label.Location = new System.Drawing.Point(128, 355);
            this.CNIC_Label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.CNIC_Label.Name = "CNIC_Label";
            this.CNIC_Label.Size = new System.Drawing.Size(54, 24);
            this.CNIC_Label.TabIndex = 17;
            this.CNIC_Label.Text = "CNIC";
            this.CNIC_Label.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // CNIC_Input
            // 
            this.CNIC_Input.Location = new System.Drawing.Point(132, 387);
            this.CNIC_Input.Margin = new System.Windows.Forms.Padding(2);
            this.CNIC_Input.Name = "CNIC_Input";
            this.CNIC_Input.Size = new System.Drawing.Size(632, 20);
            this.CNIC_Input.TabIndex = 16;
            // 
            // Name_Label
            // 
            this.Name_Label.AutoSize = true;
            this.Name_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name_Label.Location = new System.Drawing.Point(124, 148);
            this.Name_Label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Name_Label.Name = "Name_Label";
            this.Name_Label.Size = new System.Drawing.Size(66, 24);
            this.Name_Label.TabIndex = 19;
            this.Name_Label.Text = "NAME";
            this.Name_Label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Name_Input
            // 
            this.Name_Input.Location = new System.Drawing.Point(128, 180);
            this.Name_Input.Margin = new System.Windows.Forms.Padding(2);
            this.Name_Input.Name = "Name_Input";
            this.Name_Input.Size = new System.Drawing.Size(632, 20);
            this.Name_Input.TabIndex = 18;
            // 
            // Error_Message
            // 
            this.Error_Message.AutoSize = true;
            this.Error_Message.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Error_Message.Location = new System.Drawing.Point(128, 703);
            this.Error_Message.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Error_Message.Name = "Error_Message";
            this.Error_Message.Size = new System.Drawing.Size(0, 24);
            this.Error_Message.TabIndex = 20;
            this.Error_Message.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // Signup
            // 
            this.AccessibleRole = System.Windows.Forms.AccessibleRole.TitleBar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.InfoText;
            this.ClientSize = new System.Drawing.Size(902, 783);
            this.Controls.Add(this.Error_Message);
            this.Controls.Add(this.Name_Label);
            this.Controls.Add(this.Name_Input);
            this.Controls.Add(this.CNIC_Label);
            this.Controls.Add(this.CNIC_Input);
            this.Controls.Add(this.PN_Label);
            this.Controls.Add(this.PN_Input);
            this.Controls.Add(this.Area_Label);
            this.Controls.Add(this.Area_Input);
            this.Controls.Add(this.Age_Label);
            this.Controls.Add(this.Age_Input);
            this.Controls.Add(this.Password_Label);
            this.Controls.Add(this.Login_Label);
            this.Controls.Add(this.Password_Input);
            this.Controls.Add(this.Email_Input);
            this.Controls.Add(this.Signup_Button);
            this.Controls.Add(this.Page_Title);
            this.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "Signup";
            this.Padding = new System.Windows.Forms.Padding(8);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Home";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Page_Title;
        private System.Windows.Forms.Button Signup_Button;
        private System.Windows.Forms.TextBox Email_Input;
        private System.Windows.Forms.TextBox Password_Input;
        private System.Windows.Forms.Label Login_Label;
        private System.Windows.Forms.Label Password_Label;
        private System.Windows.Forms.Label Age_Label;
        private System.Windows.Forms.TextBox Age_Input;
        private System.Windows.Forms.Label Area_Label;
        private System.Windows.Forms.TextBox Area_Input;
        private System.Windows.Forms.Label PN_Label;
        private System.Windows.Forms.TextBox PN_Input;
        private System.Windows.Forms.Label CNIC_Label;
        private System.Windows.Forms.TextBox CNIC_Input;
        private System.Windows.Forms.Label Name_Label;
        private System.Windows.Forms.TextBox Name_Input;
        private System.Windows.Forms.Label Error_Message;
    }
}