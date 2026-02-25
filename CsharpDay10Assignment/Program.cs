using System;
using System.Collections.Generic;
///////////////////////////////////////////////////////////////////////////////
//Please uncomment all the regions related to each problem to avoid any error//
///////////////////////////////////////////////////////////////////////////////
namespace CsharpDay10Assignment
{
    #region Common Classes Used in Multiple Problems

    //public class Employee : ICloneable
    //{
    //    public string Name { get; set; }
    //    public decimal Salary { get; set; }

    //    public object Clone()
    //    {
    //        return new Employee
    //        {
    //            Name = this.Name,
    //            Salary = this.Salary
    //        };
    //    }
    //}

    //public class Manager : Employee, IComparable<Manager>
    //{
    //    public int CompareTo(Manager other)
    //    {
    //        return this.Salary.CompareTo(other.Salary);
    //    }
    //}

    //public class SortingAlgorithm<T> where T : ICloneable
    //{
    //    public static void Sort(T[] array, Func<T, T, bool> compare)
    //    {
    //        for (int i = 0; i < array.Length - 1; i++)
    //        {
    //            for (int j = 0; j < array.Length - i - 1; j++)
    //            {
    //                if (compare(array[j], array[j + 1]))
    //                {
    //                    Swap(ref array[j], ref array[j + 1]);
    //                }
    //            }
    //        }
    //    }

    //    public static void Swap<TType>(ref TType a, ref TType b)
    //    {
    //        TType temp = a;
    //        a = b;
    //        b = temp;
    //    }
    //}

    //public class SortingTwo<T>
    //{
    //    public static void Sort(T[] array, Comparison<T> comparison)
    //    {
    //        Array.Sort(array, comparison);
    //    }
    //}

    #endregion

    class Program
    {
        static void Main(string[] args)
        {

            #region Problem 1 - Sort Employees by Salary Ascending

            //Employee[] employees =
            //{
            //    new Employee { Name="Ali", Salary=5000 },
            //    new Employee { Name="Omar", Salary=3000 },
            //    new Employee { Name="Mona", Salary=7000 }
            //};

            //SortingAlgorithm<Employee>.Sort(
            //    employees,
            //    (e1, e2) => e1.Salary > e2.Salary
            //);

            #endregion


            #region Problem 2 - Sort Integers Descending Using Lambda

            //int[] numbers = { 1, 5, 3, 2 };

            //SortingTwo<int>.Sort(
            //    numbers,
            //    (a, b) => b.CompareTo(a)
            //);

            #endregion


            #region Problem 3 - Sort Strings by Length Ascending

            //string[] words = { "Ahmed", "Ali", "Mohamed" };

            //SortingTwo<string>.Sort(
            //    words,
            //    (a, b) => a.Length.CompareTo(b.Length)
            //);

            #endregion


            #region Problem 4 - Manager Class with IComparable

            //Manager[] managers =
            //{
            //    new Manager { Name="A", Salary=9000 },
            //    new Manager { Name="B", Salary=6000 }
            //};

            //Array.Sort(managers);

            #endregion


            #region Problem 5 - Func<T,T,bool> Compare Employees by Name Length

            //SortingAlgorithm<Employee>.Sort(
            //    employees,
            //    (e1, e2) => e1.Name.Length > e2.Name.Length
            //);

            #endregion


            #region Problem 6 - Anonymous Function vs Lambda Sorting

            //// Anonymous function
            //Array.Sort(numbers, delegate (int a, int b)
            //{
            //    return a.CompareTo(b);
            //});

            //// Lambda expression
            //Array.Sort(numbers, (a, b) => a.CompareTo(b));

            #endregion


            #region Problem 7 - Generic Swap Method Demonstration

            //int x = 10;
            //int y = 20;

            //SortingAlgorithm<int>.Swap(ref x, ref y);

            #endregion


            #region Problem 8 - Multi-Criteria Sort (Salary then Name)

            //SortingTwo<Employee>.Sort(
            //    employees,
            //    (e1, e2) =>
            //    {
            //        int salaryCompare = e1.Salary.CompareTo(e2.Salary);

            //        if (salaryCompare == 0)
            //            return e1.Name.CompareTo(e2.Name);

            //        return salaryCompare;
            //    });

            #endregion


            #region Problem 9 - default(T) Demonstration

            //int defaultInt = GetDefault<int>();
            //Employee defaultEmployee = GetDefault<Employee>();

            #endregion


            #region Problem 10 - Clone Employee Array Before Sorting

            //Employee[] clonedEmployees = new Employee[employees.Length];

            //for (int i = 0; i < employees.Length; i++)
            //{
            //    clonedEmployees[i] = (Employee)employees[i].Clone();
            //}

            //SortingAlgorithm<Employee>.Sort(
            //    clonedEmployees,
            //    (e1, e2) => e1.Salary > e2.Salary
            //);

            #endregion


            #region Problem 11 - String Transformation Delegate

            //Func<string, string> transform = s => s.ToUpper();

            //List<string> list = new List<string> { "a", "b" };

            //List<string> transformed =
            //    list.ConvertAll(new Converter<string, string>(transform));

            #endregion


            #region Problem 12 - Math Operation Delegate (Two Integers)

            //Func<int, int, int> operation = (a, b) => a + b;

            //int result = operation(5, 3);

            #endregion


            #region Problem 13 - Generic Delegate Transform List<T,R>

            //List<int> intList = new List<int> { 1, 2, 3 };

            //List<string> stringList =
            //    Transform(intList, x => x.ToString());

            #endregion


            #region Problem 14 - Func<int,int> Square

            //Func<int, int> square = x => x * x;

            //List<int> squared =
            //    Transform(intList, square);

            #endregion


            #region Problem 15 - Action<string> Example

            //Action<string> print = s => Console.WriteLine(s);

            //list.ForEach(print);

            #endregion


            #region Problem 16 - Predicate<int> Even Numbers

            //Predicate<int> isEven = x => x % 2 == 0;

            //List<int> numbersList = new List<int> { 1, 2, 3, 4 };

            //List<int> evenNumbers =
            //    numbersList.FindAll(isEven);

            #endregion


            #region Problem 17 - Anonymous Function Filter Strings

            //List<string> filtered =
            //    list.FindAll(delegate (string s)
            //    {
            //        return s.StartsWith("a");
            //    });

            #endregion


            #region Problem 18 - Anonymous Math Operation

            //Func<int, int, int> multiply =
            //    delegate (int a, int b)
            //    {
            //        return a * b;
            //    };

            //int mulResult = multiply(4, 3);

            #endregion


            #region Problem 19 - Lambda Filter Strings

            //List<string> filteredLambda =
            //    list.FindAll(s => s.Length > 3 || s.Contains("e"));

            #endregion


            #region Problem 20 - Lambda Double Mathematical Operations

            //Func<double, double, double> divide =
            //    (a, b) => a / b;

            //Func<double, double, double> power =
            //    (a, b) => Math.Pow(a, b);

            //double divResult = divide(10, 2);
            //double powResult = power(2, 3);

            #endregion

        }


        #region Used in Problem 9
        //static T GetDefault<T>()
        //{
        //    return default(T);
        //} 
        #endregion


        #region Used in Problem 13 & 14
        //static List<R> Transform<T, R>(List<T> input, Func<T, R> transformer)
        //{
        //    List<R> output = new List<R>();

        //    foreach (var item in input)
        //    {
        //        output.Add(transformer(item));
        //    }

        //    return output;
        //} 
        #endregion
    }
}