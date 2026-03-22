namespace ResoniteSDKInstaller;
using System;                   // For EventArgs
using System.IO;                // For Directory
using System.Windows.Forms;     // For Form, FolderBrowserDialog, DialogResult, ShowDialog


public partial class Prp : Form
{
    public Prp()
    {
        InitializeComponent();
    }

    private void button1_Click(object sender, EventArgs e)
    {
        this.Close();
    }

    public void Done()
    {
        label1.Visible = true;
        button1.Enabled = true;
    }
}