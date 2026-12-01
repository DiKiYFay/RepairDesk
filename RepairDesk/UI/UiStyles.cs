using RepairDesk.Core.Models;

namespace RepairDesk.UI;

/// <summary>Спільні кольори, підписи та стилі елементів.</summary>
public static class UiStyles
{
    public static readonly Color Accent = Color.FromArgb(37, 99, 235);
    public static readonly Color Background = Color.FromArgb(245, 247, 251);
    public static readonly Color TextColor = Color.FromArgb(30, 41, 59);

    public static void Apply(Form form)
    {
        form.Font = new Font("Segoe UI", 10F);
        form.BackColor = Background;
        form.ForeColor = TextColor;
        form.StartPosition = FormStartPosition.CenterScreen;
        form.AutoScaleMode = AutoScaleMode.Font;
    }

    public static Button CreateButton(string text, bool primary = false)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(10, 4, 10, 4),
            Margin = new Padding(0, 0, 8, 0),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            BackColor = primary ? Accent : Color.White,
            ForeColor = primary ? Color.White : TextColor
        };
        button.FlatAppearance.BorderColor = primary ? Accent : Color.FromArgb(203, 213, 225);
        button.FlatAppearance.MouseOverBackColor =
            primary ? Color.FromArgb(29, 78, 216) : Color.FromArgb(226, 232, 240);
        return button;
    }

    public static DataGridView CreateGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            MultiSelect = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 40,
            EnableHeadersVisualStyles = false,
            GridColor = Color.FromArgb(226, 232, 240)
        };
        grid.RowTemplate.Height = 36;
        grid.ColumnHeadersDefaultCellStyle.BackColor = TextColor;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = TextColor;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        grid.DefaultCellStyle.SelectionForeColor = TextColor;
        grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
        return grid;
    }

    public static void AddColumn(DataGridView grid, string name, string header, int weight) =>
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = name, HeaderText = header, FillWeight = weight,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });

    public static TableLayoutPanel CreateFieldsPanel() => new()
    {
        Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(20),
        ColumnStyles = { new ColumnStyle(SizeType.AutoSize), new ColumnStyle(SizeType.Percent, 100) }
    };

    public static void AddField(TableLayoutPanel panel, string caption, Control control)
    {
        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(0, 5, 0, 5);
        panel.Controls.Add(new Label
        {
            Text = caption, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 5, 14, 5)
        });
        panel.Controls.Add(control);
    }

    public static string StatusText(TicketStatus status) => status switch
    {
        TicketStatus.New => "Нова",
        TicketStatus.InProgress => "В роботі",
        TicketStatus.WaitingParts => "Очікує деталі",
        TicketStatus.Done => "Готово",
        _ => "Видано"
    };

    public static Color StatusColor(TicketStatus status) => status switch
    {
        TicketStatus.New => Color.FromArgb(219, 234, 254),
        TicketStatus.InProgress => Color.FromArgb(254, 243, 199),
        TicketStatus.WaitingParts => Color.FromArgb(255, 221, 200),
        TicketStatus.Done => Color.FromArgb(209, 250, 229),
        _ => Color.FromArgb(226, 232, 240)
    };

    public static string RoleText(Role role) => role switch
    {
        Role.Client => "Клієнт",
        Role.Master => "Майстер",
        _ => "Адміністратор"
    };

    public static void ShowError(IWin32Window owner, string message) =>
        MessageBox.Show(owner, message, "Перевірте дані", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}

/// <summary>Елемент випадаючого списку: значення та підпис.</summary>
public record ListItem<T>(T Value, string Text)
{
    public override string ToString() => Text;
}
