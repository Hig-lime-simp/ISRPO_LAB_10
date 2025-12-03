using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISRPO_LAB_10
{
    public interface IPrintable
    {
        void PrintInfo();
    }
    class Book : IPrintable
    {
        public void PrintInfo()
        {
            Console.WriteLine("Книга хуршит");
        }
    }
    class Magazne : IPrintable
    {
        public void PrintInfo()
        {
            Console.WriteLine("Вы перевернули страницу Журнала");
        }
    }
    class Manager
    {
        private List<IPrintable> _units = new();
        public void AddUnit(IPrintable unit)
        {
            _units.Add(unit);
        }
        public void Priint()
        {
            foreach (var i in _units)
            {
                i.PrintInfo();
            }
        }
    }

}