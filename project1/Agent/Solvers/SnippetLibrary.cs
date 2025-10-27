using System.Collections.Generic;
using System.Text;

namespace project1.Agent.Solvers
{
    internal static class SnippetLibrary
    {
        public static string DefaultTemplate =>
            "public static T Solve<T>(T input)\n" +
            "{\n" +
            "    // 1. Validate input\n" +
            "    // 2. Implement algorithm\n" +
            "    // 3. Return result\n" +
            "}";

        public static IReadOnlyDictionary<string, string> Build()
        {
            return new Dictionary<string, string>
            {
                {
                    "fibonacci sequence",
                    FormatSnippet(
                        "Compute the nth Fibonacci number",
                        "Use dynamic programming to cache previous values and avoid exponential recursion.",
                        "int Fibonacci(int n)\n{\n    if (n <= 1)\n    {\n        return n;\n    }\n\n    int prev = 0;\n    int curr = 1;\n    for (int i = 2; i <= n; i++)\n    {\n        int next = prev + curr;\n        prev = curr;\n        curr = next;\n    }\n\n    return curr;\n}")
                },
                {
                    "linked list cycle",
                    FormatSnippet(
                        "Detect a cycle in a linked list",
                        "Use Floyd's tortoise and hare algorithm which runs in O(n) time and O(1) space.",
                        "bool HasCycle(ListNode head)\n{\n    if (head == null)\n    {\n        return false;\n    }\n\n    ListNode slow = head;\n    ListNode fast = head;\n\n    while (fast?.Next != null)\n    {\n        slow = slow.Next;\n        fast = fast.Next.Next;\n\n        if (slow == fast)\n        {\n            return true;\n        }\n    }\n\n    return false;\n}\n\nclass ListNode\n{\n    public int Value { get; set; }\n    public ListNode? Next { get; set; }\n}")
                },
                {
                    "binary tree traversal",
                    FormatSnippet(
                        "Traverse a binary tree in-order",
                        "Use a recursive traversal or an explicit stack to avoid recursion limits.",
                        "IList<int> InOrder(TreeNode? root)\n{\n    var result = new List<int>();\n    Traverse(root, result);\n    return result;\n}\n\nvoid Traverse(TreeNode? node, IList<int> output)\n{\n    if (node == null)\n    {\n        return;\n    }\n\n    Traverse(node.Left, output);\n    output.Add(node.Value);\n    Traverse(node.Right, output);\n}\n\nclass TreeNode\n{\n    public int Value { get; set; }\n    public TreeNode? Left { get; set; }\n    public TreeNode? Right { get; set; }\n}")
                },
                {
                    "reverse string",
                    FormatSnippet(
                        "Reverse a string",
                        "Two-pointer swapping works in-place and runs in O(n) time.",
                        "string Reverse(string value)\n{\n    var buffer = value.ToCharArray();\n    int left = 0;\n    int right = buffer.Length - 1;\n\n    while (left < right)\n    {\n        (buffer[left], buffer[right]) = (buffer[right], buffer[left]);\n        left++;\n        right--;\n    }\n\n    return new string(buffer);\n}")
                },
                {
                    "palindrome number",
                    FormatSnippet(
                        "Determine whether a number is a palindrome",
                        "Compare the original number to its reversed counterpart without converting to a string.",
                        "bool IsPalindrome(int number)\n{\n    if (number < 0)\n    {\n        return false;\n    }\n\n    int original = number;\n    int reversed = 0;\n\n    while (number > 0)\n    {\n        int digit = number % 10;\n        reversed = reversed * 10 + digit;\n        number /= 10;\n    }\n\n    return original == reversed;\n}")
                }
            };
        }

        private static string FormatSnippet(string title, string insight, string code)
        {
            var builder = new StringBuilder();
            builder.AppendLine(title);
            builder.AppendLine(insight);
            builder.AppendLine();
            builder.AppendLine("```c#");
            builder.AppendLine(code);
            builder.AppendLine("```");
            return builder.ToString();
        }
    }
}
