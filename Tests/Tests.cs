using System;
using System.Linq;
using Lab6;

internal static class Tests
{
    static int count;
    static void Check(bool ok, string name)
    {
        if (!ok) throw new Exception(name);
        Console.WriteLine("OK: " + name);
        count++;
    }

    static void Reject(Action action, string name)
    {
        try { action(); }
        catch (ArgumentException) { Check(true, name); return; }
        throw new Exception(name);
    }

    static void Main()
    {
        var sber = new Sberbank();
        var gaz = new Gazprombank();
        var employee = new Researcher("Иван", 100000m, sber);
        var other = new Technician("Анна", 100000m, sber);
        var profile = new Profile(employee);
        Check(profile.GetInfo() == "Научный сотрудник", "base role");
        Check(employee.Transfer == 99000m, "Sberbank");
        employee.ChangeBank(gaz);
        Check(employee.Transfer == 98500m && other.Transfer == 99000m, "independent strategies");
        profile.SetQualifications(false, null, true, null, null, null);
        Check(profile.GetInfo().Contains("Учёная степень"), "degree without details");
        var date = new DateTime(2020, 3, 2);
        var certificates = new[]
        {
            new Certificate("Exam", date),
            new Certificate("IELTS", date.AddYears(1)),
            new Certificate("TOEFL", date.AddYears(2))
        };
        for (int i = 0; i < 2; i++)
            profile.SetQualifications(true, certificates, true, "Физика", "Оптика", 2021);
        var text = profile.GetInfo();
        Check(text.Split('\n').Length == 6 && text.Contains("Intermediate") && text.Contains("Exam")
            && text.Contains("02.03.2020") && text.Contains("Физика") && text.Contains("Оптика")
            && text.Contains("2021"), "all decorators, no duplicates");
        Check(text.Contains("IELTS, 02.03.2021") && text.Contains("TOEFL, 02.03.2022")
            && profile.Certificates.Count == 3, "many certificates for one employee");
        Check(ReferenceEquals(employee, profile.Employee) && profile.Employee.Transfer == 98500m, "identity and bank");
        profile.Employee.ChangeBank(sber);
        Check(employee.Transfer == 99000m && profile.GetInfo() == text, "change bank after decoration");
        Reject(() => new Certificate(" ", date), "certificate without name");
        Reject(() => new Certificate("Exam", DateTime.Today.AddDays(1)), "future certificate");
        Reject(() => profile.SetQualifications(false, null, true, null, null, DateTime.Today.Year + 1), "future year");
        Check(profile.GetInfo() == text && profile.Year == 2021, "invalid edit is atomic");
        profile.SetQualifications(true, profile.Certificates.Skip(1), true, "Физика", "Оптика", 2021);
        Check(profile.Certificates.Count == 2 && !profile.GetInfo().Contains("Exam"), "remove one certificate");
        profile.SetQualifications(true, null, false, null, null, null);
        Check(profile.GetInfo().EndsWith("Intermediate") && !profile.HasDegree, "remove degree only");
        profile.SetQualifications(false, certificates, false, null, null, null);
        Check(profile.GetInfo() == employee.GetInfo() && profile.Certificates.Count == 0, "remove all");
        Check(new English(new Degree(other)).GetInfo().Contains("Учёная степень"), "reverse order");
        Check(new Engineer("А", 0m, gaz).Transfer == 0, "zero salary");
        Check(sber.Fee(0.50m) == 0.01m, "round half kopeck");
        Reject(() => new Engineer(" ", 1m, gaz), "blank name");
        Reject(() => new Engineer("А", -1m, gaz), "negative salary");
        Console.WriteLine("PASS: " + count);
    }
}
