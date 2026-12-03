using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TOmanage
{
    internal class TodoService
    {

        //private readonly List<TodoItem> todos = new List<TodoItem>();
        // private int nextId = 1;

        private readonly ToDoStorage storage;
        private readonly FileStorage fileStorage;
        
        public TodoService(FileStorage file)
        {
            fileStorage = file;
            this.storage = fileStorage.Load();
        }


        public IReadOnlyList<TodoItem> GetAll()
        {
            return storage.Todos;
        }

        public void Add(string title, string description, DateTime dueDate)
        {
            TodoItem todoItem = new TodoItem(storage.NextId, title, description, dueDate);
            storage.Todos.Add(todoItem);
            storage.NextId++;

            fileStorage.Save(storage);
        }

        public TodoItem FindById(int id)
        {
            foreach (TodoItem todo in storage.Todos)
            {
                if (todo.Id == id)
                {
                    return todo;
                }
            }

            return null;
        }

        public void Complete(int id)
        {
            TodoItem completeTask = FindById(id);

            if (completeTask == null)
                throw new ArgumentException("Няма задача с такова ID");

            completeTask.Completed();

            fileStorage.Save(storage);
        }

        public void Delete(int id)
        {
            TodoItem deleteTask = FindById(id);

            if (deleteTask == null)
                throw new ArgumentException("Няма задача с такова ID");

            storage.Todos.Remove(deleteTask);
            fileStorage.Save(storage);

        }


    }
}
