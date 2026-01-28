using JournalApp.Models;
using JEntry = JournalApp.Models.Entry;

namespace JournalApp.Services
{
    /// <summary>
    /// Service for calculating analytics and statistics
    /// </summary>
    public class AnalyticsService
    {
        private readonly DatabaseService _databaseService;

        public AnalyticsService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        /// <summary>
        /// Calculate comprehensive analytics for given date range
        /// </summary>
        public async Task<Analytics> CalculateAnalyticsAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var analytics = new Analytics();

            // Default to all time if no dates specified
            var entries = startDate.HasValue && endDate.HasValue
                ? await _databaseService.GetEntriesByDateRangeAsync(startDate.Value, endDate.Value)
                : await _databaseService.GetEntriesAsync();

            if (!entries.Any())
                return analytics;

            // General stats
            analytics.TotalEntries = entries.Count;
            analytics.FirstEntryDate = entries.Min(e => e.EntryDate);
            analytics.LastEntryDate = entries.Max(e => e.EntryDate);

            // Calculate streaks
            CalculateStreaks(entries, analytics);

            // Mood analytics
            CalculateMoodAnalytics(entries, analytics);

            // Tag analytics
            CalculateTagAnalytics(entries, analytics);

            // Word count analytics
            CalculateWordCountAnalytics(entries, analytics);

            return analytics;
        }

        /// <summary>
        /// Calculate daily streaks, longest streak, and missed days
        /// </summary>
        private void CalculateStreaks(List<JEntry> entries, Analytics analytics)
        {
            if (!entries.Any())
            {
                analytics.CurrentStreak = 0;
                analytics.LongestStreak = 0;
                analytics.MissedDays = 0;
                return;
            }

            var sortedDates = entries.Select(e => e.EntryDate.Date).OrderBy(d => d).Distinct().ToList();
            
            // Calculate current streak
            var today = DateTime.Today;
            var currentStreak = 0;
            var checkDate = today;
            
            while (sortedDates.Contains(checkDate) || (checkDate == today && !sortedDates.Contains(checkDate)))
            {
                if (sortedDates.Contains(checkDate))
                {
                    currentStreak++;
                }
                else if (checkDate == today)
                {
                    // Today doesn't have an entry yet, but we're checking
                }
                else
                {
                    break;
                }
                checkDate = checkDate.AddDays(-1);
            }
            
            analytics.CurrentStreak = currentStreak;

            // Calculate longest streak
            var longestStreak = 0;
            var tempStreak = 1;
            
            for (int i = 1; i < sortedDates.Count; i++)
            {
                if ((sortedDates[i] - sortedDates[i - 1]).Days == 1)
                {
                    tempStreak++;
                }
                else
                {
                    longestStreak = Math.Max(longestStreak, tempStreak);
                    tempStreak = 1;
                }
            }
            longestStreak = Math.Max(longestStreak, tempStreak);
            analytics.LongestStreak = longestStreak;

            // Calculate missed days (between first and last entry)
            if (sortedDates.Count > 1)
            {
                var totalDays = (sortedDates.Last() - sortedDates.First()).Days + 1;
                analytics.MissedDays = totalDays - sortedDates.Count;
            }
            else
            {
                analytics.MissedDays = 0;
            }
        }

        /// <summary>
        /// Calculate mood distribution and most frequent mood
        /// </summary>
        private void CalculateMoodAnalytics(List<JEntry> entries, Analytics analytics)
        {
            // Mood distribution by category
            var moodCounts = new Dictionary<MoodCategory, int>
            {
                { MoodCategory.Positive, 0 },
                { MoodCategory.Neutral, 0 },
                { MoodCategory.Negative, 0 }
            };

            var allMoods = new List<string>();

            foreach (var entry in entries)
            {
                // Count primary mood
                var primaryCategory = MoodData.GetMoodCategory(entry.PrimaryMood);
                moodCounts[primaryCategory]++;
                allMoods.Add(entry.PrimaryMood);

                // Count secondary moods
                if (!string.IsNullOrEmpty(entry.SecondaryMood1))
                {
                    var secondaryCategory1 = MoodData.GetMoodCategory(entry.SecondaryMood1);
                    moodCounts[secondaryCategory1]++;
                    allMoods.Add(entry.SecondaryMood1);
                }

                if (!string.IsNullOrEmpty(entry.SecondaryMood2))
                {
                    var secondaryCategory2 = MoodData.GetMoodCategory(entry.SecondaryMood2);
                    moodCounts[secondaryCategory2]++;
                    allMoods.Add(entry.SecondaryMood2);
                }
            }

            analytics.MoodDistribution = moodCounts;

            // Calculate percentages
            var totalMoods = moodCounts.Values.Sum();
            analytics.MoodPercentage = moodCounts.ToDictionary(
                kvp => kvp.Key,
                kvp => totalMoods > 0 ? (kvp.Value * 100.0 / totalMoods) : 0
            );

            // Most frequent mood
            if (allMoods.Any())
            {
                var moodFrequency = allMoods
                    .GroupBy(m => m)
                    .OrderByDescending(g => g.Count())
                    .First();
                
                analytics.MostFrequentMood = moodFrequency.Key;
                analytics.MostFrequentMoodCount = moodFrequency.Count();
            }
        }

