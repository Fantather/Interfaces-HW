using Interfaces_HW.Task_1;
using Interfaces_HW.Task_2;
using Interfaces_HW.Task_3;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Не помню, что за класс Array, так что я новый написал
namespace Interfaces_HW
{
    internal class MyArray : ICalc, IOutput2, ICalc2 , IEnumerable<int>
    {
        private List<int> _list;

        public MyArray() => _list = new List<int>();


        // Add
        public void Add(int value) => _list.Add(value);


        // GetEnumerator
        public IEnumerator<int> GetEnumerator() => _list.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        // ICalc
        public int Less(int valueToCompare)
        {
            int result = 0;
            foreach (int value in _list)
                if (value < valueToCompare)
                    result++;

            return result;
        }
        public int Greater(int valueToCompare)
        {
            int result = 0;
            foreach (int value in _list)
                if (value > valueToCompare)
                    result++;

            return result;
        }


        // IOutput2
        public void ShowEven()
        {
            foreach (int value in _list)
                if (value % 2 == 0)
                    Console.Write($"{value} ");
        }

        public void ShowOdd()
        {
            foreach (int value in _list)
                if (value % 2 != 0)
                    Console.Write($"{value} ");
        }


        // ICalc2
        public int CountDistinct()
        {
            HashSet<int> unique_result = new HashSet<int>();
            foreach (int value in _list)
                unique_result.Add(value);

            return unique_result.Count;
        }

        public int EqualToValue(int valueToCompare)
        {
            int result = 0;
            foreach(int value in _list)
                if (value == valueToCompare)
                    result++;
            return result;
        }

        // ToString
        public override string ToString()
        {
            StringBuilder result = new StringBuilder();
            foreach (var item in _list)
                result.Append($"{item} ");

            return result.ToString().TrimEnd();
        }
    }
}
