using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication.ExtendedProtection;
using System.Text;
using System.Threading.Tasks;

namespace OOP_5_example
{
    public interface IParent
    {
        string Info();
        void Price();
    }

    public class Child1 : IParent
    {
        public double pole1;
        public double pole2;
        public double pole3;

        public Child1(double speed, double altitude)
        {
            pole1 = speed;
            pole2 = altitude;
        }

        public void Price()
        {
            pole3 = pole1 + 1000 + pole2 * 100;
        }

        public string Info()
        {
            return $"Пасажирський:  швидкість: {pole1} , висота: {pole2} , вартість: {pole3}";
        }
    }

    public class Child2 : IParent
    {
        public double pole1;
        public double pole2;
        public double pole3;

        public Child2 (double speed, double altitude)
        {
            pole1 = speed;
            pole2 = altitude;
        }

        public void Price()
        {
            pole3 = pole1 * 3000 + pole2 * 200;
        }

        public string Info()
        {
            return $"Винищувач: швидкість: {pole1} , висота: {pole2} , вартість: {pole3} ";
        }
    }

    public class Child3 : IParent
    {
        public double pole1;
        public double pole2;
        public double pole3;
        public int pole4;

        public Child3(double speed, double altitude, int bombs)
        {
            pole1 = speed;
            pole2 = altitude;
            pole4 = bombs;
        }

        public void Price()
        {
            pole3 = pole1 * 1500 + pole2 * 150 + pole4 * 50;
        }

        public string Info()
        {
            return $"Бомбардувальник: швидкість: {pole1} , висота: {pole2} , кількість бомб: {pole4} шт., вартість: {pole3} ";
        }
    }
}
