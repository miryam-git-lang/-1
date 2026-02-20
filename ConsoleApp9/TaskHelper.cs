static class TaskHelper
{
    static TimeSpan TimeToEnd(this MyTask task)
    { 

        return task.DeadLine - DateTime.Now;

    }
    static TimeSpan TimeToDoTask(this MyTask task)
    {
       
        return task.DeadLine - task.Created;

    }
}
