using AshenEcho.Core;

namespace AshenEcho.Gameplay
{
    public static class RunProgress
    {
        public static RunSessionState Session { get; private set; } = new RunSessionState();

        public static void StartNewRun()
        {
            Session = new RunSessionState();
        }
    }
}
