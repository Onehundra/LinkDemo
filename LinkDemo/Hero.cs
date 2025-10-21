using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace LinkDemo
{
    public class Hero : Human
    {
        public int PowerLevel {  get; set; }
        public Hero(string name, int age, string city, int powerLevel) : base(name, age, city)
        {
            PowerLevel = powerLevel;
        }

        public override string RoleDescription()
        {
            return "Im a Hero";
        }
    }
}
