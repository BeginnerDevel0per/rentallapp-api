using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Core.Securities
{
    public interface IDataHash
    {
        string HashGenerate(string Input);

        string RandomHashGenerate();
    }
}
