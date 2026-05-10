using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace Assignment_4._1
{
    public partial class AddContact : Form
    {
        public Person NewPerson { get; private set; }
        public string Key { get; private set; } 
        public AddContact()
        {
            InitializeComponent();
        }

        private void AddContact_Load(object sender, EventArgs e)
        {

        }

        private void btnSaveContact_Click(object sender, EventArgs e)
        {
            string key = txtFirstName.Text + "_" + txtLastName.Text;

            NewPerson = new Person
            {
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                MobilePhone = int.Parse(txtMobileNumber.Text),
                WorkPhone = int.Parse(txtWorkNumber.Text),
                Address = txtAddress.Text
            };

            Key = key;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
