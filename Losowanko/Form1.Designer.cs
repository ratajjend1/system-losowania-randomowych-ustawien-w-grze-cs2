namespace Losowanko
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            btnBrowse = new Button();
            txtConfigPath = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            label6 = new Label();
            numstopms = new NumericUpDown();
            numIterations = new NumericUpDown();
            label4 = new Label();
            txtBindKey = new TextBox();
            label3 = new Label();
            txtActivationKey = new TextBox();
            label2 = new Label();
            btnStart = new Button();
            lblStatus = new Label();
            groupBox3 = new GroupBox();
            txtLog = new TextBox();
            groupBox4 = new GroupBox();
            ckevent = new CheckBox();
            chkSensitivity = new CheckBox();
            chkViewmodel = new CheckBox();
            chkCrosshair = new CheckBox();
            groupBox5 = new GroupBox();
            btnRestoreConfig = new Button();
            btnSaveBackup = new Button();
            btnBrowseVcfg = new Button();
            txtVcfgPath = new TextBox();
            label5 = new Label();
            btnHelp = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numstopms).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numIterations).BeginInit();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnBrowse);
            groupBox1.Controls.Add(txtConfigPath);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(14, 14);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(653, 92);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ścieżka do pliku losowanko.cfg";
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(548, 44);
            btnBrowse.Margin = new Padding(4, 3, 4, 3);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(88, 27);
            btnBrowse.TabIndex = 2;
            btnBrowse.Text = "Przeglądaj";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // txtConfigPath
            // 
            txtConfigPath.Location = new Point(18, 46);
            txtConfigPath.Margin = new Padding(4, 3, 4, 3);
            txtConfigPath.Name = "txtConfigPath";
            txtConfigPath.Size = new Size(513, 23);
            txtConfigPath.TabIndex = 1;
            txtConfigPath.TextChanged += txtConfigPath_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 28);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(85, 15);
            label1.TabIndex = 0;
            label1.Text = "Ścieżka do cfg:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(numstopms);
            groupBox2.Controls.Add(numIterations);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(txtBindKey);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(txtActivationKey);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(14, 113);
            groupBox2.Margin = new Padding(4, 3, 4, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 3, 4, 3);
            groupBox2.Size = new Size(327, 138);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ustawienia klawiszy";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(18, 83);
            label6.Name = "label6";
            label6.Size = new Size(48, 15);
            label6.TabIndex = 7;
            label6.Text = "przerwa";
            // 
            // numstopms
            // 
            numstopms.Location = new Point(175, 75);
            numstopms.Name = "numstopms";
            numstopms.Size = new Size(118, 23);
            numstopms.TabIndex = 6;
            numstopms.Value = new decimal(new int[] { 60, 0, 0, 0 });
            // 
            // numIterations
            // 
            numIterations.Location = new Point(175, 55);
            numIterations.Margin = new Padding(4, 3, 4, 3);
            numIterations.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numIterations.Name = "numIterations";
            numIterations.Size = new Size(118, 23);
            numIterations.TabIndex = 5;
            numIterations.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 63);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(81, 15);
            label4.TabIndex = 4;
            label4.Text = "Liczba iteracji:";
            // 
            // txtBindKey
            // 
            txtBindKey.Location = new Point(175, 33);
            txtBindKey.Margin = new Padding(4, 3, 4, 3);
            txtBindKey.MaxLength = 1;
            txtBindKey.Name = "txtBindKey";
            txtBindKey.Size = new Size(118, 23);
            txtBindKey.TabIndex = 3;
            txtBindKey.Text = "J";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 41);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(116, 15);
            label3.TabIndex = 2;
            label3.Text = "Klawisz bindu (exec):";
            // 
            // txtActivationKey
            // 
            txtActivationKey.Location = new Point(175, 11);
            txtActivationKey.Margin = new Padding(4, 3, 4, 3);
            txtActivationKey.MaxLength = 1;
            txtActivationKey.Name = "txtActivationKey";
            txtActivationKey.Size = new Size(118, 23);
            txtActivationKey.TabIndex = 1;
            txtActivationKey.Text = "G";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 19);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(100, 15);
            label2.TabIndex = 0;
            label2.Text = "Klawisz aktywacji:";
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.Green;
            btnStart.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            btnStart.ForeColor = Color.White;
            btnStart.Location = new Point(14, 381);
            btnStart.Margin = new Padding(4, 3, 4, 3);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(653, 58);
            btnStart.TabIndex = 2;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.Red;
            lblStatus.Location = new Point(14, 450);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(145, 17);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Status: Nieaktywny";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txtLog);
            groupBox3.Location = new Point(14, 485);
            groupBox3.Margin = new Padding(4, 3, 4, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(4, 3, 4, 3);
            groupBox3.Size = new Size(653, 173);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Log";
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.Black;
            txtLog.ForeColor = Color.Lime;
            txtLog.Location = new Point(18, 23);
            txtLog.Margin = new Padding(4, 3, 4, 3);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(618, 138);
            txtLog.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(ckevent);
            groupBox4.Controls.Add(chkSensitivity);
            groupBox4.Controls.Add(chkViewmodel);
            groupBox4.Controls.Add(chkCrosshair);
            groupBox4.Location = new Point(348, 113);
            groupBox4.Margin = new Padding(4, 3, 4, 3);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(4, 3, 4, 3);
            groupBox4.Size = new Size(320, 138);
            groupBox4.TabIndex = 6;
            groupBox4.TabStop = false;
            groupBox4.Text = "Co losować?";
            // 
            // ckevent
            // 
            ckevent.AutoSize = true;
            ckevent.Location = new Point(18, 109);
            ckevent.Name = "ckevent";
            ckevent.Size = new Size(98, 19);
            ckevent.TabIndex = 3;
            ckevent.Text = "Losowe event";
            ckevent.UseVisualStyleBackColor = true;
            // 
            // chkSensitivity
            // 
            chkSensitivity.AutoSize = true;
            chkSensitivity.Location = new Point(18, 84);
            chkSensitivity.Margin = new Padding(4, 3, 4, 3);
            chkSensitivity.Name = "chkSensitivity";
            chkSensitivity.Size = new Size(122, 19);
            chkSensitivity.TabIndex = 2;
            chkSensitivity.Text = "Losowe Sensitivity";
            chkSensitivity.UseVisualStyleBackColor = true;
            // 
            // chkViewmodel
            // 
            chkViewmodel.AutoSize = true;
            chkViewmodel.Checked = true;
            chkViewmodel.CheckState = CheckState.Checked;
            chkViewmodel.Location = new Point(18, 59);
            chkViewmodel.Margin = new Padding(4, 3, 4, 3);
            chkViewmodel.Name = "chkViewmodel";
            chkViewmodel.Size = new Size(128, 19);
            chkViewmodel.TabIndex = 1;
            chkViewmodel.Text = "Losowy Viewmodel";
            chkViewmodel.UseVisualStyleBackColor = true;
            // 
            // chkCrosshair
            // 
            chkCrosshair.AutoSize = true;
            chkCrosshair.Checked = true;
            chkCrosshair.CheckState = CheckState.Checked;
            chkCrosshair.Location = new Point(18, 35);
            chkCrosshair.Margin = new Padding(4, 3, 4, 3);
            chkCrosshair.Name = "chkCrosshair";
            chkCrosshair.Size = new Size(118, 19);
            chkCrosshair.TabIndex = 0;
            chkCrosshair.Text = "Losowy Crosshair";
            chkCrosshair.UseVisualStyleBackColor = true;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(btnRestoreConfig);
            groupBox5.Controls.Add(btnSaveBackup);
            groupBox5.Controls.Add(btnBrowseVcfg);
            groupBox5.Controls.Add(txtVcfgPath);
            groupBox5.Controls.Add(label5);
            groupBox5.Location = new Point(14, 258);
            groupBox5.Margin = new Padding(4, 3, 4, 3);
            groupBox5.Name = "groupBox5";
            groupBox5.Padding = new Padding(4, 3, 4, 3);
            groupBox5.Size = new Size(653, 115);
            groupBox5.TabIndex = 7;
            groupBox5.TabStop = false;
            groupBox5.Text = "Backup / Przywracanie configu";
            // 
            // btnRestoreConfig
            // 
            btnRestoreConfig.BackColor = Color.LightBlue;
            btnRestoreConfig.Location = new Point(210, 78);
            btnRestoreConfig.Margin = new Padding(4, 3, 4, 3);
            btnRestoreConfig.Name = "btnRestoreConfig";
            btnRestoreConfig.Size = new Size(175, 29);
            btnRestoreConfig.TabIndex = 4;
            btnRestoreConfig.Text = "Przywróć Config";
            btnRestoreConfig.UseVisualStyleBackColor = false;
            btnRestoreConfig.Click += btnRestoreConfig_Click;
            // 
            // btnSaveBackup
            // 
            btnSaveBackup.BackColor = Color.Orange;
            btnSaveBackup.Location = new Point(18, 78);
            btnSaveBackup.Margin = new Padding(4, 3, 4, 3);
            btnSaveBackup.Name = "btnSaveBackup";
            btnSaveBackup.Size = new Size(175, 29);
            btnSaveBackup.TabIndex = 3;
            btnSaveBackup.Text = "Zapisz Backup";
            btnSaveBackup.UseVisualStyleBackColor = false;
            btnSaveBackup.Click += btnSaveBackup_Click;
            // 
            // btnBrowseVcfg
            // 
            btnBrowseVcfg.Location = new Point(548, 44);
            btnBrowseVcfg.Margin = new Padding(4, 3, 4, 3);
            btnBrowseVcfg.Name = "btnBrowseVcfg";
            btnBrowseVcfg.Size = new Size(88, 27);
            btnBrowseVcfg.TabIndex = 2;
            btnBrowseVcfg.Text = "Przeglądaj";
            btnBrowseVcfg.UseVisualStyleBackColor = true;
            btnBrowseVcfg.Click += btnBrowseVcfg_Click;
            // 
            // txtVcfgPath
            // 
            txtVcfgPath.Location = new Point(18, 46);
            txtVcfgPath.Margin = new Padding(4, 3, 4, 3);
            txtVcfgPath.Name = "txtVcfgPath";
            txtVcfgPath.Size = new Size(513, 23);
            txtVcfgPath.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 23);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(225, 15);
            label5.TabIndex = 0;
            label5.Text = "Ścieżka do cs2_user_convars_0_slot0.vcfg:";
            // 
            // btnHelp
            // 
            btnHelp.BackColor = Color.DodgerBlue;
            btnHelp.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            btnHelp.ForeColor = Color.White;
            btnHelp.Location = new Point(560, 444);
            btnHelp.Margin = new Padding(4, 3, 4, 3);
            btnHelp.Name = "btnHelp";
            btnHelp.Size = new Size(107, 35);
            btnHelp.TabIndex = 8;
            btnHelp.Text = "? HELP";
            btnHelp.UseVisualStyleBackColor = false;
            btnHelp.Click += btnHelp_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(681, 670);
            Controls.Add(btnHelp);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(lblStatus);
            Controls.Add(btnStart);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "Form1";
            Text = "CS2 Crosshair Randomizer";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numstopms).EndInit();
            ((System.ComponentModel.ISupportInitialize)numIterations).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.TextBox txtConfigPath;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.NumericUpDown numIterations;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtBindKey;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtActivationKey;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.CheckBox chkSensitivity;
        private System.Windows.Forms.CheckBox chkViewmodel;
        private System.Windows.Forms.CheckBox chkCrosshair;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button btnRestoreConfig;
        private System.Windows.Forms.Button btnSaveBackup;
        private System.Windows.Forms.Button btnBrowseVcfg;
        private System.Windows.Forms.TextBox txtVcfgPath;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnHelp;
        private Label label6;
        private NumericUpDown numstopms;
        private CheckBox ckevent;
    }
}