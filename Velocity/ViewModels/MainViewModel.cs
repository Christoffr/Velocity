using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using Velocity.Models;
using Velocity.Services;
using Velocity.Views;

namespace Velocity.ViewModels;

public class MainViewModel : ObservableObject
{
    private readonly AppData _data;
    private ListCollectionView? _backlogView;
    private ListCollectionView? _sprintView;

    public MainViewModel(AppData data)
    {
        _data = data;
        SelectedProject = Projects.FirstOrDefault();

        AddProjectCommand = new RelayCommand(_ => AddProject());
        DeleteProjectCommand = new RelayCommand(_ => DeleteProject(), _ => SelectedProject != null);
        AddStoryCommand = new RelayCommand(_ => AddStory(), _ => SelectedProject != null);
        EditStoryCommand = new RelayCommand(_ => EditStory(SelectedBacklogStory), _ => SelectedBacklogStory != null);
        DeleteStoryCommand = new RelayCommand(_ => DeleteStory(SelectedBacklogStory), _ => SelectedBacklogStory != null);
        AddSprintCommand = new RelayCommand(_ => AddSprint(), _ => SelectedProject != null);
        DeleteSprintCommand = new RelayCommand(_ => DeleteSprint(SelectedSprint), _ => SelectedSprint != null);
        AddSprintStoryCommand = new RelayCommand(_ => AddStoryToSprint(SelectedSprint), _ => SelectedSprint != null);
        EditSprintStoryCommand = new RelayCommand(_ => EditStory(SelectedSprintStory), _ => SelectedSprintStory != null);
        RemoveFromSprintCommand = new RelayCommand(_ => RemoveFromSprint(SelectedSprintStory), _ => SelectedSprintStory != null);
        MoveToSprintCommand = new RelayCommand(_ => MoveToSprint(SelectedBacklogItem), _ => SelectedBacklogItem != null && SelectedSprint != null);
    }

    private static Window? Owner => System.Windows.Application.Current?.MainWindow;

    public ObservableCollection<Project> Projects => _data.Projects;

    private Project? _selectedProject;
    public Project? SelectedProject
    {
        get => _selectedProject;
        set
        {
            if (!SetProperty(ref _selectedProject, value)) return;
            RebuildStoryViews();
            SelectedSprint = value?.Sprints.FirstOrDefault();
        }
    }

    public ICollectionView? BacklogStories => _backlogView;

    private UserStory? _selectedBacklogStory;
    public UserStory? SelectedBacklogStory
    {
        get => _selectedBacklogStory;
        set => SetProperty(ref _selectedBacklogStory, value);
    }

    // Selection in the "move from backlog" combo on the Sprints tab
    private UserStory? _selectedBacklogItem;
    public UserStory? SelectedBacklogItem
    {
        get => _selectedBacklogItem;
        set => SetProperty(ref _selectedBacklogItem, value);
    }

    private Sprint? _selectedSprint;
    public Sprint? SelectedSprint
    {
        get => _selectedSprint;
        set
        {
            if (!SetProperty(ref _selectedSprint, value)) return;
            if (_sprintView != null)
            {
                var id = value?.Id;
                _sprintView.Filter = o => o is UserStory s && s.SprintId == id;
                _sprintView.Refresh();
            }
        }
    }

    public ICollectionView? SprintStories => _sprintView;

    private UserStory? _selectedSprintStory;
    public UserStory? SelectedSprintStory
    {
        get => _selectedSprintStory;
        set => SetProperty(ref _selectedSprintStory, value);
    }

    public ICommand AddProjectCommand { get; }
    public ICommand DeleteProjectCommand { get; }
    public ICommand AddStoryCommand { get; }
    public ICommand EditStoryCommand { get; }
    public ICommand DeleteStoryCommand { get; }
    public ICommand AddSprintCommand { get; }
    public ICommand DeleteSprintCommand { get; }
    public ICommand AddSprintStoryCommand { get; }
    public ICommand EditSprintStoryCommand { get; }
    public ICommand RemoveFromSprintCommand { get; }
    public ICommand MoveToSprintCommand { get; }

