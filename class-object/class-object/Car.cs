using System;
using System.Collections.Generic;
using System.Text;

namespace class_object
{
    internal class Car
    {
        private String _model;
        private String _brand;
        // Constructor
        public Car(String model, String brand)
        {
            _model = model;
            _brand = brand;
            Console.WriteLine("Car object created: " + _brand + " " + _model);
        }
    }
}
