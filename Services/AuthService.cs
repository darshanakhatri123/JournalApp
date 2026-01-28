namespace JournalApp.Services
{
    /// <summary>
    /// Service for managing authentication state
    /// </summary>
    public class AuthService
    {
        private readonly DatabaseService _databaseService;
        private bool _isAuthenticated = false;

        public AuthService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        /// <summary>
        /// Check if user is authenticated
        /// </summary>
        public bool IsAuthenticated => _isAuthenticated;

        /// <summary>
        /// Check if authentication is required
        /// </summary>
        public async Task<bool> RequiresAuthenticationAsync()
        {
            try
            {
                var user = await _databaseService.GetUserAsync();
                
                // If this is first time (no last login), don't require auth yet
                if (user.LastLogin == null)
                {
                    return false;
                }
                
                // If password is enabled, require authentication
                return user.IsPasswordEnabled;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"RequiresAuthenticationAsync error: {ex.Message}");
                // On error, don't require authentication to prevent lockout
                return false;
            }
        }

        /// <summary>
        /// Authenticate user with password
        /// </summary>
        public async Task<bool> AuthenticateAsync(string password)
        {
            try
            {
                var isValid = await _databaseService.VerifyPasswordAsync(password);
                if (isValid)
                {
                    _isAuthenticated = true;
                    await _databaseService.UpdateLastLoginAsync();
                }
                return isValid;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"AuthenticateAsync error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Mark user as authenticated (for no-password mode)
        /// </summary>
        public async Task MarkAuthenticatedAsync()
        {
            try
            {
                _isAuthenticated = true;
                await _databaseService.UpdateLastLoginAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"MarkAuthenticatedAsync error: {ex.Message}");
            }
        }

        /// <summary>
        /// Log out user
        /// </summary>
        public void Logout()
        {
            _isAuthenticated = false;
        }

        /// <summary>
        /// Check initial authentication state
        /// </summary>
        public async Task<bool> CheckAuthenticationAsync()
        {
            try
            {
                var user = await _databaseService.GetUserAsync();
                
                // If password protection is disabled, automatically authenticate
                if (!user.IsPasswordEnabled)
                {
                    _isAuthenticated = true;
                    return true;
                }
                
                // If first time (no last login), don't require authentication yet
                if (user.LastLogin == null)
                {
                    return false; // Will show setup screen
                }
                
                // Otherwise, require authentication
                return _isAuthenticated;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CheckAuthenticationAsync error: {ex.Message}");
                // On error, allow access to prevent lockout
                _isAuthenticated = true;
                return true;
            }
        }
    }
}
