using System;
using System.Windows.Forms;
using project1.Agent;

namespace project1
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using var agent = new InterviewSupportAgent();
            agent.Run();
        }
    }
}
