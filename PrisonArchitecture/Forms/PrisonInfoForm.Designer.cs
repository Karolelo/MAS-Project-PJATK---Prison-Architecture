using System.ComponentModel;

namespace PrisonArchitecture.Forms;

partial class PrisonInfoForm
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PrisonInfoForm));
        tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
        button1 = new System.Windows.Forms.Button();
        button2 = new System.Windows.Forms.Button();
        button3 = new System.Windows.Forms.Button();
        label1 = new System.Windows.Forms.Label();
        tableLayoutPanel1.SuspendLayout();
        SuspendLayout();
        // 
        // tableLayoutPanel1
        // 
        tableLayoutPanel1.ColumnCount = 3;
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40.179718F));
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 59.820282F));
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 233F));
        tableLayoutPanel1.Controls.Add(button1, 0, 0);
        tableLayoutPanel1.Controls.Add(button2, 1, 1);
        tableLayoutPanel1.Controls.Add(button3, 2, 0);
        tableLayoutPanel1.Location = new System.Drawing.Point(0, 298);
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.RowCount = 2;
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        tableLayoutPanel1.Size = new System.Drawing.Size(800, 151);
        tableLayoutPanel1.TabIndex = 0;
        // 
        // button1
        // 
        button1.BackColor = System.Drawing.Color.SandyBrown;
        button1.Location = new System.Drawing.Point(3, 3);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(221, 69);
        button1.TabIndex = 0;
        button1.Text = "Fire employee";
        button1.UseVisualStyleBackColor = false;
        // 
        // button2
        // 
        button2.BackColor = System.Drawing.Color.SandyBrown;
        button2.Location = new System.Drawing.Point(230, 78);
        button2.Name = "button2";
        button2.Size = new System.Drawing.Size(333, 69);
        button2.TabIndex = 1;
        button2.Text = "Back";
        button2.UseVisualStyleBackColor = false;
        // 
        // button3
        // 
        button3.BackColor = System.Drawing.Color.SandyBrown;
        button3.Location = new System.Drawing.Point(569, 3);
        button3.Name = "button3";
        button3.Size = new System.Drawing.Size(228, 69);
        button3.TabIndex = 2;
        button3.Text = "Hire employee";
        button3.UseVisualStyleBackColor = false;
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        label1.ForeColor = System.Drawing.Color.DarkOrange;
        label1.Location = new System.Drawing.Point(53, 9);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(684, 58);
        label1.TabIndex = 1;
        label1.Text = "label1";
        label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
        // 
        // PrisonInfoForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackgroundImage = ((System.Drawing.Image)resources.GetObject("$this.BackgroundImage"));
        ClientSize = new System.Drawing.Size(814, 506);
        Controls.Add(label1);
        Controls.Add(tableLayoutPanel1);
        Text = "PrisonInfoForm";
        Load += PrisonInfoForm_Load;
        tableLayoutPanel1.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.Button button2;
    private System.Windows.Forms.Button button3;

    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    private System.Windows.Forms.Label label1;

    #endregion
}