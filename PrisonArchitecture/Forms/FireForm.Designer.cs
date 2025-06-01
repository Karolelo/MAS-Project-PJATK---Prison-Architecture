using System.ComponentModel;

namespace PrisonArchitecture.Forms;

partial class FireForm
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
        FireButton = new Button();
        listView1 = new ListView();
        columnHeaderName = new ColumnHeader();
        columnHeaderSurmane = new ColumnHeader();
        columnHeaderSalary = new ColumnHeader();
        columnHeaderType = new ColumnHeader();
        BackButton = new Button();
        panel1 = new Panel();
        panel1.SuspendLayout();
        SuspendLayout();
        // 
        // FireButton
        // 
        FireButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        FireButton.BackColor = Color.Orange;
        FireButton.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 238);
        FireButton.ForeColor = Color.Black;
        FireButton.Location = new Point(47, 35);
        FireButton.Name = "FireButton";
        FireButton.Size = new Size(413, 80);
        FireButton.TabIndex = 0;
        FireButton.Text = "Fire";
        FireButton.UseVisualStyleBackColor = false;
        FireButton.Click += button1_Click;
        // 
        // listView1
        // 
        listView1.CheckBoxes = true;
        listView1.Columns.AddRange(new ColumnHeader[] { columnHeaderName, columnHeaderSurmane, columnHeaderSalary, columnHeaderType });
        listView1.Dock = DockStyle.Right;
        listView1.FullRowSelect = true;
        listView1.GridLines = true;
        listView1.Location = new Point(528, 0);
        listView1.Name = "listView1";
        listView1.Size = new Size(302, 570);
        listView1.TabIndex = 1;
        listView1.UseCompatibleStateImageBehavior = false;
        listView1.View = View.Details;
        // 
        // columnHeaderName
        // 
        columnHeaderName.Name = "columnHeaderName";
        columnHeaderName.Text = "Name";
        // 
        // columnHeaderSurmane
        // 
        columnHeaderSurmane.Name = "columnHeaderSurmane";
        columnHeaderSurmane.Text = "Surname";
        // 
        // columnHeaderSalary
        // 
        columnHeaderSalary.Name = "columnHeaderSalary";
        columnHeaderSalary.Text = "Salary";
        // 
        // columnHeaderType
        // 
        columnHeaderType.Name = "columnHeaderType";
        columnHeaderType.Text = "Type";
        // 
        // BackButton
        // 
        BackButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        BackButton.AutoSize = true;
        BackButton.BackColor = Color.Orange;
        BackButton.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 238);
        BackButton.ForeColor = Color.Black;
        BackButton.Location = new Point(47, 141);
        BackButton.Name = "BackButton";
        BackButton.Size = new Size(413, 80);
        BackButton.TabIndex = 2;
        BackButton.Text = "Back";
        BackButton.UseVisualStyleBackColor = false;
        BackButton.Click += BackButton_Click;
        // 
        // panel1
        // 
        panel1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        panel1.BackColor = Color.Transparent;
        panel1.Controls.Add(BackButton);
        panel1.Controls.Add(FireButton);
        panel1.Location = new Point(0, 319);
        panel1.MaximumSize = new Size(700, 300);
        panel1.Name = "panel1";
        panel1.Size = new Size(530, 251);
        panel1.TabIndex = 3;
        // 
        // FireForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackgroundImage = Properties.Resources.Fire;
        ClientSize = new Size(830, 570);
        Controls.Add(panel1);
        Controls.Add(listView1);
        Name = "FireForm";
        Text = "FireForm";
        FormClosed += FireForm_FormClosed;
        panel1.ResumeLayout(false);
        panel1.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel panel1;

    private System.Windows.Forms.ColumnHeader columnHeaderName;
    private System.Windows.Forms.ColumnHeader columnHeaderSurmane;
    private System.Windows.Forms.ColumnHeader columnHeaderSalary;
    private System.Windows.Forms.ColumnHeader columnHeaderType;

    private System.Windows.Forms.ListView listView1;
    private System.Windows.Forms.Button BackButton;

    private System.Windows.Forms.Button FireButton;

    #endregion
}