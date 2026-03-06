using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public static class DialogueConditionEvaluator
{
    public static bool Evaluate(string condition)
    {
        if (string.IsNullOrWhiteSpace(condition))
            return true;

        try
        {
            string resolvedCondition = ResolveFunctions(condition);
            bool result = EvaluateExpression(resolvedCondition);
            return result;
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to evaluate condition '{condition}': {e.Message}");
            return false;
        }
    }

    private static string ResolveFunctions(string condition)
    {
        var functionPattern = new Regex(@"(\w+)\(([^)]*)\)");

        int maxIterations = 100;
        int iterations = 0;

        while (functionPattern.IsMatch(condition) && iterations < maxIterations)
        {
            condition = functionPattern.Replace(condition, match =>
            {
                string functionName = match.Groups[1].Value;
                string arguments = match.Groups[2].Value;

                var action = new DialogueAction
                {
                    command = functionName,
                    input = new List<string>()
                };

                if (!string.IsNullOrWhiteSpace(arguments))
                {
                    var args = arguments.Split(',');
                    foreach (var arg in args)
                    {
                        action.input.Add(arg.Trim());
                    }
                }

                string result = DialogueActions.Instance.ExecuteAction(action);
                return $"#{result}#";
            }, 1);

            iterations++;
        }

        return condition;
    }

    private static bool EvaluateExpression(string expression)
    {
        expression = expression.Trim();

        // Remove outer parentheses if they wrap the entire expression
        while (expression.StartsWith("(") && expression.EndsWith(")") && IsMatchingParentheses(expression, 0))
        {
            expression = expression.Substring(1, expression.Length - 2).Trim();
        }

        // Handle negation - only negate the immediate next term
        if (expression.StartsWith("!"))
        {
            string innerExpression = expression.Substring(1).Trim();

            // If what follows is parenthesized, negate just that
            if (innerExpression.StartsWith("("))
            {
                int closeIndex = FindMatchingCloseParen(innerExpression, 0);
                if (closeIndex != -1)
                {
                    string negatedPart = innerExpression.Substring(1, closeIndex - 1);
                    bool negatedResult = !EvaluateExpression(negatedPart);

                    // Check if there's more after the negated part
                    if (closeIndex + 1 < innerExpression.Length)
                    {
                        string remaining = innerExpression.Substring(closeIndex + 1).Trim();
                        // Reconstruct with the negated result
                        string reconstructed = negatedResult.ToString().ToLower() + remaining;
                        return EvaluateExpression(reconstructed);
                    }

                    return negatedResult;
                }
            }
            else
            {
                // Negate just the next comparison/term
                int nextOpIndex = FindNextTopLevelOperator(innerExpression);
                if (nextOpIndex != -1)
                {
                    string termToNegate = innerExpression.Substring(0, nextOpIndex).Trim();
                    string remaining = innerExpression.Substring(nextOpIndex).Trim();
                    bool negatedResult = !EvaluateExpression(termToNegate);
                    string reconstructed = negatedResult.ToString().ToLower() + " " + remaining;
                    return EvaluateExpression(reconstructed);
                }
                else
                {
                    // Negate the entire remaining expression
                    return !EvaluateExpression(innerExpression);
                }
            }
        }

        // Check for || (lowest precedence, check first)
        if (ContainsOperatorAtTopLevel(expression, "||"))
        {
            var parts = SplitByOperator(expression, "||");
            foreach (var part in parts)
            {
                if (EvaluateExpression(part))
                    return true;
            }
            return false;
        }

        // Check for && (higher precedence)
        if (ContainsOperatorAtTopLevel(expression, "&&"))
        {
            var parts = SplitByOperator(expression, "&&");
            foreach (var part in parts)
            {
                if (!EvaluateExpression(part))
                    return false;
            }
            return true;
        }

        return EvaluateComparison(expression);
    }

    private static int FindNextTopLevelOperator(string expression)
    {
        int parenthesesDepth = 0;

        for (int i = 0; i < expression.Length - 1; i++)
        {
            if (expression[i] == '(')
                parenthesesDepth++;
            else if (expression[i] == ')')
                parenthesesDepth--;
            else if (parenthesesDepth == 0)
            {
                // Check for && or ||
                if (i < expression.Length - 1)
                {
                    string twoChar = expression.Substring(i, 2);
                    if (twoChar == "&&" || twoChar == "||")
                        return i;
                }
            }
        }

        return -1;
    }

    private static int FindMatchingCloseParen(string expression, int openIndex)
    {
        if (openIndex >= expression.Length || expression[openIndex] != '(')
            return -1;

        int depth = 0;
        for (int i = openIndex; i < expression.Length; i++)
        {
            if (expression[i] == '(')
                depth++;
            else if (expression[i] == ')')
            {
                depth--;
                if (depth == 0)
                    return i;
            }
        }
        return -1;
    }

    private static bool IsMatchingParentheses(string expression, int startIndex)
    {
        if (startIndex >= expression.Length || expression[startIndex] != '(')
            return false;

        int depth = 0;
        for (int i = startIndex; i < expression.Length; i++)
        {
            if (expression[i] == '(')
                depth++;
            else if (expression[i] == ')')
            {
                depth--;
                if (depth == 0)
                    return i == expression.Length - 1;
            }
        }
        return false;
    }

    private static bool ContainsOperatorAtTopLevel(string expression, string op)
    {
        int parenthesesDepth = 0;
        for (int i = 0; i < expression.Length - op.Length + 1; i++)
        {
            if (expression[i] == '(')
                parenthesesDepth++;
            else if (expression[i] == ')')
                parenthesesDepth--;
            else if (parenthesesDepth == 0 && expression.Substring(i, op.Length) == op)
            {
                return true;
            }
        }
        return false;
    }

    private static List<string> SplitByOperator(string expression, string op)
    {
        var parts = new List<string>();
        int parenthesesDepth = 0;
        int lastSplit = 0;

        for (int i = 0; i < expression.Length; i++)
        {
            if (expression[i] == '(')
                parenthesesDepth++;
            else if (expression[i] == ')')
                parenthesesDepth--;
            else if (parenthesesDepth == 0 && i <= expression.Length - op.Length)
            {
                if (expression.Substring(i, op.Length) == op)
                {
                    parts.Add(expression.Substring(lastSplit, i - lastSplit).Trim());
                    lastSplit = i + op.Length;
                    i += op.Length - 1;
                }
            }
        }

        parts.Add(expression.Substring(lastSplit).Trim());
        return parts;
    }

    private static bool EvaluateComparison(string expression)
    {
        expression = expression.Trim();

        string[] operators = { "==", "!=", ">=", "<=", ">", "<" };

        foreach (var op in operators)
        {
            int opIndex = expression.IndexOf(op);
            if (opIndex > 0)
            {
                string left = expression.Substring(0, opIndex).Trim();
                string right = expression.Substring(opIndex + op.Length).Trim();

                left = NormalizeValue(left);
                right = NormalizeValue(right);

                return CompareValues(left, right, op);
            }
        }

        string normalizedExpr = NormalizeValue(expression);
        if (bool.TryParse(normalizedExpr, out bool boolResult))
            return boolResult;

        Debug.LogWarning($"Could not evaluate expression: {expression}");
        return false;
    }

    private static string NormalizeValue(string value)
    {
        value = value.Trim();

        if (value.StartsWith("#") && value.EndsWith("#"))
        {
            return value.Substring(1, value.Length - 2);
        }

        return value;
    }

    private static bool CompareValues(string left, string right, string op)
    {
        bool leftIsNumber = double.TryParse(left, out double leftNum);
        bool rightIsNumber = double.TryParse(right, out double rightNum);

        if (leftIsNumber && rightIsNumber)
        {
            switch (op)
            {
                case "==": return Math.Abs(leftNum - rightNum) < 0.0001;
                case "!=": return Math.Abs(leftNum - rightNum) >= 0.0001;
                case ">": return leftNum > rightNum;
                case "<": return leftNum < rightNum;
                case ">=": return leftNum >= rightNum;
                case "<=": return leftNum <= rightNum;
            }
        }

        switch (op)
        {
            case "==": return left == right;
            case "!=": return left != right;
            default:
                Debug.LogWarning($"Cannot use operator {op} on non-numeric values: '{left}' and '{right}'");
                return false;
        }
    }
}