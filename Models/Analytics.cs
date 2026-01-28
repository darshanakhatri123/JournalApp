namespace JournalApp.Models
{
    /// <summary>
    /// Contains analytics and statistics for journal entries
    /// </summary>
    public class Analytics
    {
        // Streak Information
        public int CurrentStreak { get; set; }
        public int LongestStreak { get; set; }
        public int MissedDays { get; set; }

        // Mood Analytics
        public Dictionary<MoodCategory, int> MoodDistribution { get; set; } = new();
        public Dictionary<MoodCategory, double> MoodPercentage { get; set; } = new();
        public string MostFrequentMood { get; set; } = string.Empty;
        public int MostFrequentMoodCount { get; set; }

        // Tag Analytics
        public Dictionary<string, int> TagFrequency { get; set; } = new();
        public List<TagData> TopTags { get; set; } = new();
        public Dictionary<string, int> CategoryBreakdown { get; set; } = new();
        public Dictionary<string, double> CategoryPercentage { get; set; } = new();

        // Writing Analytics
        public double AverageWordCount { get; set; }
        public int TotalWordCount { get; set; }
        public Dictionary<DateTime, int> WordCountTrend { get; set; } = new();

        // General Stats
        public int TotalEntries { get; set; }
        public DateTime? FirstEntryDate { get; set; }
        public DateTime? LastEntryDate { get; set; }
    }

    /// <summary>
    /// Represents tag data with frequency information
    /// </summary>
    public class TagData
    {
        public string Tag { get; set; } = string.Empty;
        public int Count { get; set; }
        public double Percentage { get; set; }
    }

    /// <summary>
    /// Data for charts and visualizations
    /// </summary>
    public class ChartData
    {
        public string Label { get; set; } = string.Empty;
        public int Value { get; set; }
        public double Percentage { get; set; }
        public string Color { get; set; } = "#000000";
    }
}
