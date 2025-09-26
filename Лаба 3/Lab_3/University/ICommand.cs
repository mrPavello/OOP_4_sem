using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University
{
    internal interface ICommand
    {
        void Execute();
        void Undo();
        void Redo();
        string Description { get; }
    }
}
