// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AmericasLauncher.Controls;

/// <summary>
/// The look the Mods page's two catalogs (PortWatch and GTA6 Mods) share: a filter bar, a list of compact rows, and a
/// details panel with a banner, compatibility bars and the install actions. Only drawing is here; each browser fills it.
/// </summary>
internal static class ModCatalogKit
{
    // Font Awesome 6 Free (solid) code points, from the launcher's icon font.
    internal const string Cube = "\uf1b2", Filter = "\uf0b0", Search = "\uf002", Upload = "\uf093", ListView = "\uf03a",
        GridView = "\uf00a", Layers = "\uf5fd", Code = "\uf121", Gamepad = "\uf11b", Download = "\uf019", Check = "\uf00c",
        Ellipsis = "\uf141", External = "\uf08e", ChevronDown = "\uf078", ChevronUp = "\uf077",
        Users = "\uf0c0", Image = "\uf03e", Wrench = "\uf0ad", Rocket = "\uf135", Refresh = "\uf2f9", Heart = "\uf004",
        Star = "\uf005", Calendar = "\uf133", Tag = "\uf02b";

    internal static readonly IBrush Accent = Brush("#54CFC5"), AccentSoft = Brush("#1A54CFC5"), OnAccent = Brush("#081D27"),
        Panel = Brush("#E60E1821"), PanelBorder = Brush("#1E3340"), RowBorder = Brush("#16262F"), RowHover = Brush("#132230"),
        Bright = Brush("#F4F7F8"), Text = Brush("#D5E1E4"), Dim = Brush("#8FA5AE"), Track = Brush("#22333D"),
        GoodBorder = Brush("#2E6E57"), GoodFill = Brush("#10241E"), GoodText = Brush("#86E3BE"),
        NeutralFill = Brush("#1A2731"), NeutralText = Brush("#A4B9C0"), Bad = Brush("#E0A24C");

    private static IBrush Brush(string hex) => SolidColorBrush.Parse(hex);

    internal static TextBlock Icon(string glyph, double size, IBrush? brush = null) => new()
    {
        Text = glyph, FontFamily = new FontFamily(Program.IconFont), FontSize = size, Foreground = brush ?? Dim,
        VerticalAlignment = VerticalAlignment.Center
    };

