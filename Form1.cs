using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace SamsungPowerBypass
{
    public partial class Form1 : MaterialForm
    {
        private string adbPath;
        private bool isRunning = false;

        public Form1()
        {
            InitializeComponent();
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Blue600, Primary.Blue700,
                Primary.BlueGrey500, Accent.LightBlue200, TextShade.WHITE);

            // Setup ADB Path (Looks inside 'adb' folder first, then root folder)
            string localAdb = Path.Combine(Application.StartupPath, "adb", "adb.exe");
            string rootAdb = Path.Combine(Application.StartupPath, "adb.exe");

            if (File.Exists(localAdb)) adbPath = localAdb;
            else if (File.Exists(rootAdb)) adbPath = rootAdb;
            else adbPath = "adb.exe"; // Fallback to system PATH
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo { FileName = "https://gsmyogesh.com", UseShellExecute = true });
                Log("[INFO] Redirecting to gsmyogesh.com...", Color.DarkSlateGray);
            }
            catch (Exception ex) { Log($"[WARNING] Browser redirect failed: {ex.Message}", Color.DarkOrange); }

            if (!File.Exists(adbPath) && adbPath != "adb.exe")
            {
                Log("❌ ERROR: ADB files not found in the 'adb' folder.", Color.Crimson);
                Log("Please make sure the ADB platform tools are included.", Color.Crimson);
            }
        }

        private void Log(string text, Color color)
        {
            if (InvokeRequired) { Invoke(new Action(() => Log(text, color))); return; }
            rtbLogs.SelectionStart = rtbLogs.TextLength;
            rtbLogs.SelectionColor = color;
            rtbLogs.AppendText(text + "\n");
            rtbLogs.ScrollToCaret();
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            string helpText = "Namaste! Ye tool aapke Samsung phone mein gaming performance badhane ke liye hai.\n\n" +
                              "1. Phone mein 'USB Debugging' on karein aur PC se connect karein.\n" +
                              "2. 'FULL GAMING BOOST' dabayein. Ye Power Bypass (Pause USB Power Delivery) ko ON kar dega aur GOS ko disable kar dega.\n" +
                              "3. Jab Power Bypass ON hota hai, toh charger battery ko bypass karke direct phone ko power deta hai (agar battery >20% ho). Isse phone heat nahi hota!\n" +
                              "4. Gaming khatam hone par 'RESTORE DEFAULTS' dabayein taaki phone normal charge ho sake.\n\n" +
                              "Happy Gaming! - GSMYOGESH.COM";

            MessageBox.Show(helpText, "How to Use - Samsung Power Bypass", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async Task<string> RunAdb(string args)
        {
            return await Task.Run(() =>
            {
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo
                    {
                        FileName = adbPath,
                        Arguments = args,
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true
                    };
                    using (Process p = Process.Start(psi))
                    {
                        p.WaitForExit(8000);
                        return p.StandardOutput.ReadToEnd() + p.StandardError.ReadToEnd();
                    }
                }
                catch (Exception ex) { return $"ERROR: {ex.Message}"; }
            });
        }

        private async Task<bool> EnsureDevice()
        {
            Log("Waiting for ADB device...", Color.MediumBlue);
            string state = await RunAdb("get-state");
            if (state.Contains("device"))
            {
                Log("✅ Device detected!", Color.DarkGreen);
                return true;
            }
            Log("❌ ERROR: Could not connect to device. Check USB connection and debugging.", Color.Crimson);
            return false;
        }

        private void ToggleUI(bool enabled)
        {
            foreach (Control c in this.Controls)
            {
                if (c is MaterialButton btn && btn != btnHelp) btn.Enabled = enabled;
            }
            pbProgress.Visible = !enabled;
            if (!enabled) pbProgress.Style = ProgressBarStyle.Marquee;
        }

        // --- CORE ADB FUNCTIONS ---

        private async Task EnableBypass()
        {
            Log("Enabling Power Bypass...", Color.DarkSlateGray);
            await RunAdb("shell settings put system pass_through 1");
            await RunAdb("shell settings put global pass_through 1");
            Log("  > DONE", Color.DarkGreen);

            Log("Verifying Power Bypass setting...", Color.DarkSlateGray);
            string sysCheck = await RunAdb("shell settings get system pass_through");
            string globCheck = await RunAdb("shell settings get global pass_through");

            if (!sysCheck.Contains("1") && !globCheck.Contains("1"))
            {
                Log("  > WARNING: Power Bypass setting not detected. This device may not support bypass charging.", Color.DarkOrange);
            }
            else
            {
                Log("  > VERIFIED", Color.DarkGreen);
                Log("\n--------------------------------------------------------", Color.MediumBlue);
                Log("|  CHARGE LIMIT NOTICE                                 |", Color.MediumBlue);
                Log("--------------------------------------------------------", Color.MediumBlue);
                Log("When Power Bypass is active, battery charging will pause.", Color.DimGray);
                Log("The charger powers the phone directly, keeping it cool.", Color.DimGray);
                Log("This is NORMAL and expected. It is not a bug.", Color.DimGray);
                Log("--------------------------------------------------------\n", Color.MediumBlue);
            }
        }

        private async Task DisableBypass()
        {
            Log("Disabling Power Bypass...", Color.DarkSlateGray);
            await RunAdb("shell settings put system pass_through 0");
            await RunAdb("shell settings put global pass_through 0");
            Log("  > DONE", Color.DarkGreen);
        }

        private async Task TogglePackage(string pkg, bool enable, string name)
        {
            string action = enable ? "Enabling" : "Disabling";
            string cmd = enable ? $"shell pm enable {pkg}" : $"shell pm disable-user {pkg}";
            Log($"{action} {name}...", Color.DarkSlateGray);
            await RunAdb(cmd);
            Log("  > DONE", Color.DarkGreen);
        }

        // --- BUTTON EVENTS ---

        private async void btnFullBoost_Click(object sender, EventArgs e)
        {
            if (isRunning) return;
            isRunning = true; ToggleUI(false); rtbLogs.Clear();

            Log("=== FULL GAMING BOOST (BYPASS + GOS OFF) ===", Color.MediumBlue);
            if (await EnsureDevice())
            {
                await EnableBypass();
                await TogglePackage("com.samsung.android.game.gametools", false, "Game Tools");
                await TogglePackage("com.samsung.android.game.gamehome", false, "Game Launcher");
                await TogglePackage("com.samsung.android.game.gos", false, "GOS");
                Log("\n✅ PROCESS COMPLETE - POWER BYPASS ENABLED & GOS DISABLED", Color.DarkGreen);
            }

            isRunning = false; ToggleUI(true);
        }

        private async void btnRestore_Click(object sender, EventArgs e)
        {
            if (isRunning) return;
            isRunning = true; ToggleUI(false); rtbLogs.Clear();

            Log("=== RESTORE DEFAULTS (BYPASS OFF + GOS ON) ===", Color.MediumBlue);
            if (await EnsureDevice())
            {
                await DisableBypass();
                await TogglePackage("com.samsung.android.game.gametools", true, "Game Tools");
                await TogglePackage("com.samsung.android.game.gamehome", true, "Game Launcher");
                await TogglePackage("com.samsung.android.game.gos", true, "GOS");
                Log("\n✅ PROCESS COMPLETE - DEVICE RESTORED TO NORMAL", Color.DarkGreen);
            }

            isRunning = false; ToggleUI(true);
        }

        private async void btnEnableBypass_Click(object sender, EventArgs e) { if (!isRunning) { isRunning = true; ToggleUI(false); if (await EnsureDevice()) await EnableBypass(); isRunning = false; ToggleUI(true); } }
        private async void btnDisableBypass_Click(object sender, EventArgs e) { if (!isRunning) { isRunning = true; ToggleUI(false); if (await EnsureDevice()) await DisableBypass(); isRunning = false; ToggleUI(true); } }

        private async void btnDisableGOS_Click(object sender, EventArgs e) { if (!isRunning) { isRunning = true; ToggleUI(false); if (await EnsureDevice()) await TogglePackage("com.samsung.android.game.gos", false, "GOS"); isRunning = false; ToggleUI(true); } }
        private async void btnEnableGOS_Click(object sender, EventArgs e) { if (!isRunning) { isRunning = true; ToggleUI(false); if (await EnsureDevice()) await TogglePackage("com.samsung.android.game.gos", true, "GOS"); isRunning = false; ToggleUI(true); } }

        private async void btnDisableGametools_Click(object sender, EventArgs e) { if (!isRunning) { isRunning = true; ToggleUI(false); if (await EnsureDevice()) await TogglePackage("com.samsung.android.game.gametools", false, "Game Tools"); isRunning = false; ToggleUI(true); } }
        private async void btnEnableGametools_Click(object sender, EventArgs e) { if (!isRunning) { isRunning = true; ToggleUI(false); if (await EnsureDevice()) await TogglePackage("com.samsung.android.game.gametools", true, "Game Tools"); isRunning = false; ToggleUI(true); } }

        private async void btnDisableGamehome_Click(object sender, EventArgs e) { if (!isRunning) { isRunning = true; ToggleUI(false); if (await EnsureDevice()) await TogglePackage("com.samsung.android.game.gamehome", false, "Game Launcher"); isRunning = false; ToggleUI(true); } }
        private async void btnEnableGamehome_Click(object sender, EventArgs e) { if (!isRunning) { isRunning = true; ToggleUI(false); if (await EnsureDevice()) await TogglePackage("com.samsung.android.game.gamehome", true, "Game Launcher"); isRunning = false; ToggleUI(true); } }
    }
}