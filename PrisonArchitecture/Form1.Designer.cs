namespace PrisonArchitecture;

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
        components = new System.ComponentModel.Container();
        PrisonList = new System.Windows.Forms.ListBox();
        bindingSource1 = new System.Windows.Forms.BindingSource(components);
        ButtonPanel = new System.Windows.Forms.Panel();
        ChooseButton = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
        ButtonPanel.SuspendLayout();
        SuspendLayout();
        // 
        // PrisonList
        // 
        PrisonList.BackColor = System.Drawing.SystemColors.WindowFrame;
        PrisonList.BorderStyle = System.Windows.Forms.BorderStyle.None;
        PrisonList.Cursor = System.Windows.Forms.Cursors.Default;
        PrisonList.DataSource = bindingSource1;
        PrisonList.Dock = System.Windows.Forms.DockStyle.Top;
        PrisonList.FormattingEnabled = true;
        PrisonList.Location = new System.Drawing.Point(0, 0);
        PrisonList.Margin = new System.Windows.Forms.Padding(5);
        PrisonList.Name = "PrisonList";
        PrisonList.RightToLeft = System.Windows.Forms.RightToLeft.No;
        PrisonList.Size = new System.Drawing.Size(808, 480);
        PrisonList.TabIndex = 0;
        PrisonList.SelectedIndexChanged += PrisonList_SelectedIndexChanged;
        // 
        // ButtonPanel
        // 
        ButtonPanel.BackColor = System.Drawing.Color.Silver;
        ButtonPanel.Controls.Add(ChooseButton);
        ButtonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        ButtonPanel.Location = new System.Drawing.Point(0, 480);
        ButtonPanel.Name = "ButtonPanel";
        ButtonPanel.Size = new System.Drawing.Size(808, 2);
        ButtonPanel.TabIndex = 1;
        // 
        // ChooseButton
        // 
        ChooseButton.BackColor = System.Drawing.Color.SandyBrown;
        ChooseButton.Location = new System.Drawing.Point(253, 42);
        ChooseButton.Name = "ChooseButton";
        ChooseButton.Size = new System.Drawing.Size(325, 47);
        ChooseButton.TabIndex = 0;
        ChooseButton.Text = "Wybierz";
        ChooseButton.UseVisualStyleBackColor = false;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(808, 482);
        Controls.Add(ButtonPanel);
        Controls.Add(PrisonList);
        Text = "Form1";
        ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
        ButtonPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.Button ChooseButton;

    private System.Windows.Forms.Panel ButtonPanel;

    private System.Windows.Forms.BindingSource bindingSource1;

    private System.Windows.Forms.ListBox PrisonList;

    #endregion
}