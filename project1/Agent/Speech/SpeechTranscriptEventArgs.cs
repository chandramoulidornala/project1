using System;

namespace project1.Agent.Speech
{
    internal sealed class SpeechTranscriptEventArgs : EventArgs
    {
        public SpeechTranscriptEventArgs(string text, double confidence)
        {
            Text = text;
            Confidence = confidence;
        }

        public string Text { get; }

        public double Confidence { get; }
    }
}
