using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TOmanage
{
    internal class ToDoStorage
    {
        public int NextId { get; set; } = 1;

        public List<TodoItem> Todos { get; set; } = new();

    }
}
