using System;

namespace Lab6
{
    public interface IBank
    {
        string Name { get; }
        decimal Fee(decimal salary);
    }

    public sealed class Sberbank : IBank
    {
        public string Name => "Сбербанк · 1 %";
        public decimal Fee(decimal salary) => Math.Round(salary * 0.01m, 2, MidpointRounding.AwayFromZero);
    }

    public sealed class Gazprombank : IBank
    {
        public string Name => "Газпромбанк · 1,5 %";
        public decimal Fee(decimal salary) => Math.Round(salary * 0.015m, 2, MidpointRounding.AwayFromZero);
    }
}