    /// <summary>A rounded panel (the filter bar, the list and the details).</summary>
    internal static Border Card(Control child, Thickness padding) => new()
    {
        Background = Panel, BorderBrush = PanelBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12),
        Padding = padding, Child = child, ClipToBounds = true
    };

    /// <summary>An icon and text side by side, for button contents.</summary>
    internal static StackPanel IconText(string glyph, string text, double size = 12.5, IBrush? iconBrush = null, IBrush? textBrush = null)
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, VerticalAlignment = VerticalAlignment.Center };
        panel.Children.Add(Icon(glyph, size - 0.5, iconBrush ?? textBrush));
        var label = new TextBlock { Text = text, FontSize = size, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center };
        if (textBrush != null) label.Foreground = textBrush;
        panel.Children.Add(label);
        return panel;
    }

    /// <summary>The big filled teal action ("Open installer", "Install").</summary>
    internal static Button Primary(string glyph, string text)
    {
        var button = new Button
        {
            Theme = Dialogs.Theme("PatriotBlueButton"), Background = Accent, BorderBrush = Accent, Foreground = OnAccent,
            Content = IconText(glyph, text, 14, OnAccent, OnAccent), Height = 44, HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center, Padding = new Thickness(14, 0)
        };
        return button;
    }

    /// <summary>An outlined action beside it ("Remove from favourites").</summary>
    internal static Button Outline(string glyph, string text, double height = 44, double size = 14)
    {
        var button = new Button
        {
            Theme = Dialogs.Theme("SecondaryButton"), Background = Brushes.Transparent, BorderBrush = Brush("#3A5361"),
            Content = glyph.Length > 0 ? IconText(glyph, text, size, Text, Text) : new TextBlock { Text = text, FontSize = size, FontWeight = FontWeight.SemiBold },
            Height = height, HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center, Padding = new Thickness(12, 0)
        };
        return button;
    }

    /// <summary>A small square button with only an icon (star, ⋯, list view).</summary>
    internal static Button Square(string glyph, double size = 36, IBrush? brush = null)
    {
        var button = new Button
        {
            Theme = Dialogs.Theme("SecondaryButton"), Background = Brushes.Transparent, BorderBrush = Brush("#2C4452"),
            Content = Icon(glyph, 13, brush ?? Text), Width = size, Height = size, Padding = new Thickness(0),
            HorizontalContentAlignment = HorizontalAlignment.Center
        };
        return button;
    }

    /// <summary>Small outlined link buttons under the title ("Portwatch ↗", "Creator's page ↗").</summary>
    internal static Button Link(string text)
    {
        var content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 7 };
        content.Children.Add(new TextBlock { Text = text, FontSize = 12, FontWeight = FontWeight.SemiBold, Foreground = Bright, VerticalAlignment = VerticalAlignment.Center });
        content.Children.Add(Icon(External, 10, Text));
        return new Button
        {
            Theme = Dialogs.Theme("SecondaryButton"), Background = Brushes.Transparent, BorderBrush = Brush("#2C4452"),
            Content = content, Height = 32, Padding = new Thickness(12, 0), Margin = new Thickness(0, 0, 8, 0)
        };
    }

    /// <summary>A category chip with its icon ("◈ Mod menus").</summary>
    internal static Border CategoryChip(string glyph, string text) => new()
    {
        BorderBrush = Brush("#2C4452"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6),
        Padding = new Thickness(8, 4), VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Left,
        Child = new StackPanel
        {
            Orientation = Orientation.Horizontal, Spacing = 6,
            Children =
            {
                Icon(glyph, 10, Text),
                new TextBlock { Text = text, FontSize = 11, Foreground = Text, VerticalAlignment = VerticalAlignment.Center,
                    TextTrimming = TextTrimming.CharacterEllipsis }
            }
        }
    };

    /// <summary>A green report chip ("vodka 20/21"); a mostly negative one is drawn neutral.</summary>
    internal static Border ReportChip(string text, bool positive) => new()
    {
        Background = positive ? GoodFill : NeutralFill, BorderBrush = positive ? GoodBorder : Brush("#33444F"),
        BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(9, 3),
        Margin = new Thickness(0, 0, 6, 0), VerticalAlignment = VerticalAlignment.Center,
        Child = new TextBlock { Text = text, FontSize = 11, FontWeight = FontWeight.SemiBold, Foreground = positive ? GoodText : NeutralText }
    };

    /// <summary>"Not installed", "✓ Installed" or "Update" at the end of a row.</summary>
    internal static Border StatusPill(string state)
    {
        bool installed = state == "Installed", update = state == "Update";
        var content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 5, HorizontalAlignment = HorizontalAlignment.Center };
        if (installed) content.Children.Add(Icon(Check, 9.5, GoodText));
        if (update) content.Children.Add(Icon(Refresh, 9.5, Brush("#FCD34D")));
        content.Children.Add(new TextBlock
        {
            Text = Services.Localizer.T(state), FontSize = 11, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center,
            Foreground = installed ? GoodText : update ? Brush("#FCD34D") : NeutralText
        });
        return new Border
        {
            Background = installed ? GoodFill : update ? Brush("#2A2410") : NeutralFill,
            BorderBrush = installed ? GoodBorder : update ? Brush("#6A5420") : Brushes.Transparent,
            BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6), Padding = new Thickness(10, 4),
            MinWidth = 88, VerticalAlignment = VerticalAlignment.Center, Child = content
        };
    }

    /// <summary>A rounded thumbnail; the browser loads the picture into the returned image.</summary>
    internal static (Border Frame, Image Image) Thumbnail(double width, double height, double radius, IBrush? border = null)
    {
        var image = new Image { Stretch = Stretch.UniformToFill };
        var frame = new Border
        {
            Width = width, Height = height, CornerRadius = new CornerRadius(radius), ClipToBounds = true, Background = Brush("#1A2A35"),
            BorderBrush = border, BorderThickness = new Thickness(border == null ? 0 : 2), Child = image
        };
        return (frame, image);
    }

    /// <summary>
    /// One catalog row: thumbnail, name and author, a category chip, up to two report chips, the install state and a ⋯
    /// menu. Clicking the row selects it.
    /// </summary>
    internal static Border Row(Image thumbnailTarget, Border thumbnail, string name, string author, Control category,
        IEnumerable<Control> chips, Control status, Button menu, bool selected, Action select)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,114,190,Auto,Auto"), MinHeight = 48 };
        thumbnail.Margin = new Thickness(0, 0, 12, 0);
        grid.Children.Add(thumbnail);
        var title = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Spacing = 2, Margin = new Thickness(0, 0, 8, 0) };
        title.Children.Add(new TextBlock { Text = name, FontSize = 13.5, FontWeight = FontWeight.Bold, Foreground = Bright, TextTrimming = TextTrimming.CharacterEllipsis });
        title.Children.Add(new TextBlock { Text = "by " + author, FontSize = 11.5, Foreground = Dim, TextTrimming = TextTrimming.CharacterEllipsis });
        Grid.SetColumn(title, 1);
        grid.Children.Add(title);
        category.Margin = new Thickness(0, 0, 8, 0);
        Grid.SetColumn(category, 2);
        grid.Children.Add(category);
        var chipPanel = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, ClipToBounds = true };
        foreach (var chip in chips) chipPanel.Children.Add(chip);
        Grid.SetColumn(chipPanel, 3);
        grid.Children.Add(chipPanel);
        status.Margin = new Thickness(8, 0, 6, 0);
        Grid.SetColumn(status, 4);
        grid.Children.Add(status);
        menu.Width = menu.Height = 30;
        menu.BorderBrush = Brushes.Transparent;
        Grid.SetColumn(menu, 5);
        grid.Children.Add(menu);
        // A narrow list (a laptop, or the details panel beside it) keeps the name readable: the report chips go first,
        // then the category; both are in the details panel too.
        grid.SizeChanged += (_, e) =>
        {
            var (chipsShown, categoryShown) = RowColumnsFor(e.NewSize.Width);
            chipPanel.IsVisible = chipsShown;
            grid.ColumnDefinitions[3].Width = new GridLength(chipsShown ? 190 : 0);
            category.IsVisible = categoryShown;
            grid.ColumnDefinitions[2].Width = new GridLength(categoryShown ? 114 : 0);
        };

        var row = new Border
        {
            Child = grid, Padding = new Thickness(10, 7), Margin = new Thickness(0, 0, 0, 0), CornerRadius = new CornerRadius(10),
            Background = selected ? Brush("#0F2A2C") : Brushes.Transparent,
            BorderBrush = selected ? Accent : Brushes.Transparent, BorderThickness = new Thickness(selected ? 1.5 : 0),
            BoxShadow = selected ? BoxShadows.Parse("0 0 14 0 #4054CFC5") : default,
            Cursor = new Cursor(StandardCursorType.Hand)
        };
        if (!selected)
        {
            row.PointerEntered += (_, _) => row.Background = RowHover;
            row.PointerExited += (_, _) => row.Background = Brushes.Transparent;
        }
        row.PointerPressed += (_, e) =>
        {
            if (!e.GetCurrentPoint(row).Properties.IsLeftButtonPressed) return;
            for (var v = e.Source as Visual; v != null && v != row; v = v.GetVisualParent()) if (v is Button) return;
            select();
        };
        // A thin divider under each unselected row, as in a table.
        return new Border
        {
            Child = row, BorderBrush = RowBorder, BorderThickness = new Thickness(0, 0, 0, selected ? 0 : 1),
            Padding = new Thickness(0, selected ? 2 : 1)
        };
    }

    /// <summary>A ⋯ button that opens a menu of (label, action) items.</summary>
    internal static Button MenuButton(IEnumerable<(string Label, Action Run)> items, double size = 36)
    {
        var button = Square(Ellipsis, size);
        var menu = new MenuFlyout();
        foreach (var (label, run) in items)
        {
            var item = new MenuItem { Header = label };
            item.Click += (_, _) => run();
            menu.Items.Add(item);
        }
        button.Flyout = menu;
        button.IsEnabled = menu.Items.Count > 0;
        return button;
    }

    /// <summary>One line of the compatibility table: runner, yes / total, a bar and the percentage.</summary>
    internal static Grid CompatibilityRow(string runner, int yes, int total)
    {
        var share = total == 0 ? 0 : (double)yes / total;
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("110,70,*,48"), Margin = new Thickness(0, 0, 0, 10) };
        grid.Children.Add(new TextBlock { Text = runner, FontSize = 12.5, FontWeight = FontWeight.SemiBold, Foreground = Bright, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center });
        var count = new TextBlock { Text = $"{yes} / {total}", FontSize = 12.5, Foreground = Text, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(count, 1);
        grid.Children.Add(count);
        var bar = new ProgressBar
        {
            Minimum = 0, Maximum = 1, Value = share, Height = 8, MinHeight = 8, CornerRadius = new CornerRadius(4),
            Foreground = share >= 0.75 ? Accent : Bad, Background = Track, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0)
        };
        Grid.SetColumn(bar, 2);
        grid.Children.Add(bar);
        var percent = new TextBlock { Text = $"{Math.Round(share * 100)}%", FontSize = 12.5, Foreground = Text, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(percent, 3);
        grid.Children.Add(percent);
        return grid;
    }

    /// <summary>A section heading with an icon on the left and a note on the right ("Compatibility … Positive reports / total reports").</summary>
    internal static Grid SectionHeading(string glyph, string title, string note)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Margin = new Thickness(0, 4, 0, 12) };
        var left = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        left.Children.Add(Icon(glyph, 16, Text));
        left.Children.Add(new TextBlock { Text = title, FontSize = 15, FontWeight = FontWeight.Bold, Foreground = Bright, VerticalAlignment = VerticalAlignment.Center });
        grid.Children.Add(left);
        var right = new TextBlock { Text = note, FontSize = 11.5, Foreground = Text, VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(right, 1);
        grid.Children.Add(right);
        return grid;
    }

    /// <summary>The green "✓ Installed on VODKA  [Remove]" box.</summary>
    internal static Border InstalledBox(string text, string? tip, Func<Task>? remove)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
        grid.Children.Add(Icon(Check, 15, GoodText));
        var label = new TextBlock { Text = text, FontSize = 14, FontWeight = FontWeight.Bold, Foreground = Bright, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 10, 0) };
        if (tip != null) ToolTip.SetTip(label, tip);
        Grid.SetColumn(label, 1);
        grid.Children.Add(label);
        if (remove != null)
        {
            var button = Outline("", "Remove", 34, 12.5);
            button.HorizontalAlignment = HorizontalAlignment.Right;
            button.MinWidth = 72;
            button.Click += async (_, _) => await remove();
            if (tip != null) ToolTip.SetTip(button, tip);
            Grid.SetColumn(button, 2);
            grid.Children.Add(button);
        }
        return new Border
        {
            Background = GoodFill, BorderBrush = GoodBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10),
            Padding = new Thickness(16, 9), Margin = new Thickness(0, 0, 0, 10), MinHeight = 50, Child = grid
        };
    }

    /// <summary>Which optional columns a list row of this width shows: chips (190) and category (114), so the name keeps ~160.</summary>
    internal static (bool Chips, bool Category) RowColumnsFor(double width) => (width >= 680, width >= 500);

    /// <summary>A labelled dropdown for the filter bar, sized like the mockup's.</summary>
    internal static ComboBox Dropdown(double minWidth)
    {
        var box = new ComboBox
        {
            Height = 34, MinWidth = minWidth, FontSize = 12, Margin = new Thickness(0, 3, 10, 3), VerticalAlignment = VerticalAlignment.Center,
            Background = Brush("#0B151D"), BorderBrush = Brush("#2C4452")
        };
        if (Application.Current?.TryFindResource("ModernComboBox", out var theme) == true && theme is Avalonia.Styling.ControlTheme t) box.Theme = t;
        return box;
    }

    /// <summary>The count pill beside the list heading ("316 mods").</summary>
    internal static Border CountPill(TextBlock text)
    {
        text.FontSize = 11.5;
        text.FontWeight = FontWeight.SemiBold;
        text.Foreground = Text;
        return new Border
        {
            Background = Brush("#1C2B35"), CornerRadius = new CornerRadius(10), Padding = new Thickness(10, 3),
            Margin = new Thickness(12, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center, Child = text
        };
    }
}
