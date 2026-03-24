class Robot
{
   public string Name; //accessible from everywhere
    protected int Energy = 100; //accessible within this class and its derived/children class //family secret
    private string SecretCode = "RX-42"; //accessible only within this class //personal secret

    public static int TotalRobot = 0; //total number of children from this parent
    public Robot(string name)
    {
        Name = name;
        TotalRobot++;

    }
    public void ShowInfo()
    {
        Console.WriteLine($"{Name} | Energy: {Energy} | TotalRobots: {TotalRobot}");
    }
    private void ShowSecret()
    {
        Console.WriteLine($"SecretCode: {SecretCode}");
    }
}

class CleaningRobot : Robot
{
    public CleaningRobot(string name): base(name) { }
    public void CleanRoom()
    {
        Energy -= 10;
        Console.WriteLine($"{Name} cleaned the room.");
    }
}
class HelperRobot : Robot
{
    public HelperRobot(string name) : base(name) { }
    
    public void Boost()
    {
        Energy += 10;
        Console.WriteLine($"{Name} boosted energy.");
    }
}
class Program
{
    static void Main()
    {
        CleaningRobot r1 = new CleaningRobot("Milo");
        Console.WriteLine(r1.Name);
        Console.WriteLine(Robot.TotalRobot);
        r1.ShowInfo();
        r1.CleanRoom();
        r1.ShowInfo();
 

        HelperRobot r2 = new HelperRobot("Zara");
        Console.WriteLine(r2.Name);
        Console.WriteLine(Robot.TotalRobot);
        r2.ShowInfo();
        r2.Boost();
        r2.ShowInfo();
    }
}
