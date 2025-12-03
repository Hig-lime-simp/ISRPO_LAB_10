using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISRPO_LAB_10
{
    public interface IUnit
    {
        string Name { get; }
        int Health { get; }
        void Attack(IUnit target);
    }

    public class Warrior : IUnit
    {
        public string Name { get; private set; }
        public int Health { get; private set; }
        public Warrior(string name)
        {
            Name = name;
            Health = 150;
        }
        public void Attack(IUnit target)
        {
            Console.WriteLine($"{Name} рубит мячем {target.Name}!");
        }
    }
    public class Mage : IUnit
    {
        public string Name { get; private set; }
        public int Health { get; private set; }

        public Mage(string name)
        {
            Name = name;
            Health = 50;
        }
        public void Attack(IUnit target)
        {
            Console.WriteLine($"{Name} кастует ФАЕРБОЛ в {target.Name}!");
        }
    }
    public class Archer : IUnit
    {
        public string Name { get; private set; }
        public int Health { get; private set; }

        public Archer(string name)
        {
            Name = name;
            Health = 75;
        }
        public void Attack(IUnit target)
        {
            Console.WriteLine($"{Name} попадает стрелой в {target.Name}!");
        }
    }
    public class Arena
    {
        private List<IUnit> _units = new();

        public void AddUnit(IUnit unit)
        {
            _units.Add(unit);
        }
        public void StartBattle()
        {
            Console.WriteLine("Битва началась!");
            foreach (var attacker in _units)
            {
                foreach (var defender in _units)
                {
                    if (attacker != defender)
                        attacker.Attack(defender);
                }
            }
        }
    }
}

