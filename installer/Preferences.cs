using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace VRMouseSetup {
    // Detection only reads. Explicit clean installation and opt-in removal may
    // apply the change. Never serialize the full SteamVR configuration.
    internal sealed class Preferences : IDisposable {
        static readonly HashSet<string> Owned = new HashSet<string>(StringComparer.Ordinal) {
            "keyboard_enabled", "keyboard_click_key", "vrmouse_button", "dashboard_button",
            "hide_dashboard_icon", "dashboard_keyboard_enabled", "dashboard_keyboard_key",
            "scroll_sensitivity", "exclusive_mouse", "desktop_left_button"
        };
        static readonly Encoding Utf8 = new UTF8Encoding(false, true);
        readonly string path;
        byte[] before, after;
        string backup;
        bool applied, keepBackup;

        Preferences(string file) { path = file; }

        internal static bool HasSaved(string[] config) {
            using (var candidate = Prepare(config)) return candidate.after != null;
        }

        internal static Preferences Prepare(string[] config) {
            if (config == null || config.Length == 0 || String.IsNullOrWhiteSpace(config[0]) ||
                !Path.IsPathRooted(config[0]) || Path.GetPathRoot(config[0]).Length < 3 ||
                !Directory.Exists(config[0]))
                throw new IOException("SteamVR configuration folder unavailable. Start SteamVR once, then exit it.");
            var change = new Preferences(Path.Combine(config[0], "steamvr.vrsettings"));
            change.before = change.Read();
            if (change.before == null) return change;
            try {
                var text = Utf8.GetString(change.before);
                var updated = new JsonScan(text).WithoutPreferences();
                if (updated != text) change.after = Utf8.GetBytes(updated);
            } catch (ArgumentException ex) {
                throw new InvalidDataException("Invalid SteamVR settings. Preferences were not changed.", ex);
            }
            return change;
        }

        byte[] Read() {
            try {
                if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
                    throw new IOException("Cannot reset preferences through a redirected settings file.");
                return File.ReadAllBytes(path);
            } catch (FileNotFoundException) { return null; }
        }

        internal void Apply() {
            string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            bool created = false;
            try {
                if (after != null) {
                    using (var output = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None)) {
                        created = true;
                        output.Write(after, 0, after.Length);
                        output.Flush(true);
                    }
                }
                byte[] current = Read();
                if (current == null ? before != null : before == null || !current.SequenceEqual(before))
                    throw new IOException("SteamVR settings changed during installation. Close SteamVR and try again.");
                if (after == null) return;
                backup = temp + ".bak";
                File.Replace(temp, path, backup);
                created = false;
                applied = true;
                // Catch a concurrent write between the last check and atomic swap.
                if (!File.ReadAllBytes(backup).SequenceEqual(before)) {
                    Rollback();
                    throw new IOException("SteamVR settings changed during installation. Retry with SteamVR closed.");
                }
            } finally {
                if (created) DeleteTemporary(temp);
            }
        }

        internal void Rollback() {
            if (!applied) return;
            keepBackup = true;
            try {
                byte[] current = Read();
                if (current == null || !current.SequenceEqual(after))
                    throw new IOException("SteamVR settings have changed again.");
                File.Replace(backup, path, null);
                applied = false;
            } catch (Exception ex) {
                throw new IOException("Could not restore SteamVR settings. Recovery copy: " + backup, ex);
            }
        }

        static void DeleteTemporary(string file) {
            try { File.Delete(file); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        public void Dispose() {
            if (applied && !keepBackup) DeleteTemporary(backup);
            applied = false;
        }

        // Validate strict JSON and splice only the direct members of driver_vrmouse.
        // Keep raw slices so unrelated strings, numeric literals and a UTF-8 BOM survive.
        sealed class JsonScan {
            static readonly Regex Token = new Regex(
                @"\G(?:""(?>[^""\\\x00-\x1f]+|\\(?:[""\\/bfnrt]|u[0-9a-fA-F]{4}))*""|-?(?:0|[1-9][0-9]*)(?:\.[0-9]+)?(?:[Ee][+-]?[0-9]+)?|true|false|null)");
            readonly JavaScriptSerializer decoder = new JavaScriptSerializer();
            readonly string source;
            int i;
            string result;
            internal JsonScan(string text) { source = text; }
            static void Require(bool ok) {
                if (!ok) throw new InvalidDataException("Invalid or ambiguous SteamVR settings. Preferences were not changed.");
            }
            void Space() {
                while (i < source.Length && " \r\n\t".IndexOf(source[i]) >= 0) i++;
            }
            bool Take(char c) {
                if (i == source.Length || source[i] != c) return false;
                i++;
                return true;
            }
            string Scalar() {
                Match m = Token.Match(source, i);
                Require(m.Success);
                i += m.Length;
                return m.Value;
            }
            internal string WithoutPreferences() {
                Take('\ufeff');
                Space();
                Require(Take('{'));
                Members(0, false);
                Space();
                Require(i == source.Length);
                return result ?? source;
            }
            void Value(int depth) {
                Require(depth <= 128);
                if (Take('{')) Members(depth, false);
                else if (Take('[')) {
                    Space();
                    if (Take(']')) return;
                    do { Space(); Value(depth + 1); Space(); } while (Take(','));
                    Require(Take(']'));
                } else Scalar();
            }
            void Members(int depth, bool reset) {
                int start = i, member = i, tail;
                Space();
                if (Take('}')) return;
                var names = new HashSet<string>(StringComparer.Ordinal);
                var retained = reset ? new List<string>() : null;
                while (true) {
                    Space();
                    Require(i < source.Length && source[i] == '"');
                    var key = decoder.Deserialize<string>(Scalar());
                    Require(names.Add(key));
                    Space();
                    Require(Take(':'));
                    Space();
                    if (depth == 0 && key == "driver_vrmouse") {
                        Require(Take('{'));
                        Members(1, true);
                    } else Value(depth + 1);
                    tail = i;
                    if (reset && !Owned.Contains(key)) retained.Add(source.Substring(member, i - member));
                    Space();
                    if (!Take(',')) break;
                    member = i;
                }
                Require(Take('}'));
                if (reset && retained.Count != names.Count)
                    result = source.Substring(0, start) + String.Join(",", retained) + source.Substring(tail);
            }
        }
    }
}
