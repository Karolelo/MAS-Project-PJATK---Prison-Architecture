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
        buttonFire = new System.Windows.Forms.Button();
        buttonBack = new System.Windows.Forms.Button();
        buttonHire = new System.Windows.Forms.Button();
        labelNamePrison = new System.Windows.Forms.Label();
        labelEmployeeNum = new System.Windows.Forms.Label();
        labelPrsionType = new System.Windows.Forms.Label();
        labelAddress = new System.Windows.Forms.Label();
        tableLayoutPanel1.SuspendLayout();
        SuspendLayout();
        // 
        // tableLayoutPanel1
        // 
        tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
        tableLayoutPanel1.ColumnCount = 3;
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40.179718F));
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 59.820282F));
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 233F));
        tableLayoutPanel1.Controls.Add(buttonFire, 0, 0);
        tableLayoutPanel1.Controls.Add(buttonBack, 1, 1);
        tableLayoutPanel1.Controls.Add(buttonHire, 2, 0);
        tableLayoutPanel1.Location = new System.Drawing.Point(0, 298);
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.RowCount = 2;
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        tableLayoutPanel1.Size = new System.Drawing.Size(800, 151);
        tableLayoutPanel1.TabIndex = 0;
        // 
        // buttonFire
        // 
        buttonFire.BackColor = System.Drawing.Color.SandyBrown;
        buttonFire.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)((byte)64)), ((int)((byte)64)), ((int)((byte)64)));
        buttonFire.Location = new System.Drawing.Point(3, 3);
        buttonFire.Name = "buttonFire";
        buttonFire.Size = new System.Drawing.Size(221, 69);
        buttonFire.TabIndex = 0;
        buttonFire.Text = "Fire employee";
        buttonFire.UseVisualStyleBackColor = false;
        // 
        // buttonBack
        // 
        buttonBack.BackColor = System.Drawing.Color.SandyBrown;
        buttonBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)((byte)64)), ((int)((byte)64)), ((int)((byte)64)));
        buttonBack.Location = new System.Drawing.Point(230, 78);
        buttonBack.Name = "buttonBack";
        buttonBack.Size = new System.Drawing.Size(333, 69);
        buttonBack.TabIndex = 1;
        buttonBack.Text = "Back";
        buttonBack.UseVisualStyleBackColor = false;
        buttonBack.Click += buttonBack_Click;
        // 
        // buttonHire
        // 
        buttonHire.BackColor = System.Drawing.Color.SandyBrown;
        buttonHire.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)((byte)64)), ((int)((byte)64)), ((int)((byte)64)));
        buttonHire.Location = new System.Drawing.Point(569, 3);
        buttonHire.Name = "buttonHire";
        buttonHire.Size = new System.Drawing.Size(228, 69);
        buttonHire.TabIndex = 2;
        buttonHire.Text = "Hire employee";
        buttonHire.UseVisualStyleBackColor = false;
        // 
        // labelNamePrison
        // 
        labelNamePrison.BackColor = System.Drawing.Color.Transparent;
        labelNamePrison.Font = new System.Drawing.Font("Segoe UI", 12.8F, System.Drawing.FontStyle.Bold);
        labelNamePrison.ForeColor = System.Drawing.Color.DarkOrange;
        labelNamePrison.Location = new System.Drawing.Point(53, 9);
        labelNamePrison.Name = "labelNamePrison";
        labelNamePrison.Size = new System.Drawing.Size(684, 58);
        labelNamePrison.TabIndex = 1;
        labelNamePrison.Text = "label1";
        labelNamePrison.TextAlign = System.Drawing.ContentAlignment.TopCenter;
        // 
        // labelEmployeeNum
        // 
        labelEmployeeNum.BackColor = System.Drawing.Color.Transparent;
        labelEmployeeNum.ForeColor = System.Drawing.Color.Orange;
        labelEmployeeNum.Location = new System.Drawing.Point(20, 99);
        labelEmployeeNum.Name = "labelEmployeeNum";
        labelEmployeeNum.Size = new System.Drawing.Size(157, 38);
        labelEmployeeNum.TabIndex = 2;
        labelEmployeeNum.Text = "Number of employee";
        labelEmployeeNum.TextAlign = System.Drawing.ContentAlignment.TopCenter;
        // 
        // labelPrsionType
        // 
        labelPrsionType.BackColor = System.Drawing.Color.Transparent;
        labelPrsionType.ForeColor = System.Drawing.Color.Orange;
        labelPrsionType.Location = new System.Drawing.Point(20, 186);
        labelPrsionType.Name = "labelPrsionType";
        labelPrsionType.Size = new System.Drawing.Size(156, 47);
        labelPrsionType.TabIndex = 3;
        labelPrsionType.Text = "Prison Type";
        labelPrsionType.TextAlign = System.Drawing.ContentAlignment.TopCenter;
        // 
        // labelAddress
        // 
        labelAddress.BackColor = System.Drawing.Color.Transparent;
        labelAddress.ForeColor = System.Drawing.Color.Orange;
        labelAddress.Location = new System.Drawing.Point(585, 86);
        labelAddress.Name = "labelAddress";
        labelAddress.Size = new System.Drawing.Size(151, 100);
        labelAddress.TabIndex = 4;
        labelAddress.Text = "Address";
        labelAddress.TextAlign = System.Drawing.ContentAlignment.TopCenter;
        // 
        // PrisonInfoForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackgroundImage = ((System.Drawing.Image)resources.GetObject("$this.BackgroundImage"));
        ClientSize = new System.Drawing.Size(818, 522);
        Controls.Add(labelAddress);
        Controls.Add(labelPrsionType);
        Controls.Add(labelEmployeeNum);
        Controls.Add(labelNamePrison);
        Controls.Add(tableLayoutPanel1);
        Text = "PrisonInfoForm";
        Load += PrisonInfoForm_Load;
        tableLayoutPanel1.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label labelAddress;

    private System.Windows.Forms.Label labelPrsionType;

    private System.Windows.Forms.Label labelEmployeeNum;

    private System.Windows.Forms.Button buttonFire;
    private System.Windows.Forms.Button buttonBack;
    private System.Windows.Forms.Button buttonHire;

    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    private System.Windows.Forms.Label labelNamePrison;

    #endregion
}