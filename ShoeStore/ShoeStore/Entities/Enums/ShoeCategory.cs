using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeStore.Entities.Enums
{
    [Flags]
    public enum ShoeCategory
    {
        None = 0,
        Male = 1,
        Female = 2,
        Kids = 4,
        Sport = 8,
        Casual = 16,
        Winter = 32
    }
}
