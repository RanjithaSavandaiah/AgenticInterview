using System.ComponentModel.DataAnnotations;

namespace AgenticInterview.AgenticSystem.Demo;

public sealed class DemoOptions
{
    public const string SectionName = "Demo";

    /// <summary>How long the scripted model "thinks" per call. Without a pause nobody could follow the demo.</summary>
    [Range(typeof(TimeSpan), "00:00:00", "00:00:10")]
    public TimeSpan ThinkingTime { get; init; } = TimeSpan.FromMilliseconds(700);
}
