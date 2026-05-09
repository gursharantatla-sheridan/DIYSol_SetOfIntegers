using System;
using System.Collections.Generic;
using System.Text;

namespace DIYSol_SetOfIntegers
{
    public class IntegerSet
    {
        // internal array to hold integers in the range 1-9
        private int[] _set;
        private static Random _random = new Random();

        // parameterless constructor initializes array with 9 random values 1-9
        public IntegerSet()
        {
            _set = new int[9];
            for (int i = 0; i < _set.Length; i++)
            {
                // fill array with random integers between 1 and 9 (inclusive)
                _set[i] = _random.Next(1, 10);
            }
        }

        // constructor to create a set from a specific array (used for union/intersection)
        private IntegerSet(int[] initialSet)
        {
            _set = initialSet;
        }

        // property to access the underlying array
        public int[] SetArray 
        { 
            get { return _set; } 
        }

        // method union creates a set containing all elements from both sets
        public static IntegerSet Union(IntegerSet setA, IntegerSet setB)
        {
            // use linq to combine sets and take only unique values
            int[] unionArray = setA.SetArray.Union(setB.SetArray).ToArray();
            return new IntegerSet(unionArray);
        }

        // method intersection creates a set containing only elements found in both sets
        public static IntegerSet Intersection(IntegerSet setA, IntegerSet setB)
        {
            // use linq to find common elements between the two sets
            int[] intersectionArray = setA.SetArray.Intersect(setB.SetArray).ToArray();
            return new IntegerSet(intersectionArray);
        }

        // method tostring returns a space-separated list of numbers
        public override string ToString()
        {
            return string.Join(" ", _set);
        }
    }
}
