Console.WriteLine("Method Overriding");


Employee employee = new Manager(); // parent reference but object of child class 
employee.Display(); //calls child class method 

Employee employee1 = new Employee();    
employee1.Display(); // calls parent class method 

Manager manager = new Manager();
manager.Display(); // calls  child class method



//can override properities and method 
// virtual - parent class - gives permission to override the method
// override - used to override the parent class virtual method 
// this is not compulsary to override
// you can override the abstract or virtual method 
//you can not change the method visibility 
//Runtime / dynamic - and call method based on the actual object

public class Employee
{
    public virtual void Display()
    {
        Console.WriteLine("Employee information");

    }

}
public class Manager : Employee
{
    public override void Display()
    {
        Console.WriteLine("Manager information");

    }

}
 

