using System.Collections.Generic;

namespace SimplyScalable.Core.Models;

public class InterviewQuestionAnalysis
{
    public string SuggestedAnswer { get; set; } = string.Empty;

    public List<string> KeyPoints { get; set; } = new();

    public List<string> FollowUpTopics { get; set; } = new();

    public string Difficulty { get; set; } = string.Empty;
}