        /// <summary>
        /// Calculate tag frequency and category breakdown
        /// </summary>
        private void CalculateTagAnalytics(List<JEntry> entries, Analytics analytics)
        {
            // Tag frequency
            var allTags = entries.SelectMany(e => e.TagList).ToList();
            
            analytics.TagFrequency = allTags
                .GroupBy(t => t)
                .ToDictionary(g => g.Key, g => g.Count());

            // Top tags
            var totalTags = allTags.Count;
            analytics.TopTags = analytics.TagFrequency
                .OrderByDescending(kvp => kvp.Value)
                .Take(10)
                .Select(kvp => new TagData
                {
                    Tag = kvp.Key,
                    Count = kvp.Value,
                    Percentage = totalTags > 0 ? (kvp.Value * 100.0 / totalTags) : 0
                })
                .ToList();

            // Category breakdown
            var categoryGroups = allTags
                .GroupBy(t => TagsData.GetTagCategory(t))
                .ToDictionary(g => g.Key, g => g.Count());

            analytics.CategoryBreakdown = categoryGroups;

            // Category percentages
            analytics.CategoryPercentage = categoryGroups.ToDictionary(
                kvp => kvp.Key,
                kvp => totalTags > 0 ? (kvp.Value * 100.0 / totalTags) : 0
            );
        }

        /// <summary>
        /// Calculate word count statistics and trends
        /// </summary>
        private void CalculateWordCountAnalytics(List<JEntry> entries, Analytics analytics)
        {
            if (!entries.Any()) return;

            // Total and average word count
            analytics.TotalWordCount = entries.Sum(e => e.WordCount);
            analytics.AverageWordCount = entries.Average(e => e.WordCount);

            // Word count trend (by date)
            analytics.WordCountTrend = entries
                .GroupBy(e => e.EntryDate.Date)
                .ToDictionary(
                    g => g.Key,
                    g => (int)g.Average(e => e.WordCount)
                );
        }

        /// <summary>
        /// Get mood chart data for visualization
        /// </summary>
        public List<ChartData> GetMoodChartData(Analytics analytics)
        {
            var colors = new Dictionary<MoodCategory, string>
            {
                { MoodCategory.Positive, "#4ade80" },  // Green
                { MoodCategory.Neutral, "#fbbf24" },   // Yellow
                { MoodCategory.Negative, "#f87171" }   // Red
            };

            return analytics.MoodDistribution
                .Select(kvp => new ChartData
                {
                    Label = kvp.Key.ToString(),
                    Value = kvp.Value,
                    Percentage = analytics.MoodPercentage[kvp.Key],
                    Color = colors[kvp.Key]
                })
                .OrderByDescending(cd => cd.Value)
                .ToList();
        }

        /// <summary>
        /// Get tag chart data for visualization
        /// </summary>
        public List<ChartData> GetTagChartData(Analytics analytics, int topCount = 10)
        {
            var colors = new[] { "#3b82f6", "#8b5cf6", "#ec4899", "#f59e0b", "#10b981", 
                                "#6366f1", "#14b8a6", "#f43f5e", "#06b6d4", "#84cc16" };

            return analytics.TopTags
                .Take(topCount)
                .Select((tag, index) => new ChartData
                {
                    Label = tag.Tag,
                    Value = tag.Count,
                    Percentage = tag.Percentage,
                    Color = colors[index % colors.Length]
                })
                .ToList();
        }
    }
}
