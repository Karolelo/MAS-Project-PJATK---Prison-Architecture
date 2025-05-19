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
        PrisonerList = new System.Windows.Forms.ListBox();
        bindingSource1 = new System.Windows.Forms.BindingSource(components);
        ButtonPanel = new System.Windows.Forms.Panel();
        ChooseButton = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
        ButtonPanel.SuspendLayout();
        SuspendLayout();
        // 
        // PrisonerList
        // 
        PrisonerList.BackColor = System.Drawing.SystemColors.WindowFrame;
        PrisonerList.BorderStyle = System.Windows.Forms.BorderStyle.None;
        PrisonerList.Cursor = System.Windows.Forms.Cursors.WaitCursor;
        PrisonerList.Dock = System.Windows.Forms.DockStyle.Top;
        PrisonerList.FormattingEnabled = true;
        PrisonerList.Location = new System.Drawing.Point(0, 0);
        PrisonerList.Margin = new System.Windows.Forms.Padding(5);
        PrisonerList.Name = "PrisonerList";
        PrisonerList.RightToLeft = System.Windows.Forms.RightToLeft.No;
        PrisonerList.Size = new System.Drawing.Size(800, 340);
        PrisonerList.TabIndex = 0;
        PrisonerList.UseWaitCursor = true;
        // 
        // ButtonPanel
        // 
        ButtonPanel.BackColor = System.Drawing.Color.Silver;
        ButtonPanel.Controls.Add(ChooseButton);
        ButtonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        ButtonPanel.Location = new System.Drawing.Point(0, 340);
        ButtonPanel.Name = "ButtonPanel";
        ButtonPanel.Size = new System.Drawing.Size(800, 110);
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
        ChooseButton.Click += ChooseButton_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(ButtonPanel);
        Controls.Add(PrisonerList);
        Text = "Form1";
        ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
        ButtonPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.Button ChooseButton;

    private System.Windows.Forms.Panel ButtonPanel;

    private System.Windows.Forms.BindingSource bindingSource1;

    private System.Windows.Forms.ListBox PrisonerList;

    #endregion
}