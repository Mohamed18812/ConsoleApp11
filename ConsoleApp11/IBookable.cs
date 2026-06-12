using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp11
{
    public interface IBookable
    {
        bool Book();
        bool Cancel();
    }
}
