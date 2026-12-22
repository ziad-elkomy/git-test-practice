using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rynix_Compiler
{
    public class Pass1_scopeAnalyzer
    {
        private SymbolTable SymbolTable;

        public Pass1_scopeAnalyzer(SymbolTable table)
        {
            SymbolTable = table;
        }

        public void analyze(Node root) { 
        

        }

    }
}
