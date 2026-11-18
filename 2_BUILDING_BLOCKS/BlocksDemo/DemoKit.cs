// Viewer plumbing (NOT exam code): a base window that stacks demo controls top-to-bottom,
// and the launcher that lists one demo window per block file.
namespace BlocksDemo;

public class DemoForm : Form
{
    private readonly FlowLayoutPanel panel = new FlowLayoutPanel();

    public DemoForm(string title)
    {
        Text = title;
        Width = 560;
        Height = 700;
        StartPosition = FormStartPosition.CenterScreen;
        panel.Dock = DockStyle.Fill;
        panel.FlowDirection = FlowDirection.TopDown;
        panel.WrapContents = false;
        panel.AutoScroll = true;
        panel.Padding = new Padding(10);
        Controls.Add(panel);
    }

    // a bold caption with the block ID, then the controls in one row
    protected void Row(string blockId, params Control[] controls)
    {
        Label caption = new Label { Text = blockId, AutoSize = true, Font = new Font(Font, FontStyle.Bold), Margin = new Padding(0, 10, 0, 2) };
        panel.Controls.Add(caption);
        FlowLayoutPanel row = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        foreach (Control c in controls)
        {
            row.Controls.Add(c);
        }
        panel.Controls.Add(row);
    }

    protected static Button Btn(string text, EventHandler click)
    {
        Button b = new Button { Text = text, AutoSize = true };
        b.Click += click;
        return b;
    }

    protected static Label Lbl(string text, int width = 0)
    {
        Label l = new Label { Text = text, AutoSize = width == 0, Width = width, Height = 23, TextAlign = ContentAlignment.MiddleLeft };
        return l;
    }
}

public class Launcher : Form
{
    public Launcher()
    {
        Text = "INF.04 desktop – building blocks (demo windows)";
        Width = 420;
        Height = 420;
        StartPosition = FormStartPosition.CenterScreen;
        FlowLayoutPanel list = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(10) };
        Controls.Add(list);
        list.Controls.Add(new Label { Text = "Each button opens the demo of one block file.\nCode: 2_BUILDING_BLOCKS/*.cs (README = catalog).", AutoSize = true });
        foreach (Type t in typeof(Launcher).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(DemoForm))).OrderBy(t => t.Name))
        {
            Type type = t;
            Button b = new Button { Text = type.Name, Width = 360, Height = 32 };
            b.Click += (s, e) => ((Form)Activator.CreateInstance(type)).Show();
            list.Controls.Add(b);
        }
    }
}

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new Launcher());
    }
}
