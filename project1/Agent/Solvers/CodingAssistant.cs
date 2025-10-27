using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace project1.Agent.Solvers
{
    /// <summary>
    /// A pragmatic, self-contained knowledge base capable of answering common
    /// interview-style programming prompts without relying on network calls.
    /// </summary>
    internal sealed class CodingAssistant
    {
        private readonly IReadOnlyDictionary<string, string> _snippets;

        public CodingAssistant()
        {
            _snippets = SnippetLibrary.Build();
        }

        public string GenerateResponse(string interviewerPrompt)
        {
            if (string.IsNullOrWhiteSpace(interviewerPrompt))
            {
                return string.Empty;
            }

            var normalizedPrompt = interviewerPrompt.ToLowerInvariant();
            var match = _snippets
                .OrderByDescending(pair => Score(normalizedPrompt, pair.Key))
                .FirstOrDefault(pair => Score(normalizedPrompt, pair.Key) > 0.4);

            if (!match.Equals(default(KeyValuePair<string, string>)))
            {
                return match.Value;
            }

            var builder = new StringBuilder();
            builder.AppendLine("Let's break down the request step by step:");
            builder.AppendLine("1. Restate the problem in your own words to confirm understanding.");
            builder.AppendLine("2. Consider brute-force and optimized strategies; articulate trade-offs.");
            builder.AppendLine("3. Write clean, well-tested code with a quick complexity analysis.");
            builder.AppendLine();
            builder.AppendLine("You can start with this reusable template in C#:\n" + SnippetLibrary.DefaultTemplate);
            return builder.ToString();
        }

        private static double Score(string normalizedPrompt, string keyword)
        {
            if (normalizedPrompt.Contains(keyword))
            {
                return 1.0;
            }

            var keywordTokens = keyword.Split(' ');
            var hits = keywordTokens.Count(token => normalizedPrompt.Contains(token));
            return hits / (double)keywordTokens.Length;
        }
    }
}
