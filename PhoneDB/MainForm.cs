using Microsoft.EntityFrameworkCore;
using PhoneDB.Modals;

namespace PhoneDB
{
    public partial class MainForm : Form
    {
        private PhoneContext? dbContext;
        private int current;
        private int currentId;
        public MainForm()
        {
            InitializeComponent();
            current = -1;
            currentId = -1;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // создаем объект контекста
            this.dbContext = new PhoneContext();
            // проверяем, что контекст создан
            if (dbContext != null)
            {
                // загружаем данные справочника
                this.dbContext.Phonebooks.Load();
                // загружаем первую строчку таблицы справочника
                var phone = dbContext.Phonebooks
                    .OrderBy(b => b.Id)
                    .First();

                if (phone != null)
                    current = 0;
                PrintElement(phone);
            }
        }

        private void NextButton_Click(object sender, EventArgs e)
        {
            if (dbContext != null)
            {
                if (current != -1 && current < dbContext.Phonebooks.Count<Phonebook>() - 1)
                {
                    current++;
                    var phone = dbContext.Phonebooks
                        .Where(b => b.Id == dbContext.Phonebooks.ToArray()[current].Id)
                        .ToArray();
                    PrintElement(phone[0]);
                }
                else
                    MessageBox.Show("Следующей записи не существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void PreviousButton_Click(object sender, EventArgs e)
        {
            if (dbContext != null)
            {
                if (current > 0)
                {
                    current--;
                    var phone = dbContext.Phonebooks
                        .Where(b => b.Id == dbContext.Phonebooks.ToArray()[current].Id)
                        .ToArray();
                    PrintElement(phone[0]);
                }
                else
                    MessageBox.Show("Предыдующей записи не существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void добавитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dbContext != null)
            {
                Phonebook phone = new Phonebook();

                AddForm _AddForm = new AddForm(phone, AddOrEdit.Add);

                _AddForm.ShowDialog();

                if (_AddForm.isAdded)
                {
                    Phonebook _phone = dbContext.Phonebooks.FirstOrDefault(obj => obj.Lastname == _AddForm.Phone.Lastname &&
                                                                                  obj.Name == _AddForm.Phone.Name &&
                                                                                  obj.Patronymic == _AddForm.Phone.Patronymic &&
                                                                                  obj.Street == _AddForm.Phone.Street &&
                                                                                  obj.House == _AddForm.Phone.House &&
                                                                                  obj.Flat == _AddForm.Phone.Flat &&
                                                                                  obj.Phone == _AddForm.Phone.Phone);
                    if (_phone != null)
                    {
                        MessageBox.Show("Данный абонент уже существует в телефонной книжке!");
                        return;
                    }

                    current = dbContext.Phonebooks.Count<Phonebook>();

                    dbContext.Add(_AddForm.Phone);

                    dbContext.SaveChanges();

                    PrintElement(_AddForm.Phone);
                }
            }
        }

        private void изменитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dbContext != null)
            {
                if (dbContext.Phonebooks.Count<Phonebook>() > 0)
                {
                    Phonebook phone = new Phonebook();
                    phone.Lastname = LastnameTextBox.Text;
                    phone.Name = NameTextBox.Text;
                    phone.Patronymic = PatronymicTextBox.Text;
                    phone.Street = StreetTextBox.Text;
                    phone.House = (int)(HouseNumericUpDown.Value);
                    phone.Flat = (int)(FlatNumericUpDown.Value);
                    phone.Phone = PhoneTextBox.Text;

                    var changedPhone = dbContext.Phonebooks.FirstOrDefault(obj => obj.Id == currentId);

                    AddForm _EditForm = new AddForm(phone, AddOrEdit.Edit);
                    _EditForm.ShowDialog();


                    if (changedPhone != null)
                    {
                        changedPhone.Lastname = _EditForm.Phone.Lastname;
                        changedPhone.Name = _EditForm.Phone.Name;
                        changedPhone.Patronymic = _EditForm.Phone.Patronymic;
                        changedPhone.Street = _EditForm.Phone.Street;
                        changedPhone.House = _EditForm.Phone.House;
                        changedPhone.Flat = _EditForm.Phone.Flat;
                        changedPhone.Phone = _EditForm.Phone.Phone;

                        dbContext.SaveChanges();
                        PrintElement(changedPhone);
                    }
                }
                else
                    PrintEmptyPhoneBookMessage();
            }
        }
        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dbContext != null)
            {
                if (dbContext.Phonebooks.Count<Phonebook>() > 0)
                {
                    int _current = current;

                    if (current == dbContext.Phonebooks.Count<Phonebook>() - 1)
                        current--;

                    var deletedPhone = dbContext.Phonebooks.FirstOrDefault(obj => obj.Id == currentId);

                    if (deletedPhone != null)
                    {
                        dbContext.Remove(deletedPhone);
                        dbContext.SaveChanges();

                        int _currentId = dbContext.Phonebooks.ToArray()[current].Id;
                        PrintElement(dbContext.Phonebooks.FirstOrDefault(obj => obj.Id == _currentId));
                    }
                }
                else
                    PrintEmptyPhoneBookMessage();
            }
        }
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void PrintElement(Phonebook phone)
        {
            if (phone != null)
            {
                LastnameTextBox.Text = phone.Lastname;
                NameTextBox.Text = phone.Name;
                PatronymicTextBox.Text = phone.Patronymic;
                StreetTextBox.Text = phone.Street;
                HouseNumericUpDown.Value = phone.House;
                FlatNumericUpDown.Value = (int)(phone.Flat);
                PhoneTextBox.Text = phone.Phone;

                currentId = phone.Id;
            }
            NumberToolStripStatusLabel.Text = (current + 1).ToString();
            QuantityToolStripStatusLabel.Text = dbContext.Phonebooks.Count<Phonebook>().ToString();
        }

        private void PrintEmptyPhoneBookMessage()
        {
            MessageBox.Show("Справочник пуст!", "Телефонный справочник", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

    }
    public enum AddOrEdit
    {
        Add,
        Edit
    }

}
