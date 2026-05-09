namespace DIYSol_SetOfIntegers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // instantiate two random sets
            IntegerSet setA = new IntegerSet();
            IntegerSet setB = new IntegerSet();

            // display the initial random sets
            Console.WriteLine("set-a: " + setA.ToString());
            Console.WriteLine("set-b: " + setB.ToString());

            // perform union (all unique elements from both) 
            IntegerSet unionSet = IntegerSet.Union(setA, setB);
            Console.WriteLine("\nunion (a or b): " + unionSet.ToString());

            // perform intersection (elements present in both) 
            IntegerSet intersectionSet = IntegerSet.Intersection(setA, setB);
            Console.WriteLine("intersection (a and b): " + intersectionSet.ToString());
        }
    }
}
