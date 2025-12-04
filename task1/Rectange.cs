namespace task1;

using System;

public class Rectangle
{
    public double Length{get;set;}
    public double Breadth{get;set;}

    public double Area =>Length * Breadth;
    public double Perimeter =>  2 * (Length + Breadth);


    public override string ToString()=>$"Length: {Length}, Breadth: {Breadth}, Area: {Area}, Perimeter: {Perimeter}";

}