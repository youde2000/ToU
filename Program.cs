using Timer = System.Windows.Forms.Timer;

namespace WinFormsApp2
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.Run(new MyAppContext());
        }
    }

    public class MyAppContext : ApplicationContext
    {
        private SpiralWindowLayout layout = new SpiralWindowLayout();
        private Form1 mainForm;

        private int index = 1;
        private int maxCount = 100;
        private Timer timer;

        public MyAppContext()
        {
            timer = new Timer();
            timer.Interval = 100; // 每个窗口弹出的间隔
            timer.Tick += OnTick;
            timer.Start();
        }

        private void OnTick(object sender, EventArgs e)
        {
            if (index > maxCount)
            {
                timer.Stop();
                return;
            }

            var form = new Form1();

            layout.Add(form);

            if (index == 1)
            {
                mainForm = form;
                mainForm.FormClosed += (s, e) => Application.Exit();
            }

            form.Show();

            index++;
        }
    }
}
