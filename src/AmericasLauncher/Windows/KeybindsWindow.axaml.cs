// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AmericasLauncher;

/// <summary>The default mouse and keyboard keys of the Darner game, in the launcher's colours.</summary>
public partial class KeybindsWindow : Window
{
    public sealed record KeybindRow(string Action, string[] Keys);

    public KeybindsWindow() : this("") { }   // for the XAML loader

    public KeybindsWindow(string settingsFolder)
    {
        InitializeComponent();
        Opened += (_, _) => LocalizerScreen.Apply(this);   // the launcher language
        KeyRows.ItemsSource = new KeybindRow[]
        {
            new("Sensitivity", new[] { "0.135" }),
            new("Move up", new[] { "W" }),
            new("Move down", new[] { "S" }),
            new("Move left", new[] { "A" }),
            new("Move right", new[] { "D" }),
            new("Right trigger (RT)", new[] { "Mouse1" }),
            new("Left trigger (LT)", new[] { "Mouse2" }),
            new("A", new[] { "Shift", "Enter" }),
            new("B", new[] { "R", "Backspace" }),
            new("X", new[] { "Space" }),
            new("Y", new[] { "F" }),
            new("Left bumper (LB)", new[] { "Tab" }),
            new("Right bumper (RB)", new[] { "Q" }),
            new("Left stick click (LS)", new[] { "Ctrl" }),
            new("Right stick click (RS)", new[] { "Mouse3" }),
            new("Menu", new[] { "Esc" }),
            new("View", new[] { "V" }),
            new("D-pad up", new[] { "Up" }),
            new("D-pad down", new[] { "Down" }),
            new("D-pad left", new[] { "Left" }),
            new("D-pad right", new[] { "Right" }),
        };
        NoteText.Text = "Turn on \"Mouse and keyboard\" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. " +
                        "They are saved in bindings.ini in " + settingsFolder + ".";
    }

    private void Close_Click(object? sender, RoutedEventArgs e) => Close();

    private void Title_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) BeginMoveDrag(e);
    }

    private void Window_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape) Close();
    }
}
