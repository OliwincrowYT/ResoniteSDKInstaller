namespace ResoniteSDKInstaller;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
        button1 = new System.Windows.Forms.Button();
        label1 = new System.Windows.Forms.Label();
        checkBox1 = new System.Windows.Forms.CheckBox();
        button2 = new System.Windows.Forms.Button();
        button3 = new System.Windows.Forms.Button();
        Project = new System.Windows.Forms.Label();
        panel1 = new System.Windows.Forms.Panel();
        panel1.SuspendLayout();
        SuspendLayout();
        // 
        // button1
        // 
        button1.Location = new System.Drawing.Point(485, 30);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(30, 30);
        button1.TabIndex = 0;
        button1.Text = "...";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // label1
        // 
        label1.Location = new System.Drawing.Point(12, 39);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(100, 23);
        label1.TabIndex = 1;
        label1.Text = "Unity Project:";
        // 
        // checkBox1
        // 
        checkBox1.Checked = true;
        checkBox1.CheckState = System.Windows.Forms.CheckState.Checked;
        checkBox1.Location = new System.Drawing.Point(12, 77);
        checkBox1.Name = "checkBox1";
        checkBox1.Size = new System.Drawing.Size(77, 24);
        checkBox1.TabIndex = 2;
        checkBox1.Text = "Beta";
        checkBox1.UseVisualStyleBackColor = true;
        // 
        // button2
        // 
        button2.Location = new System.Drawing.Point(458, 350);
        button2.Name = "button2";
        button2.Size = new System.Drawing.Size(57, 27);
        button2.TabIndex = 3;
        button2.Text = "Install";
        button2.UseVisualStyleBackColor = true;
        button2.Click += Install_Click;
        // 
        // button3
        // 
        button3.Location = new System.Drawing.Point(12, 350);
        button3.Name = "button3";
        button3.Size = new System.Drawing.Size(68, 27);
        button3.TabIndex = 4;
        button3.Text = "Default";
        button3.UseVisualStyleBackColor = true;
        button3.Click += button3_Click;
        // 
        // Project
        // 
        Project.Location = new System.Drawing.Point(-2, 7);
        Project.Name = "Project";
        Project.Size = new System.Drawing.Size(329, 23);
        Project.TabIndex = 5;
        Project.Text = "Project";
        // 
        // panel1
        // 
        panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
        panel1.Controls.Add(Project);
        panel1.Location = new System.Drawing.Point(118, 30);
        panel1.Name = "panel1";
        panel1.Size = new System.Drawing.Size(355, 32);
        panel1.TabIndex = 6;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(527, 389);
        Controls.Add(panel1);
        Controls.Add(button3);
        Controls.Add(button2);
        Controls.Add(checkBox1);
        Controls.Add(label1);
        Controls.Add(button1);
        Text = "Resonite SDK Installer v0.0.1";
        panel1.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label Project;
    private System.Windows.Forms.Panel panel1;

    private System.Windows.Forms.Button button2;
    private System.Windows.Forms.Button button3;

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.CheckBox checkBox1;

    private System.Windows.Forms.Button button1;

    #endregion
}