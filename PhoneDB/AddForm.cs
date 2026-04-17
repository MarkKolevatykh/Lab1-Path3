using PhoneDB.Modals;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoneDB
{
    public partial class AddForm : Form
    {
        public Phonebook Phone;
        public bool isAdded;
        public AddForm(Phonebook _Phone, AddOrEdit MyType)
        {
            InitializeComponent();
            Phone = _Phone;

            if (MyType == AddOrEdit.Add)
            {
                Text = "Добавление абонента";
                AddButton.Text = "Добавить";
            }
            else
            {
                Text = "Изменение абонента";
                AddButton.Text = "Изменить";

                LastnameTextBox.Text = Phone.Lastname;
                NameTextBox.Text = Phone.Name;
                PatronymicTextBox.Text = Phone.Patronymic;
                StreetTextBox.Text = Phone.Street;
                HouseNumericUpDown.Value = Phone.House;
                FlatNumericUpDown.Value = (int)(Phone.Flat);
                PhoneTextBox.Text = Phone.Phone;
            }
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            Phone.Lastname = LastnameTextBox.Text;
            Phone.Name = NameTextBox.Text;
            Phone.Patronymic = PatronymicTextBox.Text;
            Phone.Street = StreetTextBox.Text;
            Phone.House = (int)(HouseNumericUpDown.Value);
            Phone.Flat = (int)(FlatNumericUpDown.Value);
            Phone.Phone = PhoneTextBox.Text;

            isAdded = true;

            Close();
        }
    }
}
