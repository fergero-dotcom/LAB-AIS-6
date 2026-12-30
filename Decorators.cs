using System;
using System.Collections.Generic;
using System.Linq;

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
        public English(IEmployeeInfo inner) : base(inner) { }
        protected override string Description => "Английский: Intermediate";
    }

    public sealed class Certificate
    {
        public string Name { get; }
        public DateTime Date { get; }

        public Certificate(string name, DateTime date)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Введите название сертификата.");
            if (date.Date > DateTime.Today) throw new ArgumentException("Дата выдачи ещё не наступила.");
            Name = name.Trim();
            Date = date.Date;
        }

        public override string ToString() => $"{Name}, {Date:dd.MM.yyyy}";
    }

    public sealed class EnglishCertificate : InfoDecorator
    {
        private readonly Certificate certificate;

        public EnglishCertificate(IEmployeeInfo inner, Certificate certificate) : base(inner)
        {
            this.certificate = certificate ?? throw new ArgumentNullException(nameof(certificate));
        }

        protected override string Description => "Сертификат: " + certificate;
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

    public sealed class Profile : IEmployeeInfo
    {
        public Employee Employee { get; }
        public bool HasEnglish { get; private set; }
        public IReadOnlyList<Certificate> Certificates { get; private set; } = new List<Certificate>();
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

        public void SetQualifications(bool english, IEnumerable<Certificate> certificates,
                                      bool degree, string field, string topic, int? year)
        {
            var added = new List<Certificate>();
            if (english && certificates != null) added = certificates.ToList();

            IEmployeeInfo next = Employee;
            if (english) next = new English(next);
            foreach (var certificate in added) next = new EnglishCertificate(next, certificate);
            if (degree) next = new Degree(next, field, topic, year);
            info = next;
            HasEnglish = english;
            Certificates = added;
            HasDegree = degree;
            Field = degree ? field : null;
            Topic = degree ? topic : null;
            Year = degree ? year : null;
        }

        public string GetInfo() => info.GetInfo();
        public override string ToString() => Employee.Name + "  /  " + Employee.GetInfo();
    }
}
