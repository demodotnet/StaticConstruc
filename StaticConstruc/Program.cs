using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaticConstruc
{
    /*
     * Static Constructor:
     * while defining a constructor if we have used static keyword which is called as
     * Static Constructor.
     * Static constructor purpose is to initalze static varibales.
     * 
     * when the memory will be allocated for static varibales?
     * when the class is loading memory will be allocated for static varibales.
     * when ever class is unloaded memory will be deallocated .
     * 
     * when the class is loading first memory will be allocated for static varibales then 
     * static constructor will execute.
     * 
     * If a class is having one static constructor and one instance constructor,
     * first control will execute  static constructor then will execute
     * instance constructor because class will load first then object will
     * be created.
     * static constructor cannot contain paramters which is by default
     * parameterless constructor.
     * A class can contain maximum one static constructor.
     * While defininf a static constructor we should not use 
     * access modifier.
     * with in the static constructor we can initialize only
     * static varibales we cannot initalize instance varibales
     * because static constructor will execute before creating the object.
     * 
     */
    class Employee
    {
        int eid;
        string ename;
        double esal;
        static string companyname;
        static long companymobile;
        static Employee()
        {
            companyname = "TCS";
            companymobile = 123456789;
        }
        internal Employee(int Eid,string Ename, double Esal)
        {
            eid = Eid;
            ename = Ename;
            esal = Esal;
        }
        internal void DisplayEmployee()
        {
            Console.WriteLine("Employee id is "+eid); 
            Console.WriteLine("Employee name is "+ename);
            Console.WriteLine("Employee sal is "+esal);
        }
        internal static void EmployeeCompany()
        {
            Console.WriteLine("Company name is "+companyname);
            Console.WriteLine("Company mobile is "+companymobile);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee e = new Employee(101, "Rajesh", 20000);
            e.DisplayEmployee();
            Employee emp = new Employee(102, "Ganesh", 22000);
            emp.DisplayEmployee();
            Employee.EmployeeCompany();
            
        }
    }
}
