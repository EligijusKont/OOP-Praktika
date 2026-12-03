using SportClub.Core.Exceptions;

namespace SportClub.WinForms.Helpers;

internal static class Ui
{
    private const string Title = "Sporto klubas";

    public static bool Try(Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (SportClubException ex)
        {
            MessageBox.Show(ex.Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        catch (Exception ex)
        {
            ShowError(ex);
            return false;
        }
    }

    public static void ShowError(Exception ex) =>
        MessageBox.Show($"Įvyko netikėta klaida:\n{ex.Message}", Title, MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static void Info(string message) =>
        MessageBox.Show(message, Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Confirm(string message) =>
        MessageBox.Show(message, Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static Label CreateHeader(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Font = new Font(Control.DefaultFont.FontFamily, 11, FontStyle.Bold),
        Margin = new Padding(3, 10, 3, 3)
    };

    public static Label CreateLabel(string text = "") => new()
    {
        Text = text,
        AutoSize = true,
        Margin = new Padding(3, 7, 3, 3)
    };

    public static TextBox CreateTextBox(bool password = false) => new()
    {
        Width = 240,
        UseSystemPasswordChar = password
    };

    public static NumericUpDown CreateNumber(decimal min, decimal max, decimal value, int decimals = 0) => new()
    {
        Minimum = min,
        Maximum = max,
        Value = value,
        DecimalPlaces = decimals,
        Width = 120
    };

    public static DateTimePicker CreateDatePicker(bool withTime = false) => new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = withTime ? "yyyy-MM-dd HH:mm" : "yyyy-MM-dd",
        Width = 160
    };

    public static ComboBox CreateComboBox() => new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = 240
    };

    public static Button CreateButton(string text, Action onClick)
    {
        var button = new Button { Text = text, AutoSize = true, Padding = new Padding(6, 2, 6, 2) };
        button.Click += (_, _) => onClick();
        return button;
    }

    public static DataGridView CreateGrid() => new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        RowHeadersVisible = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = SystemColors.Window
    };

    public static FlowLayoutPanel Row(params Control[] controls)
    {
        var panel = new FlowLayoutPanel { AutoSize = true, WrapContents = true, Anchor = AnchorStyles.Left | AnchorStyles.Top };
        panel.Controls.AddRange(controls);
        return panel;
    }

    public static TableLayoutPanel Fields(params (string Label, Control Control)[] fields)
    {
        var table = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Anchor = AnchorStyles.Left | AnchorStyles.Top };
        foreach (var (label, control) in fields)
        {
            table.Controls.Add(CreateLabel(label));
            table.Controls.Add(control);
        }
        return table;
    }

    public static void SetupDialog(Form form, string title, params Control[] controls)
    {
        form.Text = title;
        form.FormBorderStyle = FormBorderStyle.FixedDialog;
        form.MaximizeBox = false;
        form.MinimizeBox = false;
        form.StartPosition = FormStartPosition.CenterParent;
        form.AutoSize = true;
        form.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        form.Padding = new Padding(12);

        var stack = new TableLayoutPanel { AutoSize = true, ColumnCount = 1 };
        stack.Controls.AddRange(controls);
        form.Controls.Add(stack);
    }

    public static TableLayoutPanel Stack(params Control[] controls)
    {
        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(6) };
        var grids = controls.Count(c => c is DataGridView);
        foreach (var control in controls)
        {
            table.RowStyles.Add(control is DataGridView
                ? new RowStyle(SizeType.Percent, 100f / grids)
                : new RowStyle(SizeType.AutoSize));
            table.Controls.Add(control);
        }
        return table;
    }
}
