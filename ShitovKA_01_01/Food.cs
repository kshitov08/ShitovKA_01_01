using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShitovKA_01_01
{
    public class Food
    {
        public string name = "";
        public int protein;
        public int carbs;

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Название продукта не может быть пустым!"); 
                }
                name = value;
            }
        }
        public int Protein
        {
            get => protein;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Белков не может быть меньше 0!");
                }
                protein = value;
            }
        }

        public int Carbs
        {
            get => carbs;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Углеводов не может быть меньше 0!");
                }
                carbs = value;
            }
        }
        //Конструктор класа
        public Food (string name, int protein, int carbs)
        {
            Name = name;
            Protein = protein;
            Carbs = carbs;
        }

        //Функция качества объекта
        public virtual double Quality()
        {
            return Carbs * 8 + Protein * 5;
        }

        //Вывод информации об объекте
        public virtual string Info()
        {
            return $"Продукт - {Name}\nКол-во белка - {Protein}\nКол-во углеводов - {Carbs}\nКачество - {Quality()}";
        }
    }
}
