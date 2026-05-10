using Microsoft.VisualBasic.Devices;
using System.Drawing.Text;

namespace Assignment_4._1
{
    public partial class Form1 : Form
    {
        private BindingSource bs = new BindingSource();
        public Form1()
        {
            InitializeComponent();
        }

        private void RefreshGrid()
        {
            var list = Data.phoneBook
                .Select(x => new
                {
                    Key = x.Key,
                    x.Value.FirstName,
                    x.Value.LastName,
                    x.Value.MobilePhone,
                    x.Value.WorkPhone,
                    x.Value.Address
                })
                .ToList();

            bs.DataSource = list;
            gridPhoneBookData.DataSource = bs;
        }

        private string GetSelectedKey()
        {
            return gridPhoneBookData.CurrentRow?.Cells["Key"].Value?.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btnAddContact_Click(object sender, EventArgs e)
        {
            AddContact addContact = new AddContact();
            if (addContact.ShowDialog() == DialogResult.OK)
            {
                var key = addContact.Key;

                if (!Data.phoneBook.ContainsKey(key))
                {
                    Data.phoneBook[key] = addContact.NewPerson;
                    RefreshGrid();
                }
                else
                {
                    MessageBox.Show("Contact already exists.");
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to delete this contact?", "Warning", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                var key = GetSelectedKey();
                if (key != null)
                {
                    Data.phoneBook.Remove(key);
                    RefreshGrid();
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var userSearch = txtSearchBox.Text;
            if (Data.phoneBook.TryGetValue(userSearch, out Person person))
            {
                gridPhoneBookData.DataSource = null;
                gridPhoneBookData.DataSource = new List<Person> { person};
            }
            MessageBox.Show("User does not exist");
        }
    }
}
