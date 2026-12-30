using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Lab6
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new StaffForm());
        }
    }

    public class Screen : Form
    {
        protected Screen(string title, int width, int height)
        {
            Text = title;
            Font = new Font("Segoe UI", 10);
            ForeColor = Color.FromArgb(25, 45, 66);
            BackColor = Color.FromArgb(244, 247, 250);
            ClientSize = new Size(width, height);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
        }

        protected T Place<T>(T control, int x, int y, int width, int height = 30) where T : Control
        {
            control.SetBounds(x, y, width, height);
            Controls.Add(control);
            return control;
        }

        protected Label Caption(string text, int x, int y, int width, float size = 10)
        {
            return Place(new Label { Text = text, AutoEllipsis = true,
                Font = new Font("Segoe UI", size, size > 10 ? FontStyle.Bold : FontStyle.Regular) },
                x, y, width, size > 12 ? 42 : 26);
        }

        protected Button ActionButton(string text, int x, int y, int width, Action action)
        {
            var button = Place(new Button { Text = text, FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White, BackColor = Color.FromArgb(0, 100, 99) }, x, y, width, 40);
            button.FlatAppearance.BorderSize = 0;
            button.Click += (s, e) =>
            {
                try { action(); }
                catch (ArgumentException error)
                {
                    MessageBox.Show(this, error.Message, "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            return button;
        }
    }

    public sealed class StaffForm : Screen
    {
        private readonly ListBox list;
        private readonly ComboBox banks;
        private readonly Label person, amount, breakdown;
        private readonly TextBox info;
        private Profile Selected => (Profile)list.SelectedItem;

        public StaffForm() : base("LAB AIS 6 | Сотрудники", 920, 530)
        {
            Caption("Сотрудники", 24, 20, 320, 18);
            list = Place(new ListBox { IntegralHeight = false, HorizontalScrollbar = true,
                BorderStyle = BorderStyle.FixedSingle, ItemHeight = 28 }, 24, 76, 340, 370);
            ActionButton("Добавить сотрудника", 24, 462, 340, AddEmployee);
            person = Caption("", 392, 20, 500, 16);
            Caption("Должность и квалификация", 392, 76, 490, 11);
            info = Place(new TextBox { ReadOnly = true, Multiline = true, BackColor = Color.White,
                ScrollBars = ScrollBars.Vertical, BorderStyle = BorderStyle.FixedSingle }, 392, 108, 500, 118);
            ActionButton("Изменить характеристики", 392, 238, 244, Edit);
            Caption("Банк для перечисления зарплаты", 392, 305, 490, 11);
            banks = Place(new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "Name" }, 392, 338, 500);
            banks.Items.AddRange(new IBank[] { new Sberbank(), new Gazprombank() });
            breakdown = Caption("", 392, 387, 500);
            amount = Caption("", 392, 425, 500, 16);
            amount.ForeColor = Color.Teal;
            Caption("Банк меняется сразу, только у выбранного сотрудника.", 392, 476, 500);
            banks.SelectedIndexChanged += (s, e) =>
            {
                if (Selected == null || banks.SelectedItem == null) return;
                Selected.Employee.ChangeBank((IBank)banks.SelectedItem);
                ShowPayment();
            };
            list.SelectedIndexChanged += (s, e) => RefreshProfile();

            list.Items.Add(new Profile(new Technician("Ирина Волкова", 60000m, (IBank)banks.Items[0])));
            list.Items.Add(new Profile(new Researcher("Олег Орлов", 100000m, (IBank)banks.Items[1])));
            list.SelectedIndex = 0;
        }

        private void AddEmployee()
        {
            using (var dialog = new AddForm((IBank)banks.Items[0]))
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    list.SelectedIndex = list.Items.Add(new Profile(dialog.Result));
        }

        private void Edit()
        {
            if (Selected == null) return;
            using (var dialog = new QualificationsForm(Selected))
                if (dialog.ShowDialog(this) == DialogResult.OK) RefreshProfile();
        }

        private void RefreshProfile()
        {
            if (Selected == null) return;
            person.Text = Selected.Employee.Name;
            info.Text = Selected.GetInfo();
            banks.SelectedItem = Selected.Employee.Bank;
            ShowPayment();
        }

        private void ShowPayment()
        {
            var employee = Selected.Employee;
            breakdown.Text = $"Оклад: {employee.Salary:N2} ₽     Комиссия: {employee.Commission:N2} ₽";
            amount.Text = $"К выплате: {employee.Transfer:N2} ₽";
        }
    }

    public sealed class AddForm : Screen
    {
        public Employee Result { get; private set; }

        public AddForm(IBank bank) : base("Новый сотрудник", 440, 335)
        {
            Caption("ФИО", 24, 20, 390);
            var name = Place(new TextBox(), 24, 48, 390);
            Caption("Должность", 24, 88, 390);
            var role = Place(new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 24, 116, 390);
            role.Items.AddRange(new[] { "Лаборант", "Научный сотрудник", "Инженер" });
            role.SelectedIndex = 0;
            Caption("Оклад в месяц, ₽", 24, 156, 390);
            var salary = Place(new NumericUpDown { DecimalPlaces = 2, Maximum = 999999999,
                ThousandsSeparator = true, Increment = 1000 }, 24, 184, 390);
            Caption("Начальный банк: " + bank.Name, 24, 222, 390);
            AcceptButton = ActionButton("Добавить", 24, 266, 390, () =>
            {
                switch (role.SelectedIndex)
                {
                    case 0: Result = new Technician(name.Text, salary.Value, bank); break;
                    case 1: Result = new Researcher(name.Text, salary.Value, bank); break;
                    default: Result = new Engineer(name.Text, salary.Value, bank); break;
                }
                DialogResult = DialogResult.OK;
            });
        }
    }

    public sealed class QualificationsForm : Screen
    {
        public QualificationsForm(Profile profile) : base("Характеристики | " + profile.Employee.Name, 520, 630)
        {
            var english = Place(new CheckBox { Text = "Английский • Intermediate", Checked = profile.HasEnglish }, 24, 16, 460);
            Caption("Название сертификата", 24, 58, 286);
            Caption("Дата выдачи", 322, 58, 172);
            var cert = Place(new TextBox(), 24, 86, 280);
            var date = Place(new DateTimePicker { Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Today, Value = DateTime.Today }, 322, 86, 170);
            var certificates = Place(new ListBox { IntegralHeight = false, HorizontalScrollbar = true,
                BorderStyle = BorderStyle.FixedSingle }, 24, 176, 468, 110);
            foreach (var item in profile.Certificates) certificates.Items.Add(item);
            Action addCertificate = () =>
            {
                certificates.Items.Add(new Certificate(cert.Text, date.Value));
                cert.Clear();
            };
            var add = ActionButton("Добавить сертификат", 24, 124, 268, addCertificate);
            var remove = ActionButton("Удалить", 308, 124, 184, () =>
            {
                if (certificates.SelectedIndex >= 0) certificates.Items.RemoveAt(certificates.SelectedIndex);
            });
            var degree = Place(new CheckBox { Text = "Учёная степень", Checked = profile.HasDegree }, 24, 304, 460);
            Caption("Область наук", 24, 345, 280);
            Caption("Год защиты", 322, 345, 160);
            var field = Place(new TextBox { Text = profile.Field }, 24, 373, 280);
            var year = Place(new TextBox { Text = profile.Year.ToString() }, 322, 373, 170);
            Caption("Тема диссертации", 24, 416, 460);
            var topic = Place(new TextBox { Text = profile.Topic }, 24, 444, 468);
            Caption("Сведения о степени можно заполнить позже.", 24, 488, 460);
            Action enable = () =>
            {
                cert.Enabled = date.Enabled = certificates.Enabled = add.Enabled = remove.Enabled = english.Checked;
                field.Enabled = year.Enabled = topic.Enabled = degree.Checked;
            };
            english.CheckedChanged += (s, e) => enable();
            degree.CheckedChanged += (s, e) => enable();
            enable();
            AcceptButton = ActionButton("Сохранить", 24, 556, 268, () =>
            {
                int? parsed = null;
                if (degree.Checked && !string.IsNullOrWhiteSpace(year.Text))
                {
                    if (!int.TryParse(year.Text, out int value)) throw new ArgumentException("Год должен быть числом.");
                    parsed = value;
                }
                if (english.Checked && !string.IsNullOrWhiteSpace(cert.Text)) addCertificate();
                profile.SetQualifications(english.Checked, certificates.Items.Cast<Certificate>(),
                    degree.Checked, field.Text, topic.Text, parsed);
                DialogResult = DialogResult.OK;
            });
            CancelButton = ActionButton("Отмена", 308, 556, 184, () => DialogResult = DialogResult.Cancel);
        }
    }
}
