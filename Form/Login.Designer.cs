namespace Application_GUI.Forms
{
    partial class Login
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
            this.Login_Button = new System.Windows.Forms.Button();
            this.Email_Input = new System.Windows.Forms.TextBox();
            this.Password_Input = new System.Windows.Forms.TextBox();
            this.Login_Label = new System.Windows.Forms.Label();
            this.Password_Label = new System.Windows.Forms.Label();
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
            this.Page_Title.Location = new System.Drawing.Point(119, 73);
            this.Page_Title.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Page_Title.Name = "Page_Title";
            this.Page_Title.Size = new System.Drawing.Size(242, 75);
            this.Page_Title.TabIndex = 0;
            this.Page_Title.Text = "LOGIN";
            this.Page_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Login_Button
            // 
            this.Login_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Login_Button.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Login_Button.Location = new System.Drawing.Point(128, 370);
            this.Login_Button.Margin = new System.Windows.Forms.Padding(2);
            this.Login_Button.Name = "Login_Button";
            this.Login_Button.Size = new System.Drawing.Size(216, 40);
            this.Login_Button.TabIndex = 3;
            this.Login_Button.Text = "LOGIN";
            this.Login_Button.UseVisualStyleBackColor = true;
            this.Login_Button.Click += new System.EventHandler(this.Login_Button_Click);
            // 
            // Email_Input
            // 
            this.Email_Input.Location = new System.Drawing.Point(128, 234);
            this.Email_Input.Margin = new System.Windows.Forms.Padding(2);
            this.Email_Input.Name = "Email_Input";
            this.Email_Input.Size = new System.Drawing.Size(577, 20);
            this.Email_Input.TabIndex = 4;
            // 
            // Password_Input
            // 
            this.Password_Input.Location = new System.Drawing.Point(128, 320);
            this.Password_Input.Margin = new System.Windows.Forms.Padding(2);
            this.Password_Input.Name = "Password_Input";
            this.Password_Input.Size = new System.Drawing.Size(577, 20);
            this.Password_Input.TabIndex = 5;
            // 
            // Login_Label
            // 
            this.Login_Label.AutoSize = true;
            this.Login_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Login_Label.Location = new System.Drawing.Point(124, 202);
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
            this.Password_Label.Location = new System.Drawing.Point(124, 288);
            this.Password_Label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Password_Label.Name = "Password_Label";
            this.Password_Label.Size = new System.Drawing.Size(118, 24);
            this.Password_Label.TabIndex = 7;
            this.Password_Label.Text = "PASSWORD";
            this.Password_Label.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // Error_Message
            // 
            this.Error_Message.AutoSize = true;
            this.Error_Message.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Error_Message.ForeColor = System.Drawing.Color.Firebrick;
            this.Error_Message.Location = new System.Drawing.Point(124, 434);
            this.Error_Message.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Error_Message.Name = "Error_Message";
            this.Error_Message.Size = new System.Drawing.Size(0, 24);
            this.Error_Message.TabIndex = 8;
            this.Error_Message.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // Login
            // 
            this.AccessibleRole = System.Windows.Forms.AccessibleRole.TitleBar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.InfoText;
            this.ClientSize = new System.Drawing.Size(898, 561);
            this.Controls.Add(this.Error_Message);
            this.Controls.Add(this.Password_Label);
            this.Controls.Add(this.Login_Label);
            this.Controls.Add(this.Password_Input);
            this.Controls.Add(this.Email_Input);
            this.Controls.Add(this.Login_Button);
            this.Controls.Add(this.Page_Title);
            this.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "Login";
            this.Padding = new System.Windows.Forms.Padding(8);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Home";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Page_Title;
        private System.Windows.Forms.Button Login_Button;
        private System.Windows.Forms.TextBox Email_Input;
        private System.Windows.Forms.TextBox Password_Input;
        private System.Windows.Forms.Label Login_Label;
        private System.Windows.Forms.Label Password_Label;
        private System.Windows.Forms.Label Error_Message;
    }
}