using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatternPractice
{
    public class CommandInvoker
    {
        public async Task RunCommandAsync(ICommand command)
        {
            await command.ExecuteAsync();
        }
    }
}
