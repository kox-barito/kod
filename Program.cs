using System.ComponentModel.Design;
using System.Transactions;

namespace ConsoleApp3
{
    public class Person
    {
        string name;
        string surname;
        int age;
        bool male;

        public Person(string name, string surname, int age, bool male)
        {
            this.name = name;
            this.surname = surname;
            this.age = age;
            this.male=male;
        }
        public void PrzedstawSie()
        {
            Console.WriteLine("imie i nazwisko: " + name + " " + surname);
            Console.WriteLine("wiek: " + age);
            if (male == true)
            {
                Console.WriteLine("plec: mezszczyzna");

            }
            else
            {
                Console.WriteLine("plec: kobieta");
            }
        }
        public void ZmienWiek(int NewAge) { 
          this.age =NewAge;
        }
        public string getName() {
            return name;
        }
        public void setName(string name) {  this.name = name; }
        public string getSurname()
        {
            return surname;
        }
        public void setSurname (string surname) {  this.surname=surname; }
        public int getAge()
        {
            return age;
        }
        public void setAge(int age) { this.age = age; }

    }
    public class Employee
    {
        string position;
        double salary;
        int ID;
        bool WorkStatus;


        public Employee(string position, int salary, int ID, bool WorkStatus)
        {
 

            this.position = position;
            this.salary = salary;
            this.ID = ID;
            this.WorkStatus = WorkStatus;
        }

        public void zacznij()
        {
            WorkStatus = true;
            Console.WriteLine("zaczal prace") ;
        }
        public void stop()
        {
            WorkStatus = false;
            Console.WriteLine("skonczyl");
        }

        public void wziekszWynagrodzenie(double amount)
        {
            salary += amount;
            Console.WriteLine("wynagrodzenie teraz wychodzi: "+salary) ;
        }
    }
    class Manager
    {
        int numberOfSubordinates;
        string Department;

        public Manager(int numberOfSubordinates, string department)
        {
            this.numberOfSubordinates = numberOfSubordinates;
            this.Department = department;
        }
        public void noweZadanie(string zadanie)
        {
            Console.WriteLine("zostalo przydzielone nowe zadanie: "+zadanie);
        }
        public void zmienDzial(string NewDepartment)
        {
            this.Department= NewDepartment;
            Console.WriteLine("dzial zostal zmieniony na "+NewDepartment);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Person osoba = new Person("oskar","pawlak",18,true);
            osoba.ZmienWiek(23);
            osoba.PrzedstawSie();
             Console.WriteLine("------------------------");
            Employee pracus = new Employee("technik informatyk", 2000,1,false);
            pracus.zacznij();
            pracus.stop();
            pracus.wziekszWynagrodzenie(500);
             Console.WriteLine("------------------------");
            Manager menedzer = new Manager(25, "IT");
            menedzer.noweZadanie("podlacz wszystkie komputery");
            menedzer.zmienDzial("AI");
        }
    }
}