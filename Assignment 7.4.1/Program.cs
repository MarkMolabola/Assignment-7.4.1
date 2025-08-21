namespace Assignment_7._4._1
{
    public class ParkingSystem
    {
        int bigSpaces;
        int mediumSpaces;
        int smallSpaces;
        public ParkingSystem(int big, int medium, int small)
        {
            bigSpaces = big;
            mediumSpaces = medium;
            smallSpaces = small;
        }

        public bool AddCar(int carType)// carType: 1 = big, 2 = medium, 3 = small
        {
            if (carType == 1)
            {
                if (bigSpaces > 0)
                {
                    bigSpaces--;
                    return true;
                }
            }
            else if (carType == 2)
            {
                if (mediumSpaces > 0)
                {
                    mediumSpaces--;
                    return true;
                }
            }
            else if (carType == 3)
            {
                if (smallSpaces > 0)
                {
                    smallSpaces--;
                    return true;
                }
            }
            return false;
        }
    }

    /**
     * Your ParkingSystem object will be instantiated and called as such:
     * ParkingSystem obj = new ParkingSystem(big, medium, small);
     * bool param_1 = obj.AddCar(carType);
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            ParkingSystem obj = new ParkingSystem(1, 1, 0);
            bool testBig = obj.AddCar(1);
            bool testMedium = obj.AddCar(2);
            bool testSmall = obj.AddCar(3);
            Console.WriteLine($"Test Big: {testBig}"); // Expected: True
            Console.WriteLine($"Test Medium: {testMedium}"); // Expected: True
            Console.WriteLine($"Test Small: {testSmall}"); // Expected: False
        }
    }
}
