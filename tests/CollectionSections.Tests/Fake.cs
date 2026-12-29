using System.Reflection;

namespace CollectionSections.Tests;

/// <summary>A Jellyfin interface that answers only the calls a test names, and throws on any other.</summary>
public class Fake<T> : DispatchProxy
    where T : class
{
    private readonly Dictionary<string, Func<object?[], object?>> _answers = new(StringComparer.Ordinal);

    /// <summary>Makes a fake.</summary>
    /// <param name="answers">Method names and what each returns, given its arguments.</param>
    /// <returns>The fake.</returns>
    public static T With(params (string Method, Func<object?[], object?> Answer)[] answers)
    {
        var proxy = Create<T, Fake<T>>();
        foreach (var (method, answer) in answers)
        {
            ((Fake<T>)(object)proxy)._answers.Add(method, answer);
        }

        return proxy;
    }

    /// <inheritdoc />
    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        => _answers.TryGetValue(targetMethod!.Name, out var answer)
            ? answer(args ?? [])
            : throw new InvalidOperationException($"{typeof(T).Name}.{targetMethod.Name}: a call the test didn't expect");
}
