namespace FixFinder
{
    // Shared notebook: every form can read and write these two values
    public static class JobData
    {
        public static string ServiceAddress { get; set; } = "";
        public static string AppointmentTime { get; set; } = "";
    }
}