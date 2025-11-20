using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module1Task4
{
    class AsyncEnumerable
    {
        public async IAsyncEnumerable<int> GetValues(int size)
        {
            for (int i = 0; i < size; i++)
            {
                await Task.Delay(1500);
                yield return i;
            }
        }
    }
}
