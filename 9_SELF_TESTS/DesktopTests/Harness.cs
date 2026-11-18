// Small test helpers for WinForms apps (no NuGet needed).
// - Open<T>()        shows a form off-screen (Load event runs, controls are created)
// - Get<T>(f, name)  finds a control by its Name (as set in the designer)
// - Dialogs(action)  runs the action and returns the texts of every MessageBox it opened (they get closed)
// - Shot(f, name)    saves a PNG of the form to 9_SELF_TESTS/screenshots
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace DesktopTests;

static class H
{
    public static int Passed;
    public static int Failed;
    public static string Section = "";
    public static readonly string Root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    public static void Check(bool ok, string what)
    {
        if (ok)
        {
            Passed++;
        }
        else
        {
            Failed++;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  FAIL [{Section}] {what}");
            Console.ResetColor();
        }
    }

    public static void Eq(object expected, object actual, string what)
    {
        bool ok = Equals(expected, actual);
        Check(ok, ok ? what : $"{what}: expected <{expected}>, got <{actual}>");
    }

    public static T Open<T>() where T : Form, new()
    {
        T form = new T();
        form.StartPosition = FormStartPosition.Manual;
        form.Location = new Point(-4000, -4000);
        form.ShowInTaskbar = false;
        form.Show();
        Application.DoEvents();
        return form;
    }

    public static T Get<T>(Form form, string name) where T : Control
    {
        Control[] found = form.Controls.Find(name, true);
        if (found.Length == 0)
        {
            throw new Exception($"control '{name}' not found in {form.GetType().FullName}");
        }
        return (T)found[0];
    }

    // raises a protected On<Event> method (OnClick, OnLeave...) like a real user action would
    public static void Raise(Control control, string onMethod)
    {
        MethodInfo method = typeof(Control).GetMethod(onMethod, BindingFlags.Instance | BindingFlags.NonPublic,
            null, new[] { typeof(EventArgs) }, null);
        method.Invoke(control, new object[] { EventArgs.Empty });
        Application.DoEvents();
    }

    public static void Click(Button button)
    {
        Raise(button, "OnClick");
    }

    public static object Field(object target, string name)
    {
        FieldInfo field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        return field?.GetValue(target);
    }

    public static void Shot(Form form, string name)
    {
        string folder = Path.Combine(Root, "9_SELF_TESTS", "screenshots");
        Directory.CreateDirectory(folder);
        using Bitmap bitmap = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(bitmap, new Rectangle(0, 0, form.Width, form.Height));
        bitmap.Save(Path.Combine(folder, name + ".png"), System.Drawing.Imaging.ImageFormat.Png);
    }

    public static string ImageHash(Image image)
    {
        if (image == null)
        {
            return "null";
        }
        using Bitmap bitmap = new Bitmap(image, 16, 16);
        StringBuilder sb = new StringBuilder();
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                sb.Append(bitmap.GetPixel(x, y).ToArgb().ToString("X8"));
            }
        }
        return sb.ToString().GetHashCode().ToString("X");
    }

    // ---------- dialog capture (MessageBox / SaveFileDialog are modal, so a watcher thread handles them) ----------

    public class Dialog
    {
        public string Title = "";
        public string Text = "";
    }

    // every dialog the action opens (MessageBox, SaveFileDialog...) is recorded and closed (= Cancel for a save dialog)
    public static List<Dialog> Dialogs(Action action)
    {
        List<Dialog> seen = new List<Dialog>();
        HashSet<IntPtr> handled = new HashSet<IntPtr>();
        int pid = Environment.ProcessId;
        bool running = true;

        Thread watcher = new Thread(() =>
        {
            while (Volatile.Read(ref running))
            {
                EnumWindows((hwnd, _) =>
                {
                    GetWindowThreadProcessId(hwnd, out int windowPid);
                    if (windowPid != pid || !IsWindowVisible(hwnd) || ClassOf(hwnd) != "#32770" || handled.Contains(hwnd))
                    {
                        return true;
                    }
                    handled.Add(hwnd);
                    Dialog dialog = new Dialog { Title = TextOf(hwnd), Text = TextOf(GetDlgItem(hwnd, 0xFFFF)) };
                    lock (seen)
                    {
                        seen.Add(dialog);
                    }
                    Thread.Sleep(300);
                    PostMessage(hwnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                    return true;
                }, IntPtr.Zero);
                Thread.Sleep(30);
            }
        });
        watcher.IsBackground = true;
        watcher.Start();

        action();
        Application.DoEvents();
        Volatile.Write(ref running, false);
        watcher.Join();
        return seen;
    }

    public static string OneMessage(Action action)
    {
        List<Dialog> dialogs = Dialogs(action);
        return dialogs.Count == 1 ? dialogs[0].Text : $"<{dialogs.Count} dialogs>";
    }

    static string ClassOf(IntPtr hwnd)
    {
        StringBuilder sb = new StringBuilder(256);
        GetClassName(hwnd, sb, sb.Capacity);
        return sb.ToString();
    }

    static string TextOf(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero)
        {
            return "";
        }
        StringBuilder sb = new StringBuilder(2048);
        GetWindowText(hwnd, sb, sb.Capacity);
        return sb.ToString();
    }

    const int WM_CLOSE = 0x0010;

    delegate bool EnumProc(IntPtr hwnd, IntPtr lParam);

    [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc callback, IntPtr lParam);
    [DllImport("user32.dll")] static extern int GetWindowThreadProcessId(IntPtr hwnd, out int pid);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr hwnd);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr hwnd, StringBuilder sb, int max);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr hwnd, StringBuilder sb, int max);
    [DllImport("user32.dll")] static extern IntPtr GetDlgItem(IntPtr hwnd, int id);
    [DllImport("user32.dll")] static extern bool PostMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam);
}
