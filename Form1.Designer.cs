using MaterialSkin;
using MaterialSkin.Controls;
using System.Drawing;
using System.Windows.Forms;

namespace SamsungPowerBypass
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private MaterialButton btnFullBoost;
        private MaterialButton btnRestore;
        private MaterialButton btnEnableBypass;
        private MaterialButton btnDisableBypass;
        private MaterialButton btnDisableGametools;
        private MaterialButton btnEnableGametools;
        private MaterialButton btnDisableGamehome;
        private MaterialButton btnEnableGamehome;
        private MaterialButton btnDisableGOS;
        private MaterialButton btnEnableGOS;
        private MaterialButton btnHelp;
        private RichTextBox rtbLogs;
        private Panel logPanel;
        private Label lblFooter;
        private MaterialLabel lblTitle;
        private MaterialProgressBar pbProgress;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnFullBoost = new MaterialSkin.Controls.MaterialButton();
            this.btnRestore = new MaterialSkin.Controls.MaterialButton();
            this.btnEnableBypass = new MaterialSkin.Controls.MaterialButton();
            this.btnDisableBypass = new MaterialSkin.Controls.MaterialButton();
            this.btnDisableGametools = new MaterialSkin.Controls.MaterialButton();
            this.btnEnableGametools = new MaterialSkin.Controls.MaterialButton();
            this.btnDisableGamehome = new MaterialSkin.Controls.MaterialButton();
            this.btnEnableGamehome = new MaterialSkin.Controls.MaterialButton();
            this.btnDisableGOS = new MaterialSkin.Controls.MaterialButton();
            this.btnEnableGOS = new MaterialSkin.Controls.MaterialButton();
            this.btnHelp = new MaterialSkin.Controls.MaterialButton();
            this.rtbLogs = new System.Windows.Forms.RichTextBox();
            this.logPanel = new System.Windows.Forms.Panel();
            this.lblFooter = new System.Windows.Forms.Label();
            this.lblTitle = new MaterialSkin.Controls.MaterialLabel();
            this.pbProgress = new MaterialSkin.Controls.MaterialProgressBar();

            this.logPanel.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblTitle
            // 
            this.lblTitle.Depth = 0;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(20, 80);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(860, 35);
            this.lblTitle.TabIndex = 8;
            this.lblTitle.Text = "Samsung Galaxy Power Bypass Tool V2.1";

            // --- 1-CLICK MACROS ---
            this.btnFullBoost.AutoSize = false;
            this.btnFullBoost.Location = new System.Drawing.Point(20, 130);
            this.btnFullBoost.Name = "btnFullBoost";
            this.btnFullBoost.Size = new System.Drawing.Size(320, 50);
            this.btnFullBoost.TabIndex = 0;
            this.btnFullBoost.Text = "🚀 FULL GAMING BOOST (BYPASS + GOS OFF)";
            this.btnFullBoost.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnFullBoost.UseAccentColor = true;
            this.btnFullBoost.Click += new System.EventHandler(this.btnFullBoost_Click);

            this.btnRestore.AutoSize = false;
            this.btnRestore.Location = new System.Drawing.Point(360, 130);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(320, 50);
            this.btnRestore.TabIndex = 1;
            this.btnRestore.Text = "🔄 RESTORE DEFAULTS (BYPASS OFF + GOS ON)";
            this.btnRestore.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnRestore.UseAccentColor = false;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);

            this.btnHelp.AutoSize = false;
            this.btnHelp.Location = new System.Drawing.Point(700, 130);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(180, 50);
            this.btnHelp.TabIndex = 2;
            this.btnHelp.Text = "📖 HOW TO USE";
            this.btnHelp.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnHelp.UseAccentColor = false;
            this.btnHelp.Click += new System.EventHandler(this.btnHelp_Click);

            // --- INDIVIDUAL CONTROLS (ENABLE) ---
            this.btnEnableBypass.AutoSize = false;
            this.btnEnableBypass.Location = new System.Drawing.Point(20, 200);
            this.btnEnableBypass.Name = "btnEnableBypass";
            this.btnEnableBypass.Size = new System.Drawing.Size(200, 40);
            this.btnEnableBypass.Text = "✔️ ENABLE BYPASS";
            this.btnEnableBypass.Click += new System.EventHandler(this.btnEnableBypass_Click);

            this.btnDisableBypass.AutoSize = false;
            this.btnDisableBypass.Location = new System.Drawing.Point(230, 200);
            this.btnDisableBypass.Name = "btnDisableBypass";
            this.btnDisableBypass.Size = new System.Drawing.Size(200, 40);
            this.btnDisableBypass.Text = "❌ DISABLE BYPASS";
            this.btnDisableBypass.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnDisableBypass.Click += new System.EventHandler(this.btnDisableBypass_Click);

            this.btnDisableGOS.AutoSize = false;
            this.btnDisableGOS.Location = new System.Drawing.Point(460, 200);
            this.btnDisableGOS.Name = "btnDisableGOS";
            this.btnDisableGOS.Size = new System.Drawing.Size(200, 40);
            this.btnDisableGOS.Text = "❌ DISABLE GOS";
            this.btnDisableGOS.Click += new System.EventHandler(this.btnDisableGOS_Click);

            this.btnEnableGOS.AutoSize = false;
            this.btnEnableGOS.Location = new System.Drawing.Point(680, 200);
            this.btnEnableGOS.Name = "btnEnableGOS";
            this.btnEnableGOS.Size = new System.Drawing.Size(200, 40);
            this.btnEnableGOS.Text = "✔️ ENABLE GOS";
            this.btnEnableGOS.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnEnableGOS.Click += new System.EventHandler(this.btnEnableGOS_Click);

            // --- ROW 3 ---
            this.btnDisableGametools.AutoSize = false;
            this.btnDisableGametools.Location = new System.Drawing.Point(20, 250);
            this.btnDisableGametools.Name = "btnDisableGametools";
            this.btnDisableGametools.Size = new System.Drawing.Size(200, 40);
            this.btnDisableGametools.Text = "❌ DISABLE GAME TOOLS";
            this.btnDisableGametools.Click += new System.EventHandler(this.btnDisableGametools_Click);

            this.btnEnableGametools.AutoSize = false;
            this.btnEnableGametools.Location = new System.Drawing.Point(230, 250);
            this.btnEnableGametools.Name = "btnEnableGametools";
            this.btnEnableGametools.Size = new System.Drawing.Size(200, 40);
            this.btnEnableGametools.Text = "✔️ ENABLE GAME TOOLS";
            this.btnEnableGametools.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnEnableGametools.Click += new System.EventHandler(this.btnEnableGametools_Click);

            this.btnDisableGamehome.AutoSize = false;
            this.btnDisableGamehome.Location = new System.Drawing.Point(460, 250);
            this.btnDisableGamehome.Name = "btnDisableGamehome";
            this.btnDisableGamehome.Size = new System.Drawing.Size(200, 40);
            this.btnDisableGamehome.Text = "❌ DISABLE LAUNCHER";
            this.btnDisableGamehome.Click += new System.EventHandler(this.btnDisableGamehome_Click);

            this.btnEnableGamehome.AutoSize = false;
            this.btnEnableGamehome.Location = new System.Drawing.Point(680, 250);
            this.btnEnableGamehome.Name = "btnEnableGamehome";
            this.btnEnableGamehome.Size = new System.Drawing.Size(200, 40);
            this.btnEnableGamehome.Text = "✔️ ENABLE LAUNCHER";
            this.btnEnableGamehome.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnEnableGamehome.Click += new System.EventHandler(this.btnEnableGamehome_Click);

            // 
            // pbProgress
            // 
            this.pbProgress.Depth = 0;
            this.pbProgress.Location = new System.Drawing.Point(20, 310);
            this.pbProgress.Name = "pbProgress";
            this.pbProgress.Size = new System.Drawing.Size(860, 5);
            this.pbProgress.TabIndex = 6;
            this.pbProgress.Visible = false;

            // 
            // logPanel
            // 
            this.logPanel.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.logPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.logPanel.Controls.Add(this.rtbLogs);
            this.logPanel.Location = new System.Drawing.Point(20, 325);
            this.logPanel.Name = "logPanel";
            this.logPanel.Size = new System.Drawing.Size(860, 250);
            this.logPanel.TabIndex = 4;

            // 
            // rtbLogs
            // 
            this.rtbLogs.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.rtbLogs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbLogs.Font = new System.Drawing.Font("Consolas", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.rtbLogs.ForeColor = System.Drawing.Color.MediumBlue;
            this.rtbLogs.Location = new System.Drawing.Point(0, 0);
            this.rtbLogs.Name = "rtbLogs";
            this.rtbLogs.ReadOnly = true;
            this.rtbLogs.Size = new System.Drawing.Size(858, 248);
            this.rtbLogs.TabIndex = 0;
            this.rtbLogs.Text = "[INFO] Samsung Power Bypass Tool V2.1 Ready.\n";

            // 
            // lblFooter
            // 
            this.lblFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFooter.ForeColor = System.Drawing.Color.DimGray;
            this.lblFooter.Location = new System.Drawing.Point(3, 595);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(894, 25);
            this.lblFooter.TabIndex = 5;
            this.lblFooter.Text = "Developed By GSMYOGESH | PRO GUI VERSION";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 623);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pbProgress);
            this.Controls.Add(this.btnFullBoost);
            this.Controls.Add(this.btnRestore);
            this.Controls.Add(this.btnHelp);
            this.Controls.Add(this.btnEnableBypass);
            this.Controls.Add(this.btnDisableBypass);
            this.Controls.Add(this.btnDisableGOS);
            this.Controls.Add(this.btnEnableGOS);
            this.Controls.Add(this.btnDisableGametools);
            this.Controls.Add(this.btnEnableGametools);
            this.Controls.Add(this.btnDisableGamehome);
            this.Controls.Add(this.btnEnableGamehome);
            this.Controls.Add(this.logPanel);
            this.Controls.Add(this.lblFooter);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Samsung Power Bypass Tool V2.1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.logPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}