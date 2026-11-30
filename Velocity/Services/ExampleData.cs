using Velocity.Models;

namespace Velocity.Services;

/// <summary>
/// Creates the demo project shown on first run, before any user data exists.
/// </summary>
public static class ExampleData
{
    public static AppData Create()
    {
        var sprint = new Sprint
        {
            Name = "Sprint 1",
            StartDate = DateTime.Today.AddDays(-14),
            EndDate = DateTime.Today.AddDays(-1),
        };

        UserStory Story(string title, string description, int points, double estimate,
            StoryStatus status, int? completedDaysAgo = null)
        {
            var story = new UserStory
            {
                Title = title,
                Description = description,
                StoryPoints = points,
                Estimate = estimate,
                SprintId = sprint.Id,
            };
            if (status == StoryStatus.Done)
            {
                story.Status = StoryStatus.Done;
                story.CompletedDate = DateTime.Today.AddDays(-completedDaysAgo ?? 0);
            }
            return story;
        }

        var project = new Project
        {
            Name = "Example",
            Description = "Sample project showing how Velocity works.",
            Sprints = { sprint },
            Stories =
            {
                Story("Set up project repository", "Init repo, CI pipeline, and README.", 2, 1, StoryStatus.Done, 13),
                Story("Design database schema", "ERD and migration scripts for core entities.", 5, 3, StoryStatus.Done, 10),
                Story("Implement login screen", "Email/password login with validation.", 8, 4, StoryStatus.Done, 7),
                Story("Build sprint board UI", "Grid with status editing and sprint assignment.", 5, 3, StoryStatus.Done, 3),
                Story("Generate burndown report", "Daily remaining-points chart for the sprint.", 3, 2, StoryStatus.InProgress),
            },
        };

        return new AppData { Projects = { project } };
    }
}
