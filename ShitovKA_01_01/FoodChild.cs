using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShitovKA_01_01
{
    public class FoodChild : Food
    {
        //Дополнительное поле Р
        public int fat;
        public int Fat {
            get => fat;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Жиров не может быть меньше 0!");
                }
                fat = value;
            } 
        }

        //Конструктор класса
        public FoodChild(string name, int protein, int carbs, int fat) : base (name, protein, carbs)
        {
            Fat = fat;
        }

        //Функция качаства, которая перекрывает функцию базового класса
        public override double Quality()
        {
            double q = base.Quality();
            if (Fat <= 20)
            {
                return q * 1.2 + Fat * 9;
            }
            else return q * 1.5 + Fat * 10;
        }

        public override string Info()
        {
            return $"Продукт - {Name}\nКол-во белка - {Protein}\nКол-во углеводов - {Carbs}\nКол-во жиров - {Fat}\nКачество - {Quality()}";
        }
    }
}
