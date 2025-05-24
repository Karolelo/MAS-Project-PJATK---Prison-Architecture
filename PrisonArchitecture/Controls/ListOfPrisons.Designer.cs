using System.ComponentModel;

namespace PrisonArchitecture.Controls;

partial class ListOfPrisons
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

    #region Component Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        ListOfPrisoners = new System.Windows.Forms.ListView();
        SuspendLayout();
        // 
        // ListOfPrisoners
        // 
        ListOfPrisoners.BackColor = System.Drawing.SystemColors.ScrollBar;
        ListOfPrisoners.Dock = System.Windows.Forms.DockStyle.Fill;
        ListOfPrisoners.Location = new System.Drawing.Point(0, 0);
        ListOfPrisoners.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
        ListOfPrisoners.MultiSelect = false;
        ListOfPrisoners.Name = "ListOfPrisoners";
        ListOfPrisoners.Size = new System.Drawing.Size(158, 16);
        ListOfPrisoners.TabIndex = 1;
        ListOfPrisoners.UseCompatibleStateImageBehavior = false;
        // 
        // ListOfPrisons
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        Controls.Add(ListOfPrisoners);
        Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
        Size = new System.Drawing.Size(158, 16);
        ResumeLayout(false);
    }

    private System.Windows.Forms.ListView ListOfPrisoners;

    #endregion
}