using System;

namespace TaskMaster
{
    struct TaskPriority
    {
        public int Value;
    }

    class UserTask
    {
        public string taskName;
        public TaskPriority Priority;
    }

    class Program
    {
        static void Main(string[] args) 
        {
            TaskPriority taskPriority;
            taskPriority.Value = 4;

            UserTask userTask = new UserTask();

            userTask.taskName = "Task 1 Project";

            userTask.Priority = taskPriority;

            Console.WriteLine($"You have managed to finish: {userTask.taskName}");
        }
    }
}
