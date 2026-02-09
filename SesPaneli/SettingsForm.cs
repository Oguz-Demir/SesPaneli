using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SesPaneli
{
    public partial class SettingsForm : Form
    {
        public int SelectedCableDevice { get; private set; }
        public int SelectedLocalDevice { get; private set; }

        public SettingsForm(int currentCable, int currentLocal)
        {
            InitializeComponent();
            LoadDevices();

            comboCable.SelectedIndex = currentCable;
            comboLocal.SelectedIndex = currentLocal;
        }

        private void LoadDevices()
        {
            for (int i = 0; i < WaveOut.DeviceCount; i++)
            {
                var caps = WaveOut.GetCapabilities(i);
                comboCable.Items.Add($"{i} - {caps.ProductName}");
                comboLocal.Items.Add($"{i} - {caps.ProductName}");
            }
        }

        

        private void SettingsForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SelectedCableDevice = comboCable.SelectedIndex;
            SelectedLocalDevice = comboLocal.SelectedIndex;

            var settings = new AppSettings
            {
                VirtualCableDeviceNumber = SelectedCableDevice,
                LocalDeviceNumber = SelectedLocalDevice
            };

            SettingsManager.Save(settings);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
