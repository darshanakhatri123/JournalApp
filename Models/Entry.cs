using SQLite;

namespace JournalApp.Models
{
    /// <summary>
    /// Represents a journal entry with rich text content, moods, tags, and metadata
    /// </summary>
    public class Entry
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        /// <summary>
        /// Title of the journal entry
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Rich text/Markdown content of the entry
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// Date of the entry (used for one entry per day constraint)
        /// </summary>
        public DateTime EntryDate { get; set; }

        /// <summary>
        /// System-generated timestamp when entry was created
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// System-generated timestamp when entry was last updated
        /// </summary>
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Primary mood (Required) - one main mood
        /// </summary>
        public string PrimaryMood { get; set; } = string.Empty;

        /// <summary>
        /// Secondary mood 1 (Optional)
        /// </summary>
        public string? SecondaryMood1 { get; set; }

        /// <summary>
        /// Secondary mood 2 (Optional)
        /// </summary>
        public string? SecondaryMood2 { get; set; }

        /// <summary>
        /// Category for organizing entries
        /// </summary>
        public string? Category { get; set; }

        /// <summary>
        /// Comma-separated tags
        /// </summary>
        public string Tags { get; set; } = string.Empty;

        /// <summary>
        /// Word count of the entry
        /// </summary>
        public int WordCount { get; set; }

        /// <summary>
        /// Get tags as a list
        /// </summary>
        [Ignore]
        public List<string> TagList
        {
            get => string.IsNullOrEmpty(Tags) ? new List<string>() : Tags.Split(',').Select(t => t.Trim()).ToList();
            set => Tags = string.Join(",", value);
        }

        /// <summary>
        /// Get all moods (primary + secondary)
        /// </summary>
        [Ignore]
        public List<string> AllMoods
        {
            get
            {
                var moods = new List<string> { PrimaryMood };
                if (!string.IsNullOrEmpty(SecondaryMood1)) moods.Add(SecondaryMood1);
                if (!string.IsNullOrEmpty(SecondaryMood2)) moods.Add(SecondaryMood2);
                return moods;
            }
        }
    }
}
