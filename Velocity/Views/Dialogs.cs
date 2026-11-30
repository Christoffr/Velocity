using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Velocity.Models;

namespace Velocity.Views;

public class InputDialog : Window
{
    private readonly TextBox _box = new() { Margin = new Thickness(0, 6, 0, 12) };

    public string Value => _box.Text.Trim();

    public InputDialog(string title, string prompt, string initial = "")
    {
        Title = title;
        Width = 400;
        SizeToContent = SizeToContent.Height;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        _box.Text = initial;

        var ok = new Button { Content = "OK", Width = 75, Margin = new Thickness(0, 0, 8, 0), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Width = 75, IsCancel = true };
        ok.Click += (_, _) => { if (Value.Length > 0) DialogResult = true; };

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
        };
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);

        var panel = new StackPanel { Margin = new Thickness(14) };
        panel.Children.Add(new TextBlock { Text = prompt, TextWrapping = TextWrapping.Wrap });
        panel.Children.Add(_box);
        panel.Children.Add(buttons);
        Content = panel;

        Loaded += (_, _) => { _box.Focus(); _box.SelectAll(); };
    }

    public static string? Show(Window? owner, string title, string prompt, string initial = "")
    {
        var dlg = new InputDialog(title, prompt, initial);
        if (owner != null) dlg.Owner = owner;
        return dlg.ShowDialog() == true ? dlg.Value : null;
    }
}

public class StoryDialog : Window
{
    private static readonly int[] PointOptions = { 1, 2, 3, 5, 8, 13, 21 };

    private readonly TextBox _title = new() { Margin = new Thickness(0, 4, 0, 8) };
    private readonly TextBox _description = new()
    {
        Margin = new Thickness(0, 4, 0, 8),
        Height = 70,
        AcceptsReturn = true,
        TextWrapping = TextWrapping.Wrap,
    };
    private readonly ComboBox _points = new()
    {
        Margin = new Thickness(0, 4, 0, 8),
        Width = 120,
        HorizontalAlignment = HorizontalAlignment.Left,
    };
    private readonly TextBox _estimate = new()
    {
        Margin = new Thickness(0, 4, 0, 8),
        Width = 120,
        HorizontalAlignment = HorizontalAlignment.Left,
    };

    private StoryDialog(UserStory story)
    {
        Title = "User story";
        Width = 440;
        SizeToContent = SizeToContent.Height;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;

        _title.Text = story.Title;
        _description.Text = story.Description;
        _points.ItemsSource = PointOptions;
        _points.SelectedItem = story.StoryPoints;
        _estimate.Text = story.Estimate.ToString(CultureInfo.InvariantCulture);

        var ok = new Button { Content = "OK", Width = 75, Margin = new Thickness(0, 8, 8, 0), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Width = 75, Margin = new Thickness(0, 8, 0, 0), IsCancel = true };
        ok.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_title.Text))
            {
                MessageBox.Show(this, "Title is required.", "Velocity");
                return;
            }
            if (_points.SelectedItem is not int points)
            {
                MessageBox.Show(this, "Pick story points.", "Velocity");
                return;
            }
            if (!double.TryParse(_estimate.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var estimate))
            {
                MessageBox.Show(this, "Estimate must be a number.", "Velocity");
                return;
            }

            story.Title = _title.Text.Trim();
            story.Description = _description.Text.Trim();
            story.StoryPoints = points;
            story.Estimate = estimate;
            DialogResult = true;
        };

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
        };
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);

        var panel = new StackPanel { Margin = new Thickness(14) };
        panel.Children.Add(new TextBlock { Text = "Title" });
        panel.Children.Add(_title);
        panel.Children.Add(new TextBlock { Text = "Description" });
        panel.Children.Add(_description);
        panel.Children.Add(new TextBlock { Text = "Story points" });
        panel.Children.Add(_points);
        panel.Children.Add(new TextBlock { Text = "Estimate (days)" });
        panel.Children.Add(_estimate);
        panel.Children.Add(buttons);
        Content = panel;
    }

    public static bool Show(Window? owner, UserStory story)
    {
        var dlg = new StoryDialog(story);
        if (owner != null) dlg.Owner = owner;
        return dlg.ShowDialog() == true;
    }
}
