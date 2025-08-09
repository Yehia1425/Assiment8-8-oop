using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assiment8_8.InterFace01
{
    internal class Circle:ICircle
    {
        public double Radius { get; set; }
        public double Area { get => Radius*Radius; set => throw new NotImplementedException(); }
        public Circle(double radius)
        {
            Radius = radius;
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Circle: Radius = {Radius}, Area = {Area}");
        }
    }
}
