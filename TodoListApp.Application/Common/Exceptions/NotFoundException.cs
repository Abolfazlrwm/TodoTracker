using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.Application.Common.Exceptions
{
    /// <summary>
    /// این استثناء زمانی پرتاب می‌شود که یک موجودیت خاص پیدا نشود.
    /// </summary>
    public class NotFoundException : Exception
    {
        public NotFoundException(string name , object Key):base($"Entity\"{name}\"({Key}) was not found ")
        {


        }

    }
}
