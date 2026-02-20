internal interface ITaskService
{
    public void AddTask(MyTask task);
    public void SearchByTitle(string title);
    public MyTask[] SearchByStatus(Status taskstatus);
    public void RemoveTask(int id);
    public MyTask[] SearchByPriority(TaskPriority priority);
    public MyTask[] ChangePriority(int id);
    public TaskAssignment[] GetTasksofUser(int userId);
    public TaskAssignment[] GiveTaskToUser(int userId, int taskid);

}
