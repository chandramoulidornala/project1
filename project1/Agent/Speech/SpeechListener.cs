using System;
using System.Globalization;
using System.Speech.Recognition;

namespace project1.Agent.Speech
{
    /// <summary>
    /// Thin wrapper around <see cref="SpeechRecognitionEngine"/> that publishes
    /// short transcripts of interviewer questions. The listener stays dormant
    /// when speech APIs are not available (e.g. during automated tests).
    /// </summary>
    internal sealed class SpeechListener : IDisposable
    {
        private readonly SpeechRecognitionEngine? _engine;
        private bool _isRunning;

        public event EventHandler<SpeechTranscriptEventArgs>? TranscriptAvailable;

        public SpeechListener()
        {
            try
            {
                _engine = new SpeechRecognitionEngine(new CultureInfo("en-US"));
                _engine.SetInputToDefaultAudioDevice();
                _engine.LoadGrammar(new DictationGrammar());
                _engine.SpeechRecognized += HandleSpeechRecognized;
            }
            catch (Exception)
            {
                // Speech APIs are optional; the overlay still works without them.
                _engine = null;
            }
        }

        public void Start()
        {
            if (_engine == null || _isRunning)
            {
                return;
            }

            _engine.RecognizeAsync(RecognizeMode.Multiple);
            _isRunning = true;
        }

        public void Stop()
        {
            if (_engine == null || !_isRunning)
            {
                return;
            }

            _engine.RecognizeAsyncCancel();
            _engine.RecognizeAsyncStop();
            _isRunning = false;
        }

        private void HandleSpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(e.Result?.Text))
            {
                return;
            }

            TranscriptAvailable?.Invoke(this, new SpeechTranscriptEventArgs(e.Result.Text, e.Result.Confidence));
        }

        public void Dispose()
        {
            Stop();
            if (_engine != null)
            {
                _engine.SpeechRecognized -= HandleSpeechRecognized;
                _engine.Dispose();
            }
        }
    }
}