    private void RebuildStoryViews()
    {
        var stories = SelectedProject?.Stories;
        if (stories == null)
        {
            _backlogView = null;
            _sprintView = null;
        }
        else
        {
            _backlogView = new ListCollectionView(stories)
            {
                Filter = o => o is UserStory s && s.SprintId is null,
            };
            _sprintView = new ListCollectionView(stories)
            {
                Filter = o => o is UserStory s && s.SprintId == SelectedSprint?.Id,
            };
        }
        OnPropertyChanged(nameof(BacklogStories));
        OnPropertyChanged(nameof(SprintStories));
    }

    private void RefreshStoryViews()
    {
        _backlogView?.Refresh();
        _sprintView?.Refresh();
    }

    private void AddProject()
    {
        var name = InputDialog.Show(Owner, "New project", "Project name:");
        if (string.IsNullOrEmpty(name)) return;
        var project = new Project { Name = name };
        Projects.Add(project);
        SelectedProject = project;
        Save();
    }

    private void DeleteProject()
    {
        var project = SelectedProject;
        if (project is null) return;
        var confirm = System.Windows.MessageBox.Show(
            Owner, $"Delete project '{project.Name}' with all its stories and sprints?", "Delete project",
            MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (confirm != MessageBoxResult.Yes) return;
        Projects.Remove(project);
        SelectedProject = Projects.FirstOrDefault();
        Save();
    }

    private void AddStory()
    {
        if (SelectedProject is null) return;
        var story = new UserStory();
        if (!StoryDialog.Show(Owner, story)) return;
        SelectedProject.Stories.Add(story);
        RefreshStoryViews();
        Save();
    }

    private void EditStory(UserStory? story)
    {
        if (story is null) return;
        if (!StoryDialog.Show(Owner, story)) return;
        RefreshStoryViews();
        Save();
    }

    private void DeleteStory(UserStory? story)
    {
        if (story is null || SelectedProject is null) return;
        var confirm = System.Windows.MessageBox.Show(
            Owner, $"Delete story '{story.Title}'?", "Delete story",
            MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (confirm != MessageBoxResult.Yes) return;
        SelectedProject.Stories.Remove(story);
        SelectedBacklogStory = null;
        SelectedSprintStory = null;
        RefreshStoryViews();
        Save();
    }

    private void AddSprint()
    {
        if (SelectedProject is null) return;
        var name = InputDialog.Show(Owner, "New sprint", "Sprint name:",
            $"Sprint {SelectedProject.Sprints.Count + 1}");
        if (string.IsNullOrEmpty(name)) return;
        var sprint = new Sprint { Name = name };
        SelectedProject.Sprints.Add(sprint);
        SelectedSprint = sprint;
        Save();
    }

    private void DeleteSprint(Sprint? sprint)
    {
        if (sprint is null || SelectedProject is null) return;
        var confirm = System.Windows.MessageBox.Show(
            Owner, $"Delete sprint '{sprint.Name}'? Its stories return to the backlog.", "Delete sprint",
            MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (confirm != MessageBoxResult.Yes) return;

        foreach (var story in SelectedProject.Stories.Where(s => s.SprintId == sprint.Id))
        {
            story.SprintId = null;
            story.Status = StoryStatus.Backlog;
        }
        SelectedProject.Sprints.Remove(sprint);
        SelectedSprint = SelectedProject.Sprints.FirstOrDefault();
        RefreshStoryViews();
        Save();
    }

    private void AddStoryToSprint(Sprint? sprint)
    {
        if (sprint is null || SelectedProject is null) return;
        var story = new UserStory { SprintId = sprint.Id };
        if (!StoryDialog.Show(Owner, story)) return;
        SelectedProject.Stories.Add(story);
        RefreshStoryViews();
        Save();
    }

    private void RemoveFromSprint(UserStory? story)
    {
        if (story is null) return;
        story.SprintId = null;
        story.Status = StoryStatus.Backlog;
        RefreshStoryViews();
        Save();
    }

    private void MoveToSprint(UserStory? story)
    {
        if (story is null || SelectedSprint is null) return;
        story.SprintId = SelectedSprint.Id;
        SelectedBacklogItem = null;
        RefreshStoryViews();
        Save();
    }

    public void Save() => DataStore.Save(_data);
}
