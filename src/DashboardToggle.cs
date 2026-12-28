using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using Valve.VR;

[assembly: System.Reflection.AssemblyVersion("1.0.2.0")]
partial class VRMouse {
    // Keep OpenVR runtime discovery on the UI thread, outside the mouse hook.
    internal static class DashboardToggle {
        static string tool;
        static int epoch;
        static int busy;
#if MOUSE_TESTS
        internal static Action TestRequest = null;
        internal static void SetTool(string path) { tool = path; }
#endif
        internal static void Configure() {
            tool = Path.Combine(OpenVR.RuntimePath(), @"bin\win64\vrcmd.exe");
        }
        internal static void Cancel() { Interlocked.Increment(ref epoch); }
        internal static void Request() {
#if MOUSE_TESTS
            if (TestRequest != null) { TestRequest(); return; }
#endif
            // No backlog: a delayed second toggle would undo the first.
            int ticket = Volatile.Read(ref epoch);
            if (Interlocked.CompareExchange(ref busy, 1, 0) != 0) return;
            ThreadPool.QueueUserWorkItem(delegate {
                try {
                    if (ticket != Volatile.Read(ref epoch)) return;
                    if (!File.Exists(tool)) { Log("SteamVR dashboard command unavailable"); return; }
                    var info = new ProcessStartInfo(tool, "--compositorcmd system_dashboard_toggle") {
                        WorkingDirectory = Path.GetDirectoryName(tool),
                        UseShellExecute = false, CreateNoWindow = true
                    };
                    if (ticket != Volatile.Read(ref epoch)) return;
                    using (var child = Process.Start(info)) {
                        if (!child.WaitForExit(3000)) {
                            Log("Dashboard command timed out");
                            child.Kill();
                        } else if (child.ExitCode != 0) Log("Dashboard command failed: " + child.ExitCode);
                    }
                } catch (Exception ex) { Log("Dashboard command: " + ex.Message); }
                finally { Interlocked.Exchange(ref busy, 0); }
            });
        }
    }
}
