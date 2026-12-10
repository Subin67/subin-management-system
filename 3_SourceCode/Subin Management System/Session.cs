namespace OOAD
{
    // ═══════════════════════════════════════════════════════════════════
    //  SESSION - Holds logged-in user info (set this on login)
    // ═══════════════════════════════════════════════════════════════════
    public static class Session
    {
        public static string CurrentUserID { get; set; } = "";
        public static string CurrentUserName { get; set; } = "";
        public static string CurrentRole { get; set; } = ""; // "Admin", "Manager", "Staff"
    }
}