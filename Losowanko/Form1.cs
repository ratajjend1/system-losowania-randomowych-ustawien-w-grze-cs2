using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Losowanko
{
    public partial class Form1 : Form
    {
        [DllImport("user32.dll")]
        private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        [StructLayout(LayoutKind.Sequential)]
        struct INPUT
        {
            public uint type;
            public InputUnion u;
        }

        [StructLayout(LayoutKind.Explicit)]
        struct InputUnion
        {
            [FieldOffset(0)]
            public MOUSEINPUT mi;
            [FieldOffset(0)]
            public KEYBDINPUT ki;
            [FieldOffset(0)]
            public HARDWAREINPUT hi;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct HARDWAREINPUT
        {
            public uint uMsg;
            public ushort wParamL;
            public ushort wParamH;
        }

        const uint INPUT_KEYBOARD = 1;
        const uint KEYEVENTF_KEYUP = 0x0002;

        private Random random = new Random();
        private Thread listenerThread;
        private bool isRunning = false;

        private string configPath = @"D:\SteamLibrary\steamapps\common\Counter-Strike Global Offensive\game\csgo\cfg\losowanko.cfg";
        private char activationKey = 'G';
        private char bindKey = 'J';
        private int iterations = 10;
        private int przerwa = 60;

        public Form1()
        {
            InitializeComponent();
            this.FormClosing += Form1_FormClosing;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtConfigPath.Text = configPath;
            txtActivationKey.Text = activationKey.ToString();
            txtBindKey.Text = bindKey.ToString();
            numIterations.Value = iterations;
            numstopms.Value = przerwa;

            string defaultSteamPath = @"C:\Program Files (x86)\Steam\userdata";
            if (Directory.Exists(defaultSteamPath))
            {
                txtVcfgPath.Text = defaultSteamPath;
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!isRunning)
            {
                configPath = txtConfigPath.Text;
                activationKey = txtActivationKey.Text.ToUpper()[0];
                bindKey = txtBindKey.Text.ToUpper()[0];
                iterations = (int)numIterations.Value;
                przerwa = (int)numstopms.Value;

                isRunning = true;
                btnStart.Text = "Stop";
                btnStart.BackColor = System.Drawing.Color.Red;
                lblStatus.Text = "Status: Aktywny";
                lblStatus.ForeColor = System.Drawing.Color.Green;

                listenerThread = new Thread(ListenForKey);
                listenerThread.IsBackground = true;
                listenerThread.Start();
            }
            else
            {
                StopListener();
            }
        }

        private void StopListener()
        {
            isRunning = false;
            btnStart.Text = "Start";
            btnStart.BackColor = System.Drawing.Color.Green;
            lblStatus.Text = "Status: Nieaktywny";
            lblStatus.ForeColor = System.Drawing.Color.Red;
        }

        private void ListenForKey()
        {
            while (isRunning)
            {
                if ((GetAsyncKeyState(activationKey) & 1) != 0)
                {
                    UpdateLog($"Klawisz {activationKey} naciśnięty! Generuję {iterations} crosshairów...");

                    for (int i = 0; i < iterations; i++)
                    {
                        GenerateCrosshair();
                        PressBind();
                        Thread.Sleep(przerwa);
                    }

                    UpdateLog("Zakończono generowanie!");
                }
                Thread.Sleep(50);
            }
        }

        private void GenerateCrosshair()
        {
            try
            {
                using (StreamWriter file = new StreamWriter(configPath, false))
                {
                    file.WriteLine("bind \"w\" \"+forward_c\"");
                    file.WriteLine("bind \"a\" \"+left_c\"");
                    file.WriteLine("bind \"s\" \"+back_c\"");
                    file.WriteLine("bind \"d\" \"+right_c\"");
                    file.WriteLine("");
                    file.WriteLine("alias \"+forward_c\" \"+forward\"");
                    file.WriteLine("alias \"+left_c\" \"+left\"");
                    file.WriteLine("alias \"+back_c\" \"+back\"");
                    file.WriteLine("alias \"+right_c\" \"+right\"");
                    file.WriteLine("");
                    file.WriteLine("alias \"-forward_c\" \"-forward; alias t_2 forward_cancel\"");
                    file.WriteLine("alias \"-left_c\" \"-left; alias t_2 left_cancel\"");
                    file.WriteLine("alias \"-back_c\" \"-back; alias t_2 back_cancel\"");
                    file.WriteLine("alias \"-right_c\" \"-right; alias t_2 right_cancel\"");
                    file.WriteLine("");
                    file.WriteLine("alias \"forward_cancel\" \"reset_t_2;-forward\"");
                    file.WriteLine("alias \"left_cancel\" \"reset_t_2;-left\"");
                    file.WriteLine("alias \"back_cancel\" \"reset_t_2;-back\"");
                    file.WriteLine("alias \"right_cancel\" \"reset_t_2;-right\"");
                    file.WriteLine("-forward");
                    file.WriteLine($"\t\tm_pitch \t\t\"0.022000\"");
                    file.WriteLine($"\t\tm_yaw \t\t\"0.022000\"");

                    if (chkCrosshair.Checked)
                    {
                        file.WriteLine($"\t\t\"cl_crosshair_drawoutline\"\t\t\"{(RandBool() ? "true" : "false")}\"");
                        file.WriteLine($"\t\t\"cl_crosshair_recoil\"\t\t\"{(RandBool() ? "true" : "false")}\"");
                        file.WriteLine($"\t\t\"cl_crosshairdot\"\t\t\"{(RandBool() ? "true" : "false")}\"");
                        file.WriteLine($"\t\t\"cl_crosshairgap_useweaponvalue\"\t\t\"{(RandBool() ? "true" : "false")}\"");
                        file.WriteLine($"\t\t\"cl_crosshairusealpha\"\t\t\"{(RandBool() ? "true" : "false")}\"");

                        file.WriteLine($"\t\t\"cl_crosshair_dynamic_maxdist_splitratio\"\t\t\"{RandFloat(-999.0f, 999.0f):F6}\"");
                        file.WriteLine($"\t\t\"cl_crosshair_dynamic_splitalpha_innermod\"\t\t\"{RandFloat(-999.0f, 999.0f):F6}\"");
                        file.WriteLine($"\t\t\"cl_crosshair_dynamic_splitalpha_outermod\"\t\t\"{RandFloat(-999.0f, 999.0f):F6}\"");
                        file.WriteLine($"\t\t\"cl_crosshair_outlinethickness\"\t\t\"{RandFloat(-999.0f, 999.0f):F6}\"");
                        file.WriteLine($"\t\t\"cl_crosshairalpha\"\t\t\"{RandFloat(0.0f, 255.0f):F6}\"");
                        file.WriteLine($"\t\t\"cl_crosshairgap\"\t\t\"{RandFloat(-700.0f, 700.0f):F6}\"");
                        file.WriteLine($"\t\t\"cl_crosshairsize\"\t\t\"{RandFloat(-10.0f, 700.0f):F6}\"");
                        file.WriteLine($"\t\t\"cl_crosshairthickness\"\t\t\"{RandFloat(-999.0f, 999.0f):F6}\"");

                        file.WriteLine($"\t\t\"cl_crosshaircolor_r\"\t\t\"{RandInt(0, 255)}\"");
                        file.WriteLine($"\t\t\"cl_crosshaircolor_g\"\t\t\"{RandInt(0, 255)}\"");
                        file.WriteLine($"\t\t\"cl_crosshaircolor_b\"\t\t\"{RandInt(0, 255)}\"");
                    }

                    if (chkViewmodel.Checked)
                    {
                        file.WriteLine($"\t\t\"viewmodel_offset_x\"\t\t\"{RandFloat(-2.0f, 2.5f):F6}\"");
                        file.WriteLine($"\t\t\"viewmodel_offset_y\"\t\t\"{RandFloat(-2.0f, 2.0f):F6}\"");
                        file.WriteLine($"\t\t\"viewmodel_offset_z\"\t\t\"{RandFloat(-2.0f, 2.0f):F6}\"");
                        file.WriteLine($"\t\t\"viewmodel_fov\"\t\t\"{RandInt(54, 68)}\"");
                        if (RandBool())
                        {
                            file.WriteLine("\t\t\"switchhands\"");
                        }
                    }

                    if (chkSensitivity.Checked)
                    {
                        file.WriteLine($"\t\t\"sensitivity\"\t\t\"{RandFloat(0.1f, 5.0f):F6}\"");
                    }
                    for (int i = 0; i < iterations; i++)
                        { 
                        if(i< iterations-1)
                        { }
                        else {
                            if (ckevent.Checked)
                            {
                                if (RandBoolweighted(20))
                                {
                                    UpdateLog("EVENT AKTYWOWANY!");
                                    file.WriteLine($"\t\tbind w \t\t\"+back\"");
                                    file.WriteLine($"\t\tbind s \t\t\"+forward\"");
                                    file.WriteLine($"\t\tbind a \t\t\"+right\"");
                                    file.WriteLine($"\t\tbind d \t\t\"+left\"");
                                    return;
                                }
                                if (RandBoolweighted(20))
                                {
                                    file.WriteLine($"\t\tunbind w");
                                    file.WriteLine($"\t\t+forward");
                                    return;
                                }
                                if(RandBoolweighted(20))
                                {
                                    file.WriteLine($"\t\tm_pitch \t\t\"-0.022000\"");
                                    file.WriteLine($"\t\tm_yaw \t\t\"-0.022000\"");
                                    return;
                                }
                                if (RandBoolweighted(20))
                                {
                                    file.WriteLine($"\t\tunbind shift");
                                    file.WriteLine($"\t\t+sprint");
                                    return;
                                }
                                if (RandBoolweighted(20))
                                {
                                    file.WriteLine($"\t\tunbind shift");
                                    return;
                                }
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                UpdateLog($"Błąd: {ex.Message}");
            }
        }

        private void PressBind()
        {
            INPUT[] inputs = new INPUT[2];

            inputs[0] = new INPUT();
            inputs[0].type = INPUT_KEYBOARD;
            inputs[0].u.ki.wVk = (ushort)bindKey;

            inputs[1] = new INPUT();
            inputs[1].type = INPUT_KEYBOARD;
            inputs[1].u.ki.wVk = (ushort)bindKey;
            inputs[1].u.ki.dwFlags = KEYEVENTF_KEYUP;

            SendInput(2, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

        private float RandFloat(float min, float max)
        {
            return (float)(random.NextDouble() * (max - min) + min);
        }

        private int RandInt(int min, int max)
        {
            return random.Next(min, max + 1);
        }

        private bool RandBool()
        {
            return random.Next(2) == 1;
        }
        private bool RandBoolweighted(float trueChance)
        {
            return RandInt(1, 100) <= trueChance;
        }

        private void UpdateLog(string message)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action(() => UpdateLog(message)));
            }
            else
            {
                txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\r\n");
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Config files (*.cfg)|*.cfg";
            sfd.FileName = "losowanko.cfg";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                txtConfigPath.Text = sfd.FileName;
            }
        }

        private void btnBrowseVcfg_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "VCFG files (*.vcfg)|*.vcfg|All files (*.*)|*.*";
            ofd.FileName = "cs2_user_convars_0_slot0.vcfg";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtVcfgPath.Text = ofd.FileName;
            }
        }

        private void btnSaveBackup_Click(object sender, EventArgs e)
        {
            try
            {
                string originalPath = txtVcfgPath.Text;

                if (!File.Exists(originalPath))
                {
                    UpdateLog("Błąd: Plik nie istnieje!");
                    MessageBox.Show("Plik nie istnieje! Sprawdź ścieżkę.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string cfgFolder = Path.GetDirectoryName(configPath);
                string backupPath = Path.Combine(cfgFolder, "losowanko_backup.cfg");

                File.Copy(originalPath, backupPath, true);

                UpdateLog($"Backup zapisany: {backupPath}");
                MessageBox.Show($"Backup został zapisany!\n\nW grze wpisz:\nexec losowanko_backup", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                UpdateLog($"Błąd podczas zapisywania backupu: {ex.Message}");
                MessageBox.Show($"Błąd: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRestoreConfig_Click(object sender, EventArgs e)
        {
            try
            {
                string cfgFolder = Path.GetDirectoryName(configPath);
                string backupPath = Path.Combine(cfgFolder, "losowanko_backup.cfg");

                if (!File.Exists(backupPath))
                {
                    UpdateLog("Błąd: Backup nie istnieje!");
                    MessageBox.Show("Backup nie istnieje!\nNajpierw zapisz backup.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                File.Copy(backupPath, configPath, true);

                using (StreamWriter file = new StreamWriter(configPath, true))
                {
                    file.WriteLine("");
                    file.WriteLine("-sprint");
                    file.WriteLine("exec save1");
                }

                // save orgianlnego cfg
                string save1Path = Path.Combine(cfgFolder, "save1.cfg");
                using (StreamWriter file = new StreamWriter(save1Path, false))
                {
                    file.WriteLine("bind \"w\" \"+forward_c\"");
                    file.WriteLine("bind \"a\" \"+left_c\"");
                    file.WriteLine("bind \"s\" \"+back_c\"");
                    file.WriteLine("bind \"d\" \"+right_c\"");
                    file.WriteLine("");
                    file.WriteLine("alias \"+forward_c\" \"+forward\"");
                    file.WriteLine("alias \"+left_c\" \"+left\"");
                    file.WriteLine("alias \"+back_c\" \"+back\"");
                    file.WriteLine("alias \"+right_c\" \"+right\"");
                    file.WriteLine("");
                    file.WriteLine("alias \"-forward_c\" \"-forward; alias t_2 forward_cancel\"");
                    file.WriteLine("alias \"-left_c\" \"-left; alias t_2 left_cancel\"");
                    file.WriteLine("alias \"-back_c\" \"-back; alias t_2 back_cancel\"");
                    file.WriteLine("alias \"-right_c\" \"-right; alias t_2 right_cancel\"");
                    file.WriteLine("");
                    file.WriteLine("alias \"forward_cancel\" \"reset_t_2;-forward\"");
                    file.WriteLine("alias \"left_cancel\" \"reset_t_2;-left\"");
                    file.WriteLine("alias \"back_cancel\" \"reset_t_2;-back\"");
                    file.WriteLine("alias \"right_cancel\" \"reset_t_2;-right\"");
                    file.WriteLine("bind \"shift\" \"+sprint\"");
                    file.WriteLine("-forward");
                    file.WriteLine($"\t\tm_pitch \t\t\"0.022000\"");
                    file.WriteLine($"\t\tm_yaw \t\t\"0.022000\"");
                }

                PressBind();

                UpdateLog("Config przywrócony i załadowany w grze!");
                MessageBox.Show("Config zostal przywrocony!", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                UpdateLog($"Błąd podczas przywracania: {ex.Message}");
                MessageBox.Show($"Błąd: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            string helpText =
                @"
       CS2 CROSSHAIR RANDOMIZER - POMOC

KONFIGURACJA W GRZE:
-----------------------------------------------
1. Otworz konsole w CS2
2. Wpisz: bind X ""exec losowanko""
   (zamien X na wybrany klawisz)

SCIEZKI:
-----------------------------------------------
* CFG Path - sciezka do pliku losowanko.cfg
  (tam gdzie gra CS2)

* VCFG Path - sciezka do pliku ustawien Steam
  (C:\Program Files (x86)\Steam\userdata\
   TWOJE_STEAM_ID\730\local\cfg\
   cs2_user_convars_0_slot0.vcfg)

USTAWIENIA KLAWISZY:
-----------------------------------------------
* Klawisz aktywacji - klawisz w programie
  ktory uruchamia losowanie

* Klawisz bindu - klawisz ktory program
  naciska (ten sam co bind w grze)

* Liczba iteracji - ile razy losowac

CO LOSOWAC:
-----------------------------------------------
* Crosshair - losowy celownik
* Viewmodel - losowy model broni + FOV
* Sensitivity - losowa czulosc myszy

BACKUP:
-----------------------------------------------
* Zapisz Backup - zapisuje aktualny config
  przed losowaniem (exec losowanko_backup)

* Przywroc Config - przywraca zapisany
  backup do oryginalnego pliku


             MILEJ ZABAWY!
";

            MessageBox.Show(helpText, "Pomoc - CS2 Randomizer", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            isRunning = false;
        }

        private void txtConfigPath_TextChanged(object sender, EventArgs e)
        {

        }
    }
}