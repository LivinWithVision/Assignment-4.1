namespace Assignment_4._1
{
    partial class AddContact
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
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtMobileNumber = new TextBox();
            txtWorkNumber = new TextBox();
            txtAddress = new TextBox();
            btnSaveContact = new Button();
            SuspendLayout();
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(34, 43);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.PlaceholderText = "First Name";
            txtFirstName.Size = new Size(150, 31);
            txtFirstName.TabIndex = 0;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(211, 43);
            txtLastName.Name = "txtLastName";
            txtLastName.PlaceholderText = "Last Name";
            txtLastName.Size = new Size(150, 31);
            txtLastName.TabIndex = 1;
            // 
            // txtMobileNumber
            // 
            txtMobileNumber.Location = new Point(406, 43);
            txtMobileNumber.Name = "txtMobileNumber";
            txtMobileNumber.PlaceholderText = "Mobile Number";
            txtMobileNumber.Size = new Size(150, 31);
            txtMobileNumber.TabIndex = 2;
            // 
            // txtWorkNumber
            // 
            txtWorkNumber.Location = new Point(590, 43);
            txtWorkNumber.Name = "txtWorkNumber";
            txtWorkNumber.PlaceholderText = "Work Number";
            txtWorkNumber.Size = new Size(150, 31);
            txtWorkNumber.TabIndex = 3;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(780, 43);
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "Address";
            txtAddress.Size = new Size(150, 31);
            txtAddress.TabIndex = 4;
            // 
            // btnSaveContact
            // 
            btnSaveContact.Location = new Point(373, 215);
            btnSaveContact.Name = "btnSaveContact";
            btnSaveContact.Size = new Size(206, 34);
            btnSaveContact.TabIndex = 5;
            btnSaveContact.Text = "Save New Contact";
            btnSaveContact.UseVisualStyleBackColor = true;
            btnSaveContact.Click += btnSaveContact_Click;
            // 
            // AddContact
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(963, 345);
            Controls.Add(btnSaveContact);
            Controls.Add(txtAddress);
            Controls.Add(txtWorkNumber);
            Controls.Add(txtMobileNumber);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Name = "AddContact";
            Text = "AddContact";
            Load += AddContact_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtMobileNumber;
        private TextBox txtWorkNumber;
        private TextBox txtAddress;
        private Button btnSaveContact;
    }
}