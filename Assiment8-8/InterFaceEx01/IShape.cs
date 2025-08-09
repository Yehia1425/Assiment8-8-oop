using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assiment8_8.InterFace01
{
    internal interface IShape
    {
        public double Area { get; set; }

        public void DisplayShapeInfo()
        {
          Console.WriteLine("This is a shape.");
        }

    }
}
