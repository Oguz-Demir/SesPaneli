using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace SesPaneli
{
    public partial class Form1 : Form
    {
        private WaveOutEvent cableOutput;
        private WaveOutEvent localOutput;
        private AudioFileReader reader1;
        private AudioFileReader reader2;

        private int virtualCableDeviceNumber;
        private int localDeviceNumber;

        string soundFolder = @"D:\C# Eğitim\Demolar\SesPaneli\SesPaneli\Sesler";
        string configPath = "soundmap.json";

        Dictionary<string, string> jsonSoundMap = new Dictionary<string, string>();

        [DllImport("user32.dll")]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id,uint fsModifiers, Keys vk);

        [DllImport("user32.dll")]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        Dictionary<Button, string> soundMap = new Dictionary<Button, string>();

        public Form1()
        {
            InitializeComponent();

            // 🔹 Ayarları JSON'dan yükle
            var settings = SettingsManager.Load();
            virtualCableDeviceNumber = settings.VirtualCableDeviceNumber;
            localDeviceNumber = settings.LocalDeviceNumber;

            // 🔹 Ses eşleşmelerini yükle
            LoadSounds();

            // 🔹 Hotkey kayıtları
            RegisterHotKey(this.Handle, 0, 0, Keys.NumPad0);
            RegisterHotKey(this.Handle, 1, 0, Keys.NumPad1);
            RegisterHotKey(this.Handle, 2, 0, Keys.NumPad2);
            RegisterHotKey(this.Handle, 3, 0, Keys.NumPad3);
            RegisterHotKey(this.Handle, 4, 0, Keys.NumPad4);
            RegisterHotKey(this.Handle, 5, 0, Keys.NumPad5);
            RegisterHotKey(this.Handle, 6, 0, Keys.NumPad6);
            RegisterHotKey(this.Handle, 7, 0, Keys.NumPad7);
            RegisterHotKey(this.Handle, 8, 0, Keys.NumPad8);
            RegisterHotKey(this.Handle, 9, 0, Keys.NumPad9);

            // 🔹 İlk 10 buton için sağ tık event'i
            Button[] buttons =
            {
                button1, button2, button3, button4, button5,
                button6, button7, button8, button9, button10
            };

            foreach (var btn in buttons)
            {
                btn.MouseDown += Button_MouseDown;
            }

            // 🔹 Klasördeki tüm sesleri programa yükle
            LoadSoundLibrary();
            
        }
        
        private void LoadSounds()
        {
            if (!Directory.Exists(soundFolder))
            { Directory.CreateDirectory(soundFolder); }

            if (File.Exists(configPath))
            {
                string json = File.ReadAllText(configPath);
                jsonSoundMap = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
            }
            else
            {
                //Varsayılan
                jsonSoundMap = new Dictionary<string, string>()
                {
                    { "button1", "hayırAmk.wav" },
                    { "button2", "tabiEfendim.wav" },
                    { "button3", "MerhametEdinEfendim.wav" },
                    { "button4", "FatherHelp.wav" },
                    { "button5", "OhNo.mp4" },
                    { "button6", "Medic.mp4" },
                    { "button7", "iNeedHealing.wav" },
                    { "button8", "HaNey.wav" },
                    { "button9", "KonuşArtık.wav" },
                    { "button10", "Fahh.wav" }
                };
                SaveSounds();
            }
            soundMap[button1] = Path.Combine(soundFolder, jsonSoundMap["button1"]);
            soundMap[button2] = Path.Combine(soundFolder, jsonSoundMap["button2"]);
            soundMap[button3] = Path.Combine(soundFolder, jsonSoundMap["button3"]);
            soundMap[button4] = Path.Combine(soundFolder, jsonSoundMap["button4"]);
            soundMap[button5] = Path.Combine(soundFolder, jsonSoundMap["button5"]);
            soundMap[button6] = Path.Combine(soundFolder, jsonSoundMap["button6"]);
            soundMap[button7] = Path.Combine(soundFolder, jsonSoundMap["button7"]);
            soundMap[button8] = Path.Combine(soundFolder, jsonSoundMap["button8"]);
            soundMap[button9] = Path.Combine(soundFolder, jsonSoundMap["button9"]);
            soundMap[button10] = Path.Combine(soundFolder, jsonSoundMap["button10"]);


            foreach (var pair in soundMap)
            {
                if (!string.IsNullOrEmpty(pair.Value))
                {
                    pair.Key.Text = Path.GetFileNameWithoutExtension(pair.Value);
                }
            }
        }

        private void SaveSounds()
        {
            string json = JsonConvert.SerializeObject(jsonSoundMap, Formatting.Indented);
            File.WriteAllText(configPath, json);
        }

        //Butona ses seçme
        private void Button_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;

            Button btn = sender as Button;
            if (btn == null) return;

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = soundFolder;
            ofd.Filter = "Ses Dosyaları|*.wav;*.mp3;*.mp4";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string fileName = Path.GetFileName(ofd.FileName);
                string displayName = Path.GetFileNameWithoutExtension(ofd.FileName);

                jsonSoundMap[btn.Name] = fileName;
                soundMap[btn] = Path.Combine(soundFolder, fileName);

                btn.Text = displayName;

                SaveSounds();
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0312)
            {
                int id = m.WParam.ToInt32();

                switch (id)
                {
                    case 0: PlaySound(soundMap[button1]); break;
                    case 1: PlaySound(soundMap[button2]); break;
                    case 2: PlaySound(soundMap[button3]); break;
                    case 3: PlaySound(soundMap[button4]); break;
                    case 4: PlaySound(soundMap[button5]); break;
                    case 5: PlaySound(soundMap[button6]); break;
                    case 6: PlaySound(soundMap[button7]); break;
                    case 7: PlaySound(soundMap[button8]); break;
                    case 8: PlaySound(soundMap[button9]); break;
                    case 9: PlaySound(soundMap[button10]); break;
                }
            }
            base.WndProc(ref m);
        }

        private void PlaySound(string path)
        {

            try
            {
                if (!File.Exists(path))
                { MessageBox.Show("Ses dosyası bulunamadı: " + path); return; }

                cableOutput?.Stop();
                cableOutput?.Dispose();
                localOutput?.Stop();
                localOutput?.Dispose();
                reader1?.Dispose();
                reader2?.Dispose();

                reader1 = new AudioFileReader(path); // CABLE Input için
                reader2 = new AudioFileReader(path); // Kulaklık için
                reader1.Volume = trackBar1.Value / 100f;
                reader2.Volume = trackBar1.Value / 100f;

                cableOutput = new WaveOutEvent() { DeviceNumber = virtualCableDeviceNumber };
                cableOutput.Init(reader1);
                cableOutput.Play();

                localOutput = new WaveOutEvent() { DeviceNumber = localDeviceNumber };
                localOutput.Init(reader2);
                localOutput.Play();
            }
            catch (Exception ex)
            { MessageBox.Show("Ses çalınırken hata oluştu: " + ex.Message); }
        }

        private void button1_Click(object sender, EventArgs e)
            => PlaySound(soundMap[button1]);

        private void button2_Click(object sender, EventArgs e)
            => PlaySound(soundMap[button2]);

        private void button3_Click(object sender, EventArgs e)
            => PlaySound(soundMap[button3]);

        private void button4_Click(object sender, EventArgs e)
            => PlaySound(soundMap[button4]);

        private void button5_Click(object sender, EventArgs e)
            => PlaySound(soundMap[button5]);

        private void button6_Click(object sender, EventArgs e)
            => PlaySound(soundMap[button6]);

        private void button7_Click(object sender, EventArgs e)
            => PlaySound(soundMap[button7]);

        private void button8_Click(object sender, EventArgs e)
            => PlaySound(soundMap[button8]);

        private void button9_Click(object sender, EventArgs e)
            => PlaySound(soundMap[button9]);

        private void button10_Click(object sender, EventArgs e)
            => PlaySound(soundMap[button10]);

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            UnregisterHotKey(this.Handle, 0);
            UnregisterHotKey(this.Handle, 1);
            UnregisterHotKey(this.Handle, 2);
            UnregisterHotKey(this.Handle, 3);
            UnregisterHotKey(this.Handle, 4);
            UnregisterHotKey(this.Handle, 5);
            UnregisterHotKey(this.Handle, 6);
            UnregisterHotKey(this.Handle, 7);
            UnregisterHotKey(this.Handle, 8);
            UnregisterHotKey(this.Handle, 9);
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            textBox1.Text = trackBar1.Value.ToString();

            if (reader1 != null) reader1.Volume = trackBar1.Value / 100f;
            if (reader2 != null) reader2.Volume = trackBar1.Value / 100f;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out int val))
            {
                if (val >= trackBar1.Minimum && val <= trackBar1.Maximum)
                    trackBar1.Value = val;
            }
        }
        private void LoadSoundLibrary()
        {
            listBoxSounds.Items.Clear();

            var files = Directory.GetFiles(soundFolder)
                .Where(f => f.EndsWith(".wav") || f.EndsWith(".mp3") || f.EndsWith(".mp4"));

            foreach (var file in files)
            {
                listBoxSounds.Items.Add(Path.GetFileName(file));
            }
        }
        private void listBoxSounds_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxSounds.SelectedItem == null) return;

            string fileName = listBoxSounds.SelectedItem.ToString();
            string fullPath = Path.Combine(soundFolder, fileName);

            PlaySound(fullPath);
        }

        private void listBoxSounds_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxSounds.SelectedItem == null) return;

            string fileName = listBoxSounds.SelectedItem.ToString();
            string fullPath = Path.Combine(soundFolder, fileName);

            PlaySound(fullPath);
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            using (SettingsForm settings = new SettingsForm(
                virtualCableDeviceNumber,
                localDeviceNumber))
            {
                if (settings.ShowDialog() == DialogResult.OK)
                {
                    virtualCableDeviceNumber = settings.SelectedCableDevice;
                    localDeviceNumber = settings.SelectedLocalDevice;

                    MessageBox.Show("Ses çıkış cihazları güncellendi.");
                }
            }
        }

        private void listBoxSounds_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}
