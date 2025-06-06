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
        tableLayoutPanel1 = new TableLayoutPanel();
        buttonFire = new Button();
        buttonBack = new Button();
        buttonHire = new Button();
        labelNamePrison = new Label();
        labelEmployeeNum = new Label();
        labelPrsionType = new Label();
        labelAddress = new Label();
        tableLayoutPanel1.SuspendLayout();
        SuspendLayout();
        // 
        // tableLayoutPanel1
        // 
        tableLayoutPanel1.BackColor = Color.Transparent;
        tableLayoutPanel1.ColumnCount = 3;
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40.179718F));
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 59.820282F));
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 233F));
        tableLayoutPanel1.Controls.Add(buttonFire, 0, 0);
        tableLayoutPanel1.Controls.Add(buttonBack, 1, 1);
        tableLayoutPanel1.Controls.Add(buttonHire, 2, 0);
        tableLayoutPanel1.Location = new Point(0, 298);
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.RowCount = 2;
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tableLayoutPanel1.Size = new Size(800, 151);
        tableLayoutPanel1.TabIndex = 0;
        // 
        // buttonFire
        // 
        buttonFire.BackColor = Color.SandyBrown;
        buttonFire.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
        buttonFire.Location = new Point(3, 3);
        buttonFire.Name = "buttonFire";
        buttonFire.Size = new Size(221, 69);
        buttonFire.TabIndex = 0;
        buttonFire.Text = "Show employees";
        buttonFire.UseVisualStyleBackColor = false;
        buttonFire.Click += buttonFire_Click;
        // 
        // buttonBack
        // 
        buttonBack.BackColor = Color.SandyBrown;
        buttonBack.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
        buttonBack.Location = new Point(230, 78);
        buttonBack.Name = "buttonBack";
        buttonBack.Size = new Size(333, 69);
        buttonBack.TabIndex = 1;
        buttonBack.Text = "Back";
        buttonBack.UseVisualStyleBackColor = false;
        buttonBack.Click += buttonBack_Click;
        // 
        // buttonHire
        // 
        buttonHire.BackColor = Color.SandyBrown;
        buttonHire.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
        buttonHire.Location = new Point(569, 3);
        buttonHire.Name = "buttonHire";
        buttonHire.Size = new Size(228, 69);
        buttonHire.TabIndex = 2;
        buttonHire.Text = "Hire employee";
        buttonHire.UseVisualStyleBackColor = false;
        buttonHire.Click += buttonHire_Click;
        // 
        // labelNamePrison
        // 
        labelNamePrison.BackColor = Color.Transparent;
        labelNamePrison.Font = new Font("Segoe UI", 12.8F, FontStyle.Bold);
        labelNamePrison.ForeColor = Color.DarkOrange;
        labelNamePrison.Location = new Point(53, 9);
        labelNamePrison.Name = "labelNamePrison";
        labelNamePrison.Size = new Size(684, 58);
        labelNamePrison.TabIndex = 1;
        labelNamePrison.Text = "label1";
        labelNamePrison.TextAlign = ContentAlignment.TopCenter;
        // 
        // labelEmployeeNum
        // 
        labelEmployeeNum.BackColor = Color.Transparent;
        labelEmployeeNum.ForeColor = Color.Orange;
        labelEmployeeNum.Location = new Point(20, 99);
        labelEmployeeNum.Name = "labelEmployeeNum";
        labelEmployeeNum.Size = new Size(157, 38);
        labelEmployeeNum.TabIndex = 2;
        labelEmployeeNum.Text = "Number of employee";
        labelEmployeeNum.TextAlign = ContentAlignment.TopCenter;
        // 
        // labelPrsionType
        // 
        labelPrsionType.BackColor = Color.Transparent;
        labelPrsionType.ForeColor = Color.Orange;
        labelPrsionType.Location = new Point(20, 186);
        labelPrsionType.Name = "labelPrsionType";
        labelPrsionType.Size = new Size(156, 47);
        labelPrsionType.TabIndex = 3;
        labelPrsionType.Text = "Prison Type";
        labelPrsionType.TextAlign = ContentAlignment.TopCenter;
        // 
        // labelAddress
        // 
        labelAddress.BackColor = Color.Transparent;
        labelAddress.ForeColor = Color.Orange;
        labelAddress.Location = new Point(585, 86);
        labelAddress.Name = "labelAddress";
        labelAddress.Size = new Size(151, 100);
        labelAddress.TabIndex = 4;
        labelAddress.Text = "Address";
        labelAddress.TextAlign = ContentAlignment.TopCenter;
        // 
        // PrisonInfoForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackgroundImage = Properties.Resources.Prison;
        ClientSize = new Size(818, 522);
        Controls.Add(labelAddress);
        Controls.Add(labelPrsionType);
        Controls.Add(labelEmployeeNum);
        Controls.Add(labelNamePrison);
        Controls.Add(tableLayoutPanel1);
        Name = "PrisonInfoForm";
        Text = "PrisonInfoForm";
        FormClosed += PrisonInfoForm_FormClosed;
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