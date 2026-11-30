using System.Windows;
using System.Windows.Controls;
using Velocity.Models;
using Velocity.Services;
using Velocity.ViewModels;
using Velocity.Views;

namespace Velocity;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;

    public MainWindow()
    {
        InitializeComponent();
        _vm = new MainViewModel(DataStore.Load());
        DataContext = _vm;

        Closed += (_, _) => _vm.Save();
        SizeChanged += (_, _) => RefreshReports();
    }

    private void Tabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Tabs.SelectedItem is TabItem { Header: string header } && header == "Reports")
            RefreshReports();
    }

    private void RefreshReports()
    {
        VelocityCanvas.Children.Clear();
        BurndownCanvas.Children.Clear();
        var project = _vm.SelectedProject;
        if (project is null) return;

        ChartRenderer.RenderVelocity(VelocityCanvas,
            project.Sprints.OrderBy(s => s.StartDate)
                .Select(s => (s.Name, project.VelocityOf(s)))
                .ToList());

        if (_vm.SelectedSprint is Sprint sprint)
        {
            var stories = project.Stories.Where(s => s.SprintId == sprint.Id).ToList();
            int total = stories.Sum(s => s.StoryPoints);
            int days = Math.Max(1, (int)(sprint.EndDate.Date - sprint.StartDate.Date).TotalDays);
            var actual = new List<(DateTime Day, double Remaining)>();
            for (int d = 0; d <= days; d++)
            {
                var day = sprint.StartDate.Date.AddDays(d);
                double done = stories
                    .Where(s => s.CompletedDate is { } completed && completed.Date <= day)
                    .Sum(s => s.StoryPoints);
                actual.Add((day, total - done));
            }
            ChartRenderer.RenderBurndown(BurndownCanvas, total, actual);
        }
    }
}
