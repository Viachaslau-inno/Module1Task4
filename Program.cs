using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module1Task4
{
    class Program
    {
        static async Task Main()
        {
            AsyncEnumerable enumerable = new AsyncEnumerable();

            await foreach (int item in enumerable.GetValues(10))
            {
                Console.WriteLine($"PLUGIN: a portion of data has been received [{item}]");
            }

            Console.ReadKey();
        }
    }
}
