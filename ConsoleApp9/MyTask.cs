class MyTask
{
    private static int _id;
    public int Id { get; }

    public string Title { get; set; }

    public string Description { get; set; }

    public DateTime Created { get; set; }

    public DateTime DeadLine { get; set; }

    public Status TaskStatus { get; set; }

    public TaskPriority Priority { get; set; }

    public MyTask()
    {
        _id++;
        Id = _id++;
        Created = DateTime.Now;

    }
     
}
