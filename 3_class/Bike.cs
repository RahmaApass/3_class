using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace _3_class
{
    internal class Bike
    {
        #region attributes
        private int? id;
        private string? model;
        private string? color;
        private double? price;
        #endregion
        #region properties
        public int? Id { get { return id; } set { id = value; } }
        public string? Model { get {return model; } set {model=value; } }
        public string? Color { get { return color; } set { color = value; } }
        #endregion
        #region method
        public override string? ToString()
        {
            return $"Id = {Id}\nModel = {Model}\nColor = {color}\nPrice ={price}";
        }
        #endregion
        #region constructor
        //Defualt Ctor
        //comile auto generate it if we dont create any ctor
        //if we create user define one the defualt one will not be created
        public Bike()
        {
        }

        #region overloading Ctor
        public Bike(double? price , int? id, string? model, string? color) :this(id,model,color) 
        {
            this.price = price;
            Console.WriteLine(" Ctor the most bigger one");
        }
        public Bike(int? id ,string? model,string?color)
        {
            this.id = id;
            this.model = model;
            this.color = color;
            Console.WriteLine(" Ctor == 1");
        }
        public Bike(int? id, string? model):this(id,model,"black")
        {
            Console.WriteLine(" Ctor == 2");
        }
        public Bike(int? id) : this(id, "123", "black")
        {
            Console.WriteLine(" Ctor == 3");
        }
        #endregion
        #endregion
    }
}
