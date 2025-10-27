using System;
using System.Windows.Forms;
using project1.Agent.Solvers;
using project1.Agent.Speech;
using project1.Agent.UI;

namespace project1.Agent
{
    /// <summary>
    /// Bootstraps the stealth interview assistant by wiring together the
    /// overlay UI, the passive speech listener and the lightweight
    /// programming helper module.
    /// </summary>
    internal sealed class InterviewSupportAgent : IDisposable
    {
        private readonly SpeechListener _speechListener;
        private readonly CodingAssistant _codingAssistant;
        private readonly InterviewAgentForm _form;

        public InterviewSupportAgent()
        {
            _speechListener = new SpeechListener();
            _codingAssistant = new CodingAssistant();
            _form = new InterviewAgentForm(_speechListener, _codingAssistant);
        }

        /// <summary>
        /// Starts the Windows Forms message loop and displays the stealth overlay.
        /// </summary>
        public void Run()
        {
            _speechListener.Start();
            Application.Run(_form);
        }

        public void Dispose()
        {
            _speechListener.Dispose();
            _form.Dispose();
        }
    }
}
