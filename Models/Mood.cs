namespace JournalApp.Models
{
    /// <summary>
    /// Mood categories (Positive, Neutral, Negative)
    /// </summary>
    public enum MoodCategory
    {
        Positive,
        Neutral,
        Negative
    }

    /// <summary>
    /// Represents a mood with name and category
    /// </summary>
    public class Mood
    {
        public string Name { get; set; } = string.Empty;
        public MoodCategory Category { get; set; }

        public Mood(string name, MoodCategory category)
        {
            Name = name;
            Category = category;
        }
    }

    /// <summary>
    /// Static class containing all available moods organized by category
    /// </summary>
    public static class MoodData
    {
        public static readonly List<Mood> PositiveMoods = new()
        {
            new Mood("Happy", MoodCategory.Positive),
            new Mood("Excited", MoodCategory.Positive),
            new Mood("Relaxed", MoodCategory.Positive),
            new Mood("Grateful", MoodCategory.Positive),
            new Mood("Confident", MoodCategory.Positive)
        };

        public static readonly List<Mood> NeutralMoods = new()
        {
            new Mood("Calm", MoodCategory.Neutral),
            new Mood("Thoughtful", MoodCategory.Neutral),
            new Mood("Curious", MoodCategory.Neutral),
            new Mood("Nostalgic", MoodCategory.Neutral),
            new Mood("Bored", MoodCategory.Neutral)
        };

        public static readonly List<Mood> NegativeMoods = new()
        {
            new Mood("Sad", MoodCategory.Negative),
            new Mood("Angry", MoodCategory.Negative),
            new Mood("Stressed", MoodCategory.Negative),
            new Mood("Lonely", MoodCategory.Negative),
            new Mood("Anxious", MoodCategory.Negative)
        };

        public static List<Mood> AllMoods
        {
            get
            {
                var moods = new List<Mood>();
                moods.AddRange(PositiveMoods);
                moods.AddRange(NeutralMoods);
                moods.AddRange(NegativeMoods);
                return moods;
            }
        }

        public static MoodCategory GetMoodCategory(string moodName)
        {
            var mood = AllMoods.FirstOrDefault(m => m.Name.Equals(moodName, StringComparison.OrdinalIgnoreCase));
            return mood?.Category ?? MoodCategory.Neutral;
        }
    }
}
