namespace ResoniteSDKInstaller;
using System;
using System.IO;
using System.Windows.Forms;
using System.IO.Compression;
using System.Net.Http;
using System.Net.Http.Json;
using System.Collections.Generic; // Added for List support

public partial class Form1 : Form
{
    private string Unity_Project;

    public Form1()
    {
        InitializeComponent();
    }

    private async Task InstallLatestResoniteSDK(string unityProjectPath)
    {
        // CHANGED: Using /tags because this repo has no official /releases/latest
        string repo = "Yellow-Dog-Man/Resonite.UnitySDK";
        string apiUrl = $"https://api.github.com/repos/{repo}/tags";

        using (HttpClient client = new HttpClient())
        {
            client.DefaultRequestHeaders.Add("User-Agent", "Resonite-SDK-Installer");

            // 1. Get the list of tags (the first one is the most recent)
            var tags = await client.GetFromJsonAsync<List<GitHubTag>>(apiUrl);
        
            if (tags != null && tags.Count > 0)
            {
                // 2. Get the zip link from the latest tag
                string downloadUrl = tags[0].zipball_url; 
                
                string targetFolder = Path.Combine(unityProjectPath, "Assets", "ResoniteSDK");
                await DownloadAndExtractAsync(downloadUrl, targetFolder);
            }
            else
            {
                throw new Exception("No versions found in the repository.");
            }
        }
    }

    private async Task DownloadAndExtractAsync(string downloadUrl, string targetFolder)
    {
        using (HttpClient client = new HttpClient())
        {
            client.DefaultRequestHeaders.Add("User-Agent", "Resonite-Installer");

            string tempZip = Path.Combine(Path.GetTempPath(), "sdk_temp.zip");
            
            // Download the file
            var bytes = await client.GetByteArrayAsync(downloadUrl);
            await File.WriteAllBytesAsync(tempZip, bytes);

            // Clear old folder
            if (Directory.Exists(targetFolder)) Directory.Delete(targetFolder, true);

            // Extract to temp location
            string extractTemp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            await Task.Run(() => ZipFile.ExtractToDirectory(tempZip, extractTemp));

            // Move the inner folder to the final location
            string[] directories = Directory.GetDirectories(extractTemp);
            if (directories.Length > 0)
            {
                Directory.Move(directories[0], targetFolder);
            }

            // Cleanup
            File.Delete(tempZip);
            Directory.Delete(extractTemp, true);
        }
    }

    // UPDATED MODEL: This matches the /tags API response
    public class GitHubTag 
    {
        public string zipball_url { get; set; }
    }

    private void button1_Click(object sender, EventArgs e)
    {
        using (FolderBrowserDialog fbd = new FolderBrowserDialog())
        {
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                Unity_Project = fbd.SelectedPath;
                Project.Text = Unity_Project;
            }
        }
    }

    private async void Install_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(Unity_Project))
        {
            MessageBox.Show("Please select a Unity project first.");
            return;
        }

        var prp = new Prp();
        prp.Show();

        try 
        {
            // Clean up the meta file if it exists
            string metaFile = Path.Combine(Unity_Project, "Assets", "ResoniteSDK.meta");
            if (File.Exists(metaFile)) File.Delete(metaFile);

            await InstallLatestResoniteSDK(Unity_Project);
            prp.Done();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Installation Error: " + ex.Message);
            prp.Close();
        }
    }

    private void button3_Click(object sender, EventArgs e)
    {
        checkBox1.Checked = true;
        Unity_Project = "Project"; // Note: This will fail unless "Project" is a real folder
        Project.Text = Unity_Project;
    }
}
