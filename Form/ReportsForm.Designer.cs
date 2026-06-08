namespace Application_GUI.Form
{
    partial class ReportsForm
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
            this.Area_Label = new System.Windows.Forms.Label();
            this.Title_Label = new System.Windows.Forms.Label();
            this.Title_input = new System.Windows.Forms.TextBox();
            this.Error_Message = new System.Windows.Forms.Label();
            this.Description_Input = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // Page_Title
            // 
            this.Page_Title.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Page_Title.AutoSize = true;
            this.Page_Title.Font = new System.Drawing.Font("Arial Rounded MT Bold", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Page_Title.Location = new System.Drawing.Point(159, 57);
            this.Page_Title.Name = "Page_Title";
            this.Page_Title.Size = new System.Drawing.Size(350, 93);
            this.Page_Title.TabIndex = 0;
            this.Page_Title.Text = "Reports";
            this.Page_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Signup_Button
            // 
            this.Signup_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Signup_Button.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Signup_Button.Location = new System.Drawing.Point(175, 599);
            this.Signup_Button.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Signup_Button.Name = "Signup_Button";
            this.Signup_Button.Size = new System.Drawing.Size(253, 48);
            this.Signup_Button.TabIndex = 3;
            this.Signup_Button.Text = "Add Reports";
            this.Signup_Button.UseVisualStyleBackColor = true;
            this.Signup_Button.Click += new System.EventHandler(this.Signup_Button_Click);
            // 
            // Area_Label
            // 
            this.Area_Label.AutoSize = true;
            this.Area_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Area_Label.Location = new System.Drawing.Point(166, 268);
            this.Area_Label.Name = "Area_Label";
            this.Area_Label.Size = new System.Drawing.Size(177, 29);
            this.Area_Label.TabIndex = 12;
            this.Area_Label.Text = "DESCRIPTION";
            this.Area_Label.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // Title_Label
            // 
            this.Title_Label.AutoSize = true;
            this.Title_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Title_Label.Location = new System.Drawing.Point(165, 182);
            this.Title_Label.Name = "Title_Label";
            this.Title_Label.Size = new System.Drawing.Size(80, 29);
            this.Title_Label.TabIndex = 19;
            this.Title_Label.Text = "TITLE";
            this.Title_Label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Title_input
            // 
            this.Title_input.Location = new System.Drawing.Point(171, 222);
            this.Title_input.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Title_input.Name = "Title_input";
            this.Title_input.Size = new System.Drawing.Size(841, 22);
            this.Title_input.TabIndex = 18;
            // 
            // Error_Message
            // 
            this.Error_Message.AutoSize = true;
            this.Error_Message.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Error_Message.Location = new System.Drawing.Point(170, 673);
            this.Error_Message.Name = "Error_Message";
            this.Error_Message.Size = new System.Drawing.Size(0, 29);
            this.Error_Message.TabIndex = 20;
            this.Error_Message.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // Description_Input
            // 
            this.Description_Input.Location = new System.Drawing.Point(171, 312);
            this.Description_Input.Name = "Description_Input";
            this.Description_Input.Size = new System.Drawing.Size(841, 249);
            this.Description_Input.TabIndex = 21;
            this.Description_Input.Text = "";
            // 
            // ReportsForm
            // 
            this.AccessibleRole = System.Windows.Forms.AccessibleRole.TitleBar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.InfoText;
            this.ClientSize = new System.Drawing.Size(1203, 762);
            this.Controls.Add(this.Description_Input);
            this.Controls.Add(this.Error_Message);
            this.Controls.Add(this.Title_Label);
            this.Controls.Add(this.Title_input);
            this.Controls.Add(this.Area_Label);
            this.Controls.Add(this.Signup_Button);
            this.Controls.Add(this.Page_Title);
            this.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "ReportsForm";
            this.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Home";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Page_Title;
        private System.Windows.Forms.Button Signup_Button;
        private System.Windows.Forms.Label Area_Label;
        private System.Windows.Forms.Label Title_Label;
        private System.Windows.Forms.TextBox Title_input;
        private System.Windows.Forms.Label Error_Message;
        private System.Windows.Forms.RichTextBox Description_Input;
    }
}