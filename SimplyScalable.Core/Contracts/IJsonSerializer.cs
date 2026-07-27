using System;

namespace SimplyScalable.Core.Contracts;

/// <summary>
/// Minimal JSON serialization abstraction for platform-level code that
/// may need to swap serialization implementations in the future.
/// Keep it intentionally small and dependency-free.
/// </summary>
public interface IJsonSerializer
{
    string Serialize<T>(T obj);

    T? Deserialize<T>(string json);
}
