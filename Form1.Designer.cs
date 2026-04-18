using System.Reflection;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace WinFormsApp2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }


        private void InitializeComponent()
        {
            SuspendLayout();
   
            AutoScaleDimensions = new SizeF(19F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 150);
            // 随机字体
            Font = UiRandom.Pick(UiRandom.Fonts);
            // 随机标题
            Text = UiRandom.PickTitle();
            // 随机背景
            BackColor = UiRandom.PickColor();
            // 随机内容
            string text = UiRandom.PickMessage();
            this.AddCenterLabel(text);
            // 随机图标
            Icon = UiRandom.PickIcon();
            FormBorderStyle = FormBorderStyle.FixedSingle;
            StartPosition = FormStartPosition.Manual;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1"; // Name是给代码用的，Title是给人看的
            TopMost = true;
            ResumeLayout(false);
        }
    }
}

public static class UiRandom
{
    private static readonly Random _rand = new Random();

    public static Font[] Fonts = {
        new Font("微软雅黑", 16, FontStyle.Bold),
        new Font("微软雅黑", 16, FontStyle.Regular),
        new Font("宋体", 18, FontStyle.Bold),
        new Font("黑体", 16, FontStyle.Bold),

        new Font("Consolas", 15, FontStyle.Regular),
        new Font("Courier New", 15, FontStyle.Regular),

        new Font("Segoe UI", 16, FontStyle.Regular),
        new Font("Arial", 14, FontStyle.Italic),
        new Font("Verdana", 14, FontStyle.Regular)
    };

    public static T Pick<T>(T[] arr)
    {
        return arr[_rand.Next(arr.Length)];
    }

    // 从txt中加载title和messages
    private static string[] LoadLines(string fileName)
    {
        var assembly = Assembly.GetExecutingAssembly();

        var resourceName = assembly.GetManifestResourceNames()
            .FirstOrDefault(n => n.EndsWith(fileName, StringComparison.OrdinalIgnoreCase));

        if (resourceName == null)
            return Array.Empty<string>();

        using var stream = assembly.GetManifestResourceStream(resourceName);
        using var reader = new StreamReader(stream);

        var list = new List<string>();

        while (!reader.EndOfStream)
        {
            var line = reader.ReadLine()?.Trim();

            if (!string.IsNullOrEmpty(line))
                list.Add(line);
        }

        return list.ToArray();
    }
    private static readonly string[] _titles = LoadLines("titles.txt");
    private static readonly string[] _messages = LoadLines("messages.txt");
    private static readonly Color[] _colors = LoadColors("colors.txt");

    public static string PickTitle()
    {
        return Pick(_titles);
    }

    public static string PickMessage()
    {
        return Pick(_messages);
    }

    public static Color PickColor()
    {
        return Pick(_colors);
    }

    private static Color[] LoadColors(string fileName)
    {
        var lines = LoadLines(fileName);

        return lines
            .Select(line =>
            {
                try
                {
                    return ColorTranslator.FromHtml(line);
                }
                catch
                {
                    return Color.Black; // fallback
                }
            })
            .ToArray();
    }

    // 加载icon文件资源
    private static Icon[] LoadIcons()
    {
        var assembly = Assembly.GetExecutingAssembly();

        var resourceNames = assembly
            .GetManifestResourceNames()
            .Where(n => n.EndsWith(".ico", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        var list = new List<Icon>();

        foreach (var name in resourceNames)
        {
            using var stream = assembly.GetManifestResourceStream(name);
            if (stream == null)
                continue;

            // 必须复制一份流（避免生命周期问题）
            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            ms.Position = 0;

            list.Add(new Icon(ms));
        }

        return list.ToArray();
    }

    private static readonly Icon[] _icons = LoadIcons();
    public static Icon PickIcon()
    {
        if (_icons.Length == 0)
        {
            return SystemIcons.Application;
        }

        return _icons[_rand.Next(_icons.Length)];
    }
}

// 居中Label
public static class CenterLabel
{
    public static void AddCenterLabel(this Control parent, string text)
    {
        var label = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Text = text,
            ForeColor = Color.White,
            BackColor = Color.Transparent
        };

        parent.Controls.Add(label);
    }
}

public class SpiralWindowLayout
{
    private List<Form> forms = new List<Form>();

    private Point center;
    private int step = 0;           // 第几个窗口

    public SpiralWindowLayout()
    {
        // 以主屏幕中心为基准
        Rectangle area = Screen.PrimaryScreen.WorkingArea;
        center = new Point(area.Left + area.Width / 2,
                           area.Top + area.Height / 2);
    }

    public void Add(Form form)
    {
        forms.Add(form);

        PositionForm(form, step);

        step++;
    }
    private static readonly Random _rand = new Random();

    private void PositionForm(Form form, int index)
    {

        form.StartPosition = FormStartPosition.Manual;

        // 获取当前屏幕（多显示器支持）
        Screen screen = Screen.FromControl(form);
        Rectangle area = screen.WorkingArea;
        if (index == 0)
        {
            // 第一个窗口：居中
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(
                center.X - form.Width / 2,
                center.Y - form.Height / 2);
            return; 
        }

        // 计算随机范围（保证不会超出屏幕）
        int maxX = area.Right - form.Width;
        int maxY = area.Bottom - form.Height;

        int xRand = _rand.Next(area.Left, maxX);
        int yRand = _rand.Next(area.Top, maxY);

        form.Location = new Point(xRand, yRand);
    }
}