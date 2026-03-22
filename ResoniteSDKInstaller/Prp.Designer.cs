using System.ComponentModel;

namespace ResoniteSDKInstaller;

partial class Prp
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        progressBar1 = new System.Windows.Forms.ProgressBar();
        button1 = new System.Windows.Forms.Button();
        label1 = new System.Windows.Forms.Label();
        SuspendLayout();
        // 
        // progressBar1
        // 
        progressBar1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
        progressBar1.ForeColor = System.Drawing.SystemColors.ControlDark;
        progressBar1.Location = new System.Drawing.Point(12, 164);
        progressBar1.Name = "progressBar1";
        progressBar1.Size = new System.Drawing.Size(137, 10);
        progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
        progressBar1.TabIndex = 0;
        // 
        // button1
        // 
        button1.Enabled = false;
        button1.Location = new System.Drawing.Point(12, 183);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(137, 33);
        button1.TabIndex = 1;
        button1.Text = "Finish";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // label1
        // 
        label1.Enabled = false;
        label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.ForeColor = System.Drawing.Color.Lime;
        label1.Location = new System.Drawing.Point(55, 130);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(54, 23);
        label1.TabIndex = 2;
        label1.Text = "Done!";
        label1.Visible = false;
        // 
        // Prp
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(161, 228);
        Controls.Add(label1);
        Controls.Add(button1);
        Controls.Add(progressBar1);
        Text = "Progress";
        ResumeLayout(false);
    }

    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.ProgressBar progressBar1;

    #endregion
}