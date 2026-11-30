using System.Collections.ObjectModel;

namespace Velocity.Models;

public enum StoryStatus
{
    Backlog,
    InProgress,
    Done,
}

public class UserStory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int StoryPoints { get; set; } = 3;
    public double Estimate { get; set; }

    private StoryStatus _status = StoryStatus.Backlog;
    public StoryStatus Status
    {
        get => _status;
        set
        {
            _status = value;
            // Completed date drives velocity and burndown calculations
            CompletedDate = value == StoryStatus.Done ? DateTime.Today : null;
        }
    }

    // null = story is in the product backlog
    public Guid? SprintId { get; set; }
    public DateTime? CompletedDate { get; set; }
}

public class Sprint
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(13);
}

public class Project
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public ObservableCollection<UserStory> Stories { get; set; } = new();
    public ObservableCollection<Sprint> Sprints { get; set; } = new();

    public int VelocityOf(Sprint sprint) =>
        Stories.Where(s => s.SprintId == sprint.Id && s.Status == StoryStatus.Done)
               .Sum(s => s.StoryPoints);
}

public class AppData
{
    public ObservableCollection<Project> Projects { get; set; } = new();
}
