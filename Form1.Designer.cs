namespace Assignment_4._1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gridPhoneBookData = new DataGridView();
            btnAddContact = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            txtSearchBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)gridPhoneBookData).BeginInit();
            SuspendLayout();
            // 
            // gridPhoneBookData
            // 
            gridPhoneBookData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridPhoneBookData.GridColor = Color.Silver;
            gridPhoneBookData.Location = new Point(12, 12);
            gridPhoneBookData.Name = "gridPhoneBookData";
            gridPhoneBookData.RowHeadersWidth = 62;
            gridPhoneBookData.Size = new Size(1258, 523);
            gridPhoneBookData.TabIndex = 0;
            // 
            // btnAddContact
            // 
            btnAddContact.BackColor = Color.OliveDrab;
            btnAddContact.Font = new Font("Segoe UI", 18F);
            btnAddContact.Location = new Point(12, 555);
            btnAddContact.Name = "btnAddContact";
            btnAddContact.Size = new Size(333, 59);
            btnAddContact.TabIndex = 1;
            btnAddContact.Text = "Add Contact";
            btnAddContact.UseVisualStyleBackColor = false;
            btnAddContact.Click += btnAddContact_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Font = new Font("Segoe UI", 18F);
            btnDelete.Location = new Point(937, 555);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(333, 59);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete Contact";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.ActiveCaption;
            btnSearch.Font = new Font("Segoe UI", 18F);
            btnSearch.Location = new Point(463, 655);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(333, 58);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search Contacts";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearchBox
            // 
            txtSearchBox.Font = new Font("Segoe UI", 18F);
            txtSearchBox.Location = new Point(463, 559);
            txtSearchBox.Name = "txtSearchBox";
            txtSearchBox.PlaceholderText = "Name: First Last";
            txtSearchBox.Size = new Size(333, 55);
            txtSearchBox.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1284, 787);
            Controls.Add(txtSearchBox);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnAddContact);
            Controls.Add(gridPhoneBookData);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)gridPhoneBookData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView gridPhoneBookData;
        private Button btnAddContact;
        private Button btnDelete;
        private Button btnSearch;
        private TextBox txtSearchBox;
    }
}
