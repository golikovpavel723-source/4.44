//using System;

//class Employee
//{
//    private string name;
//    private double salary;
//    public string Name
//    {
//        get { return name; }
//        set { name = value; }
//    }
//    public double Salary
//    {
//        get { return salary; }
//        set { salary = value >= 0 ? value : 0; }
//    }
//    public Employee(string name, double salary)
//    {
//        Name = name;
//        Salary = salary;
//    }
//    public static Employee operator +(Employee emp, double amount)
//    {
//        return new Employee(emp.Name, emp.Salary + amount);
//    }
//    public static Employee operator -(Employee emp, double amount)
//    {
//        return new Employee(emp.Name, emp.Salary - amount);
//    }
//    public static bool operator ==(Employee e1, Employee e2)
//    {
//        if (ReferenceEquals(e1, e2)) return true;
//        if (e1 is null || e2 is null) return false;
//        return e1.Salary == e2.Salary;
//    }
//    public static bool operator !=(Employee e1, Employee e2)
//    {
//        return !(e1 == e2);
//    }
//    public static bool operator <(Employee e1, Employee e2)
//    {
//        return e1.Salary < e2.Salary;
//    }
//    public static bool operator >(Employee e1, Employee e2)
//    {
//        return e1.Salary > e2.Salary;
//    }
//    public override bool Equals(object obj)
//    {
//        if (obj is Employee other)
//            return this.Salary == other.Salary;
//        return false;
//    }
//    public override int GetHashCode()
//    {
//        return Salary.GetHashCode();
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        Employee e1 = new Employee("Иван", 15000);
//        Employee e2 = new Employee("Мария", 20000);

//        e1 = e1 + 5000;
//        e2 = e2 - 2000;

//        Console.WriteLine($"{e1.Name}: {e1.Salary}");
//        Console.WriteLine($"{e2.Name}: {e2.Salary}");

//        Console.WriteLine($"e1 == e2: {e1 == e2}");
//        Console.WriteLine($"e1 != e2: {e1 != e2}");
//        Console.WriteLine($"e1 > e2: {e1 > e2}");
//        Console.WriteLine($"e1 < e2: {e1 < e2}");
//        Console.WriteLine($"Equals: {e1.Equals(e2)}");
//    }
//}