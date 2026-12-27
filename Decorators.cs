using System;

namespace Lab6
{
    public abstract class InfoDecorator : IEmployeeInfo
    {
        private readonly IEmployeeInfo inner;
        protected InfoDecorator(IEmployeeInfo inner)
        {
            this.inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        protected abstract string Description { get; }
        public string GetInfo() => inner.GetInfo() + Environment.NewLine + Description;
    }

    public sealed class English : InfoDecorator
    {
        private readonly string certificate;
        private readonly DateTime? date;

        public English(IEmployeeInfo inner, string certificate = null, DateTime? date = null) : base(inner)
        {
            this.certificate = certificate?.Trim();
            this.date = date?.Date;
            if (date.HasValue == string.IsNullOrEmpty(this.certificate))
                throw new ArgumentException("Для сертификата нужны и название, и дата.");
            if (this.date > DateTime.Today) throw new ArgumentException("Дата выдачи ещё не наступила.");
        }

        protected override string Description => "Английский: Intermediate" +
            (date.HasValue ? $" · {certificate}, {date:dd.MM.yyyy}" : "");
    }

    public sealed class Degree : InfoDecorator
    {
        private readonly string details;
        public Degree(IEmployeeInfo inner, string field = null, string topic = null, int? year = null) : base(inner)
        {
            if (year.HasValue && (year < 1 || year > DateTime.Today.Year))
                throw new ArgumentException("Проверьте год защиты.");
            details = "Учёная степень";
            if (!string.IsNullOrWhiteSpace(field)) details += " · " + field.Trim();
            if (!string.IsNullOrWhiteSpace(topic)) details += " · «" + topic.Trim() + "»";
            if (year.HasValue) details += " · " + year;
        }

        protected override string Description => details;
    }

    // Не заменяем объект должности декоратором и не копируем его банковскую стратегию.
    public sealed class Profile : IEmployeeInfo
    {
        public Employee Employee { get; }
        public bool HasEnglish { get; private set; }
        public string Certificate { get; private set; }
        public DateTime? Date { get; private set; }
        public bool HasDegree { get; private set; }
        public string Field { get; private set; }
        public string Topic { get; private set; }
        public int? Year { get; private set; }
        private IEmployeeInfo info;
        public Profile(Employee employee)
        {
            Employee = employee ?? throw new ArgumentNullException(nameof(employee));
            info = Employee;
        }

        public void SetQualifications(bool english, string certificate, DateTime? date,
                                      bool degree, string field, string topic, int? year)
        {
            // Собираем новую цепочку до присваивания: при ошибке прежняя останется целой.
            IEmployeeInfo next = Employee;
            if (english) next = new English(next, certificate, date);
            if (degree) next = new Degree(next, field, topic, year);
            info = next;
            HasEnglish = english;
            Certificate = english ? certificate : null;
            Date = english ? date : null;
            HasDegree = degree;
            Field = degree ? field : null;
            Topic = degree ? topic : null;
            Year = degree ? year : null;
        }

        public string GetInfo() => info.GetInfo();
        public override string ToString() => Employee.Name + "  /  " + Employee.GetInfo();
    }
}
