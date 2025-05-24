using System.ComponentModel;

namespace PrisonArchitecture;

partial
    
    
    
    class Form1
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
        listOfPrisons1 = new PrisonArchitecture.Controls.ListOfPrisons();
        SuspendLayout();
        // 
        // listOfPrisons1
        // 
        listOfPrisons1.Location = new System.Drawing.Point(-2, -8);
        listOfPrisons1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
        listOfPrisons1.Name = "listOfPrisons1";
        listOfPrisons1.Size = new System.Drawing.Size(815, 380);
        listOfPrisons1.TabIndex = 0;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(815, 466);
        Controls.Add(listOfPrisons1);
        Text = "Form1";
        ResumeLayout(false);
    }

    private PrisonArchitecture.Controls.ListOfPrisons listOfPrisons1;

    #endregion
}