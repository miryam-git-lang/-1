using System.Threading.Tasks;
using System.Xml.Linq;

class TaskService : ITaskService
{
    private static MyTask[] tasks = [];
    private static TaskAssignment[] assigments = [];
    private static User[] users = [];

    public void AddTask(MyTask task)
    {   
        Array.Resize(ref tasks, tasks.Length + 1);
        tasks[tasks.Length - 1] = task;
    }
    public void SearchByTitle(string title)
    {
       string foundTitle = null;

       for(int i = 0; i < tasks.Length; i++ )
       {
            if (tasks[i].Title != null && tasks[i].Title == title)
            {
                foundTitle = tasks[i].Title;
                break;
            }
            else

                throw new Exception("NotFoundException");
        }
       
    }

    public MyTask[] SearchByStatus(Status taskstatus)
    {
        MyTask[] foundStatus = [];
        try
        {
            foreach (var item in tasks)
            {
                if (item.TaskStatus == taskstatus)
                {
                    Array.Resize(ref foundStatus, foundStatus.Length + 1);
                    foundStatus[foundStatus.Length - 1] = item;

                }
                   
            }
        }

        catch
        {
            throw new ConflictException();
        }
        
        return foundStatus;
    }

    public void RemoveTask(int id)
    {
        int foundId = 0;
        int[] newIdArray = [];


        for (int i = 0; i < tasks.Length; i++)
        {
            if (tasks[i].Id != 0 && tasks[i].Id == id)
            {
                foundId = tasks[i].Id;

                if(tasks[i].Id != foundId)
                {
                    newIdArray[i] = tasks[i].Id;
                }
            }
            else

                throw new Exception("NotFoundException");
        }

    }

    public MyTask[] SearchByPriority(TaskPriority priority)
    {
        MyTask[] foundPriority = [];

        foreach (var item in tasks)
        {
            if (item.Priority == priority)
            {
                Array.Resize(ref foundPriority, foundPriority.Length + 1);
                foundPriority[foundPriority.Length - 1] = item;

            }
            else

                throw new Exception("NotFoundException");
        }
        return foundPriority;
    }

    public MyTask[] ChangePriority(int id)
    {
        MyTask[] foundPriority = [];

        foreach (var item in tasks)
        {
            if (item.Id == id)
            {
                Array.Resize(ref foundPriority, foundPriority.Length + 1);
                foundPriority[foundPriority.Length - 1] = item;

            }
            else

                throw new Exception("NotFoundException");
        }
        return foundPriority;
    }

    public TaskAssignment[] GetTasksofUser(int userId)
    {
        TaskAssignment[] foundedAssignments = [];
        foreach (var item in assigments)
        {
            if(item.UserId == userId)
            {
                Array.Resize(ref foundedAssignments, foundedAssignments.Length + 1);
                foundedAssignments[foundedAssignments.Length - 1] = item;
            }
        }

        return foundedAssignments;

    }

    public TaskAssignment[] GiveTaskToUser(int userId, int taskid)
    {
        TaskAssignment[] founded = [];
        foreach (var item in assigments)
        {
            if (item.UserId == userId || item.TaskId == taskid)
            {
                Array.Resize(ref founded, founded.Length + 1);
                founded[founded.Length - 1] = item;
            }

            else

                throw new Exception("NotFoundException");
        }

        return founded;
    }
}
