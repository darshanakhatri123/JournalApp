using SQLite;
using JournalApp.Models;
using System.Security.Cryptography;
using System.Text;
using JEntry = JournalApp.Models.Entry;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace JournalApp.Services
{
    /// <summary>
    /// Service for managing SQLite database operations
    /// Handles CRUD operations for entries and user data
    /// </summary>
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;
        private const string DatabaseFilename = "JournalApp.db3";
        private static readonly object _lockObject = new object();
        private bool _initialized = false;

        //public DatabaseService()
        //{

        //    // Do not initialize here - wait for explicit initialization call
        //    // This prevents null reference errors during DI container setup
        //}

        /// Initialize the database. Call this after the MAUI app is fu
        /// <summary>lly initialized.
        /// </summary>
        public async Task InitializeAsync()
        {
            await InitializeDatabaseAsync();
        }

        private async Task InitializeDatabaseAsync()
        {
            if (_initialized) return;

            await Task.Run(() =>
            {
                lock (_lockObject)
                {
                    try
                    {
                        string appDataDir;

                        // Try to get MAUI app data directory
                        try
                        {
                            appDataDir = FileSystem.AppDataDirectory;
                        }
                        catch
                        {
                            // Fallback if FileSystem is not initialized yet
                            appDataDir = Path.Combine(
                                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                "JournalApp"
                            );
                        }

                        if (string.IsNullOrEmpty(appDataDir))
                        {
                            appDataDir = Path.Combine(
                                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                "JournalApp"
                            );
                        }

                        if (!Directory.Exists(appDataDir))
                        {
                            Directory.CreateDirectory(appDataDir);
                        }

                        var dbPath = Path.Combine(appDataDir, DatabaseFilename);
                        _database = new SQLiteAsyncConnection(dbPath);

                        // Create tables synchronously during init
                        _database.CreateTableAsync<JEntry>().GetAwaiter().GetResult();
                        _database.CreateTableAsync<User>().GetAwaiter().GetResult();

                        // Initialize default user if not exists
                        InitializeDefaultUserSync();

                        _initialized = true;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"InitializeDatabaseAsync error: {ex.Message}");
                        System.Diagnostics.Debug.WriteLine($"Stack: {ex.StackTrace}");
                        _database = null;
                        _initialized = false;
                    }
                }
            });
        }

        private void InitializeDatabase()
        {
            if (_initialized) return;

            lock (_lockObject)
            {
                try
                {
                    string appDataDir;

                    // Try to get MAUI app data directory
                    try
                    {
                        appDataDir = FileSystem.AppDataDirectory;
                    }
                    catch
                    {
                        // Fallback if FileSystem is not initialized yet
                        appDataDir = Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                            "JournalApp"
                        );
                    }

                    if (string.IsNullOrEmpty(appDataDir))
                    {
                        appDataDir = Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                            "JournalApp"
                        );
                    }

                    if (!Directory.Exists(appDataDir))
                    {
                        Directory.CreateDirectory(appDataDir);
                    }

                    var dbPath = Path.Combine(appDataDir, DatabaseFilename);
                    _database = new SQLiteAsyncConnection(dbPath);

                    // Create tables synchronously during init
                    _database.CreateTableAsync<JEntry>().GetAwaiter().GetResult();
                    _database.CreateTableAsync<User>().GetAwaiter().GetResult();

                    // Initialize default user if not exists
                    InitializeDefaultUserSync();

                    _initialized = true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"InitializeDatabase error: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"Stack: {ex.StackTrace}");
                    _database = null;
                    _initialized = false;
                }
            }
        }

        private void InitializeDefaultUserSync()
        {
            try
            {
                if (_database == null) return;

                var userCount = _database.Table<User>().CountAsync().GetAwaiter().GetResult();
                if (userCount == 0)
                {
                    var defaultUser = new User
                    {
                        Username = "user",
                        IsPasswordEnabled = false,
                        Theme = "Light",
                        CreatedAt = DateTime.Now
                    };
                    _database.InsertAsync(defaultUser).GetAwaiter().GetResult();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"InitializeDefaultUserSync error: {ex.Message}");
            }
        }

        #region User Management

        /// <summary>
        /// Get the user account
        /// </summary>
        public async Task<User> GetUserAsync()
        {
            if (_database == null)
            {
                System.Diagnostics.Debug.WriteLine("GetUserAsync: Database is null");
                return new User { Username = "user", Theme = "Light" };
            }

            try
            {
                var user = await _database.Table<User>().FirstOrDefaultAsync();
                return user ?? new User { Username = "user", Theme = "Light" };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetUserAsync error: {ex.Message}");
                return new User { Username = "user", Theme = "Light" };
            }
        }

        /// <summary>
        /// Update user settings
        /// </summary>
        public async Task<int> UpdateUserAsync(User user)
        {
            if (_database == null || user == null) return 0;
            try
            {
                return await _database.UpdateAsync(user);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdateUserAsync error: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// Set password for the user
        /// </summary>
        public async Task<bool> SetPasswordAsync(string password)
        {
            var user = await GetUserAsync();
            user.PasswordHash = HashPassword(password);
            user.IsPasswordEnabled = true;
            await UpdateUserAsync(user);
            return true;
        }

        /// <summary>
        /// Verify password
        /// </summary>
        public async Task<bool> VerifyPasswordAsync(string password)
        {
            var user = await GetUserAsync();
            if (!user.IsPasswordEnabled) return true;
            return user.PasswordHash == HashPassword(password);
        }

        /// <summary>
        /// Verify email and password
        /// </summary>
        public async Task<bool> VerifyEmailPasswordAsync(string email, string password)
        {
            var user = await GetUserAsync();
            if (user.Email != email) return false;
            if (!user.IsPasswordEnabled) return false;
            return user.PasswordHash == HashPassword(password);
        }

        /// <summary>
        /// Verify phone and password
        /// </summary>
        public async Task<bool> VerifyPhonePasswordAsync(string phone, string password)
        {
            var user = await GetUserAsync();
            if (user.PhoneNumber != phone) return false;
            if (!user.IsPasswordEnabled) return false;
            return user.PasswordHash == HashPassword(password);
        }

        /// <summary>
        /// Set up account with email
        /// </summary>
        public async Task<bool> SetupEmailAccountAsync(string email, string password)
        {
            var user = await GetUserAsync();
            user.Email = email;
            user.PasswordHash = HashPassword(password);
            user.IsPasswordEnabled = true;
            user.AuthMethod = "Email";
            await UpdateUserAsync(user);
            return true;
        }

        /// <summary>
        /// Set up account with phone
        /// </summary>
        public async Task<bool> SetupPhoneAccountAsync(string phone, string password)
        {
            var user = await GetUserAsync();
            user.PhoneNumber = phone;
            user.PasswordHash = HashPassword(password);
            user.IsPasswordEnabled = true;
            user.AuthMethod = "Phone";
            await UpdateUserAsync(user);
            return true;
        }

        /// <summary>
        /// Authenticate with external provider (Google, Apple, Microsoft)
        /// </summary>
        public async Task<bool> AuthenticateWithProviderAsync(string provider, string externalId, string email, string? profilePictureUrl = null)
        {
            var user = await GetUserAsync();
            user.ExternalAuthId = externalId;
            user.Email = email;
            user.AuthMethod = provider;
            user.ProfilePictureUrl = profilePictureUrl;
            user.IsPasswordEnabled = false;
            await UpdateUserAsync(user);
            return true;
        }

        /// <summary>
        /// Disable password protection
        /// </summary>
        public async Task DisablePasswordAsync()
        {
            var user = await GetUserAsync();
            user.IsPasswordEnabled = false;
            user.PasswordHash = string.Empty;
            await UpdateUserAsync(user);
        }

        /// <summary>
        /// Hash password using SHA256
        /// </summary>
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        /// <summary>
        /// Update last login time
        /// </summary>
        public async Task UpdateLastLoginAsync()
        {
            var user = await GetUserAsync();
            user.LastLogin = DateTime.Now;
            await UpdateUserAsync(user);
        }

        #endregion

        #region Entry CRUD Operations

        /// <summary>
        /// Get all entries
        /// </summary>
        public async Task<List<JEntry>> GetEntriesAsync()
        {
            if (_database == null) return new List<JEntry>();
            try
            {
                return await _database.Table<JEntry>()
                    .OrderByDescending(e => e.EntryDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetEntriesAsync error: {ex.Message}");
                return new List<JEntry>();
            }
        }

        /// <summary>
        /// Get entry by ID
        /// </summary>
        public async Task<JEntry?> GetEntryAsync(int id)
        {
            if (_database == null) return null;
            try
            {
                return await _database.Table<JEntry>()
                    .Where(e => e.Id == id)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetEntryAsync error: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Get entry for a specific date
        /// </summary>
        public async Task<JEntry?> GetEntryByDateAsync(DateTime date)
        {
            if (_database == null) return null;
            try
            {
                var dateOnly = date.Date;
                return await _database.Table<JEntry>()
                    .Where(e => e.EntryDate.Date == dateOnly)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetEntryByDateAsync error: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Create new entry
        /// </summary>
        public async Task<int> SaveEntryAsync(JEntry entry)
        {
            if (_database == null || entry == null) return 0;
            try
            {
                var existingEntry = await GetEntryByDateAsync(entry.EntryDate);

                if (entry.Id == 0)
                {
                    if (existingEntry != null)
                    {
                        throw new InvalidOperationException("An entry for this date already exists.");
                    }
                    entry.CreatedAt = DateTime.Now;
                    entry.UpdatedAt = DateTime.Now;
                    entry.WordCount = CountWords(entry.Content);
                    return await _database.InsertAsync(entry);
                }
                else
                {
                    entry.UpdatedAt = DateTime.Now;
                    entry.WordCount = CountWords(entry.Content);
                    return await _database.UpdateAsync(entry);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SaveEntryAsync error: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// Delete entry
        /// </summary>
        public async Task<int> DeleteEntryAsync(JEntry entry)
        {
            if (_database == null || entry == null) return 0;
            try
            {
                return await _database.DeleteAsync(entry);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DeleteEntryAsync error: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// Count words in content
        /// </summary>
        private int CountWords(string? content)
        {
            if (string.IsNullOrWhiteSpace(content)) return 0;

            var words = content.Split(new[] { ' ', '\n', '\r', '\t' }, 
                StringSplitOptions.RemoveEmptyEntries);
            return words.Length;
        }

        #endregion

        #region Search and Filter

        /// <summary>
        /// Search entries by title or content
        /// </summary>
        public async Task<List<JEntry>> SearchEntriesAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetEntriesAsync();

            try
            {
                var allEntries = await GetEntriesAsync();
                return allEntries.Where(e => 
                    (e.Title ?? "").Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    (e.Content ?? "").Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SearchEntriesAsync error: {ex.Message}");
                return new List<JEntry>();
            }
        }

        /// <summary>
        /// Get entries by date range
        /// </summary>
        public async Task<List<JEntry>> GetEntriesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            if (_database == null) return new List<JEntry>();
            try
            {
                return await _database.Table<JEntry>()
                    .Where(e => e.EntryDate >= startDate && e.EntryDate <= endDate)
                    .OrderByDescending(e => e.EntryDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetEntriesByDateRangeAsync error: {ex.Message}");
                return new List<JEntry>();
            }
        }

        /// <summary>
        /// Get entries by mood
        /// </summary>
        public async Task<List<JEntry>> GetEntriesByMoodAsync(string mood)
        {
            try
            {
                var allEntries = await GetEntriesAsync();
                return allEntries.Where(e => 
                    e.PrimaryMood == mood || 
                    e.SecondaryMood1 == mood || 
                    e.SecondaryMood2 == mood)
                    .ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetEntriesByMoodAsync error: {ex.Message}");
                return new List<JEntry>();
            }
        }

        /// <summary>
        /// Get entries by tag
        /// </summary>
        public async Task<List<JEntry>> GetEntriesByTagAsync(string tag)
        {
            try
            {
                var allEntries = await GetEntriesAsync();
                return allEntries.Where(e => 
                    e.TagList.Contains(tag, StringComparer.OrdinalIgnoreCase))
                    .ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetEntriesByTagAsync error: {ex.Message}");
                return new List<JEntry>();
            }
        }

        /// <summary>
        /// Filter entries with multiple criteria
        /// </summary>
        public async Task<List<JEntry>> FilterEntriesAsync(
            DateTime? startDate = null,
            DateTime? endDate = null,
            List<string>? moods = null,
            List<string>? tags = null,
            string? searchTerm = null)
        {
            try
            {
                var entries = await GetEntriesAsync();

                if (startDate.HasValue)
                    entries = entries.Where(e => e.EntryDate.Date >= startDate.Value.Date).ToList();
                
                if (endDate.HasValue)
                    entries = entries.Where(e => e.EntryDate.Date <= endDate.Value.Date).ToList();

                if (moods != null && moods.Any())
                {
                    entries = entries.Where(e => 
                        moods.Contains(e.PrimaryMood) ||
                        (e.SecondaryMood1 != null && moods.Contains(e.SecondaryMood1)) ||
                        (e.SecondaryMood2 != null && moods.Contains(e.SecondaryMood2)))
                        .ToList();
                }

                if (tags != null && tags.Any())
                {
                    entries = entries.Where(e => 
                        e.TagList.Any(t => tags.Contains(t, StringComparer.OrdinalIgnoreCase)))
                        .ToList();
                }

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    entries = entries.Where(e => 
                        (e.Title ?? "").Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                        (e.Content ?? "").Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                return entries;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"FilterEntriesAsync error: {ex.Message}");
                return new List<JEntry>();
            }
        }

        #endregion

        #region Analytics

        /// <summary>
        /// Get all unique tags used
        /// </summary>
        public async Task<List<string>> GetAllTagsAsync()
        {
            try
            {
                var entries = await GetEntriesAsync();
                return entries
                    .SelectMany(e => e.TagList ?? new List<string>())
                    .Distinct()
                    .OrderBy(t => t)
                    .ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetAllTagsAsync error: {ex.Message}");
                return new List<string>();
            }
        }

        /// <summary>
        /// Get entry count by date
        /// </summary>
        public async Task<Dictionary<DateTime, int>> GetEntryCountByDateAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                var entries = await GetEntriesByDateRangeAsync(startDate, endDate);
                return entries
                    .GroupBy(e => e.EntryDate.Date)
                    .ToDictionary(g => g.Key, g => g.Count());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetEntryCountByDateAsync error: {ex.Message}");
                return new Dictionary<DateTime, int>();
            }
        }

        /// <summary>
        /// Reset user data and delete all entries
        /// </summary>
        public async Task ResetUserAsync()
        {
            if (_database == null) return;
            try
            {
                await _database.DeleteAllAsync<JEntry>();

                var user = await GetUserAsync();
                user.IsPasswordEnabled = false;
                user.PasswordHash = string.Empty;
                user.Email = string.Empty;
                user.PhoneNumber = string.Empty;
                user.ExternalAuthId = string.Empty;
                user.AuthMethod = string.Empty;
                user.ProfilePictureUrl = string.Empty;
                user.LastLogin = null;
                await UpdateUserAsync(user);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ResetUserAsync error: {ex.Message}");
            }
        }

        #endregion
    }
}
