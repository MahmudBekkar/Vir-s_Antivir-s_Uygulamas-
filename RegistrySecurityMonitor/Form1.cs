using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Windows.Forms;

namespace RegistrySecurityMonitor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void lblResult_Click(object sender, EventArgs e)
        {

        }
        private void WriteLog(string message)
        {
            txtHistory.AppendText(
                DateTime.Now.ToString("HH:mm:ss")
                + " - "
                + message
                + Environment.NewLine
            );
        }
        private void btnAddThreat_Click(object sender, EventArgs e)
        {
            RegistryKey key =
                Registry.CurrentUser.CreateSubKey(
                    @"Software\SecurityMonitor\TestThreat"
                );

            key.SetValue("ThreatName", "DemoThreat");
            key.SetValue("Active", "True");

            key.Close();

            lblResult.Text = "Status: Threat Added";

            WriteLog("Demo threat created.");
        }

        private void btnCheckSystem_Click(object sender, EventArgs e)
        {
            RegistryKey key =
                Registry.CurrentUser.OpenSubKey(
                    @"Software\SecurityMonitor\TestThreat"
                );

            if (key != null)
            {
                lblResult.Text = "Status: Threat Detected";

                WriteLog("Threat found.");

                key.Close();
            }
            else
            {
                lblResult.Text = "Status: System Safe";

                WriteLog("No threat detected.");
            }
        }
        private void btnRemoveThreat_Click(object sender, EventArgs e)
        {
            try
            {
                Registry.CurrentUser.DeleteSubKeyTree(
                    @"Software\SecurityMonitor\TestThreat"
                );

                lblResult.Text = "Status: Threat Removed";

                WriteLog("Threat removed successfully.");
            }
            catch
            {
                lblResult.Text = "Status: Nothing To Remove";

                WriteLog("No threat found.");
            }
        }
        private void txtHistory_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Registry Security Monitor";

            lblResult.Text = "Status: Ready";

            WriteLog("Application started.");
        }
    }

    
}
