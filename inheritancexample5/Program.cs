

Dog dog1 = new Dog();
dog1.Bark();
dog1.Eat();
Cat cat1 = new Cat();
cat1.Meow();

Android and1 = new Android();
and1.name = "Samsung Galaxy S23 Ultra";
and1.Makecall();
and1.Specs();
Console.WriteLine($"{and1.name}");
IOS ios1 = new IOS();
ios1.name = "Iphone 15 Pro Max";
Console.WriteLine($"{ios1.name}");
ios1.Makecall();
ios1.Specs();









class Phone
{
    public string name;
    public void Makecall()
    {
        Console.WriteLine("Make Calls... ");
    }
}

// can we have a class of android an IOS

class Smartphone : Phone
{

    public string Buttontype = " Software ";
    protected string Operatingsystem;
    public Smartphone()
    {

    }

    public Smartphone(String OS)
    {
        Operatingsystem = OS;

    }
    public void Specs()
    {
        Console.WriteLine($" This is a smartphone running {Operatingsystem} operating sysatem.");
    }
}

class Android : Smartphone
{
    public Android() : base("Android")
    {

    }
}
class IOS : Smartphone
{
    public IOS() : base("IOS")
    { }
}

    

