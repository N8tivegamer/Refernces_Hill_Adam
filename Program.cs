namespace Refernces_Hill_Adam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Instantiate a new Sedan with an initial speed of 0
            Sedan myfirstSedan = new Sedan(0);
              IAutomobile myAutomobile = myfirstSedan;

            // Instantiate a second, separate Sedan object
            Sedan myOtherSedan = new Sedan(0);

            // Increment the speed of the first sedan
            myfirstSedan.IncreaseSpeed();
            Console.WriteLine(myfirstSedan.Speed);
           Console.WriteLine(myAutomobile.Speed);
            Console.WriteLine(myfirstSedan.Equals(myAutomobile));

            // Increment the speed of the first sedan
            myOtherSedan.IncreaseSpeed();
            Console.WriteLine(myfirstSedan);
            Console.WriteLine(myOtherSedan.Speed);
            Console.Write(myfirstSedan.Equals(myAutomobile));

            // Instantiate a Truck object with 50 speed, 500 weight, and a specific license plate
            // Based on the constructor logic, this truck will be assigned 12 wheels
            Truck myTruck = new Truck(50, 500, "MyTruck");

            // Calls stringify methid and describes automobiles.
            myfirstSedan.Stringify();
            myAutomobile.Stringify();
            myOtherSedan.Stringify();
            myTruck.Stringify();
        }   

    }
}
