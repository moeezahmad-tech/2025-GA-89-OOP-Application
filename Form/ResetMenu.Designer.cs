namespace Application_GUI.Form
{
    partial class ResetMenu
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
            this.Page_Title = new System.Windows.Forms.Label();
            this.Login_Button = new System.Windows.Forms.Button();
            this.Email_Input = new System.Windows.Forms.TextBox();
            this.CNIC_Field = new System.Windows.Forms.TextBox();
            this.Login_Label = new System.Windows.Forms.Label();
            this.Password_Label = new System.Windows.Forms.Label();
            this.Error_Message = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.PhoneNumber_Field = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Password_Field = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // Page_Title
            // 
            this.Page_Title.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Page_Title.AutoSize = true;
            this.Page_Title.Font = new System.Drawing.Font("Arial Rounded MT Bold", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Page_Title.Location = new System.Drawing.Point(155, 80);
            this.Page_Title.Name = "Page_Title";
            this.Page_Title.Size = new System.Drawing.Size(670, 93);
            this.Page_Title.TabIndex = 0;
            this.Page_Title.Text = "Reset Password";
            this.Page_Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Login_Button
            // 
            this.Login_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Login_Button.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Login_Button.Location = new System.Drawing.Point(172, 549);
            this.Login_Button.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Login_Button.Name = "Login_Button";
            this.Login_Button.Size = new System.Drawing.Size(288, 49);
            this.Login_Button.TabIndex = 3;
            this.Login_Button.Text = "RESET PASSWORD";
            this.Login_Button.UseVisualStyleBackColor = true;
            this.Login_Button.Click += new System.EventHandler(this.Login_Button_Click);
            // 
            // Email_Input
            // 
            this.Email_Input.Location = new System.Drawing.Point(170, 238);
            this.Email_Input.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Email_Input.Name = "Email_Input";
            this.Email_Input.Size = new System.Drawing.Size(768, 22);
            this.Email_Input.TabIndex = 4;
            // 
            // CNIC_Field
            // 
            this.CNIC_Field.Location = new System.Drawing.Point(171, 325);
            this.CNIC_Field.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CNIC_Field.Name = "CNIC_Field";
            this.CNIC_Field.Size = new System.Drawing.Size(768, 22);
            this.CNIC_Field.TabIndex = 5;
            // 
            // Login_Label
            // 
            this.Login_Label.AutoSize = true;
            this.Login_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Login_Label.Location = new System.Drawing.Point(164, 199);
            this.Login_Label.Name = "Login_Label";
            this.Login_Label.Size = new System.Drawing.Size(83, 29);
            this.Login_Label.TabIndex = 6;
            this.Login_Label.Text = "EMAIL";
            this.Login_Label.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // Password_Label
            // 
            this.Password_Label.AutoSize = true;
            this.Password_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Password_Label.Location = new System.Drawing.Point(165, 285);
            this.Password_Label.Name = "Password_Label";
            this.Password_Label.Size = new System.Drawing.Size(71, 29);
            this.Password_Label.TabIndex = 7;
            this.Password_Label.Text = "CNIC";
            this.Password_Label.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // Error_Message
            // 
            this.Error_Message.AutoSize = true;
            this.Error_Message.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Error_Message.ForeColor = System.Drawing.Color.Firebrick;
            this.Error_Message.Location = new System.Drawing.Point(167, 600);
            this.Error_Message.Name = "Error_Message";
            this.Error_Message.Size = new System.Drawing.Size(0, 29);
            this.Error_Message.TabIndex = 8;
            this.Error_Message.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(165, 373);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(209, 29);
            this.label1.TabIndex = 10;
            this.label1.Text = "PHONE NUMBER";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // PhoneNumber_Field
            // 
            this.PhoneNumber_Field.Location = new System.Drawing.Point(171, 413);
            this.PhoneNumber_Field.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.PhoneNumber_Field.Name = "PhoneNumber_Field";
            this.PhoneNumber_Field.Size = new System.Drawing.Size(768, 22);
            this.PhoneNumber_Field.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(166, 461);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(213, 29);
            this.label2.TabIndex = 12;
            this.label2.Text = "NEW PASSWORD";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Password_Field
            // 
            this.Password_Field.Location = new System.Drawing.Point(172, 501);
            this.Password_Field.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Password_Field.Name = "Password_Field";
            this.Password_Field.Size = new System.Drawing.Size(768, 22);
            this.Password_Field.TabIndex = 11;
            // 
            // ResetMenu
            // 
            this.AccessibleRole = System.Windows.Forms.AccessibleRole.TitleBar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.InfoText;
            this.ClientSize = new System.Drawing.Size(1197, 707);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Password_Field);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.PhoneNumber_Field);
            this.Controls.Add(this.Error_Message);
            this.Controls.Add(this.Password_Label);
            this.Controls.Add(this.Login_Label);
            this.Controls.Add(this.CNIC_Field);
            this.Controls.Add(this.Email_Input);
            this.Controls.Add(this.Login_Button);
            this.Controls.Add(this.Page_Title);
            this.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "ResetMenu";
            this.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Home";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Page_Title;
        private System.Windows.Forms.Button Login_Button;
        private System.Windows.Forms.TextBox Email_Input;
        private System.Windows.Forms.TextBox CNIC_Field;
        private System.Windows.Forms.Label Login_Label;
        private System.Windows.Forms.Label Password_Label;
        private System.Windows.Forms.Label Error_Message;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox PhoneNumber_Field;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox Password_Field;
    }
}