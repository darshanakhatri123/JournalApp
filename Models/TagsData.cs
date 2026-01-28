namespace JournalApp.Models
{
    /// <summary>
    /// Contains pre-defined tags organized by categories
    /// </summary>
    public static class TagsData
    {
        public static readonly List<string> WorkTags = new()
        {
            "Work", "Career", "Studies", "Projects", "Planning"
        };

        public static readonly List<string> RelationshipTags = new()
        {
            "Family", "Friends", "Relationships", "Parenting"
        };

        public static readonly List<string> HealthTags = new()
        {
            "Health", "Fitness", "Exercise", "Meditation", "Yoga", "Self-care"
        };

        public static readonly List<string> PersonalTags = new()
        {
            "Personal Growth", "Hobbies", "Reading", "Writing", 
            "Cooking", "Music", "Shopping", "Reflection"
        };

        public static readonly List<string> LifestyleTags = new()
        {
            "Travel", "Nature", "Finance", "Spirituality"
        };

        public static readonly List<string> EventTags = new()
        {
            "Birthday", "Holiday", "Vacation", "Celebration"
        };

        /// <summary>
        /// Get all predefined tags
        /// </summary>
        public static List<string> AllTags
        {
            get
            {
                var tags = new List<string>();
                tags.AddRange(WorkTags);
                tags.AddRange(RelationshipTags);
                tags.AddRange(HealthTags);
                tags.AddRange(PersonalTags);
                tags.AddRange(LifestyleTags);
                tags.AddRange(EventTags);
                return tags.Distinct().OrderBy(t => t).ToList();
            }
        }

        /// <summary>
        /// Get tag category
        /// </summary>
        public static string GetTagCategory(string tag)
        {
            if (WorkTags.Contains(tag)) return "Work & Education";
            if (RelationshipTags.Contains(tag)) return "Relationships";
            if (HealthTags.Contains(tag)) return "Health & Wellness";
            if (PersonalTags.Contains(tag)) return "Personal";
            if (LifestyleTags.Contains(tag)) return "Lifestyle";
            if (EventTags.Contains(tag)) return "Events";
            return "Custom";
        }
    }
}
