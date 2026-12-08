using System.Reflection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;

namespace MyLab.Log.Logging;

static class LoggerFilterLevelSelector
{
    const char WildcardChar = '*';

    static readonly string ConsoleProviderName = typeof(ConsoleLoggerProvider).FullName!;
    static readonly string? ConsoleProviderAlias = typeof(ConsoleLoggerProvider)
        .GetCustomAttribute<ProviderAliasAttribute>()?.Alias;

    public static LogLevel Select(LoggerFilterOptions options, string category)
        => Select(options, category, ConsoleProviderName, ConsoleProviderAlias);

    public static LogLevel Select(
        LoggerFilterOptions options,
        string category,
        string providerName,
        string? providerAlias)
    {
        LoggerFilterRule? current = null;

        foreach (var rule in options.Rules)
        {
            if (IsBetter(rule, current, providerName, category)
                || (providerAlias != null && IsBetter(rule, current, providerAlias, category)))
            {
                current = rule;
            }
        }

        return current?.LogLevel ?? options.MinLevel;
    }

    static bool IsBetter(LoggerFilterRule rule, LoggerFilterRule? current, string provider, string category)
    {
        if (rule.ProviderName != null &&
            !rule.ProviderName.Equals(provider, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var categoryName = rule.CategoryName;
        if (categoryName != null)
        {
            var wildcardIndex = categoryName.IndexOf(WildcardChar);
            if (wildcardIndex != -1 && categoryName.IndexOf(WildcardChar, wildcardIndex + 1) != -1)
                throw new InvalidOperationException("A logging category rule can contain only one wildcard.");

            var prefix = wildcardIndex == -1
                ? categoryName.AsSpan()
                : categoryName.AsSpan(0, wildcardIndex);
            var suffix = wildcardIndex == -1
                ? ReadOnlySpan<char>.Empty
                : categoryName.AsSpan(wildcardIndex + 1);

            if (!category.AsSpan().StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ||
                !category.AsSpan().EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        if (current?.ProviderName != null)
        {
            if (rule.ProviderName == null)
                return false;
        }
        else if (rule.ProviderName != null)
        {
            return true;
        }

        if (current?.CategoryName != null)
        {
            if (rule.CategoryName == null)
                return false;

            if (current.CategoryName.Length > rule.CategoryName.Length)
                return false;
        }

        return true;
    }
}
