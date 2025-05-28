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
        FireButton = new System.Windows.Forms.Button();
        listView1 = new System.Windows.Forms.ListView();
        columnHeaderName = new System.Windows.Forms.ColumnHeader();
        columnHeaderSurmane = new System.Windows.Forms.ColumnHeader();
        columnHeaderSalary = new System.Windows.Forms.ColumnHeader();
        columnHeaderType = new System.Windows.Forms.ColumnHeader();
        BackButton = new System.Windows.Forms.Button();
        SuspendLayout();
        // 
        // FireButton
        // 
        FireButton.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
        FireButton.BackColor = System.Drawing.Color.Orange;
        FireButton.Font = new System.Drawing.Font("Segoe UI", 3.6864002F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)238));
        FireButton.ForeColor = System.Drawing.Color.Black;
        FireButton.Location = new System.Drawing.Point(45, 281);
        FireButton.Name = "FireButton";
        FireButton.Size = new System.Drawing.Size(333, 71);
        FireButton.TabIndex = 0;
        FireButton.Text = "Fire";
        FireButton.UseVisualStyleBackColor = false;
        FireButton.Click += button1_Click;
        // 
        // listView1
        // 
        listView1.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
        listView1.CheckBoxes = true;
        listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { columnHeaderName, columnHeaderSurmane, columnHeaderSalary, columnHeaderType });
        listView1.FullRowSelect = true;
        listView1.GridLines = true;
        listView1.Location = new System.Drawing.Point(512, 17);
        listView1.Name = "listView1";
        listView1.Size = new System.Drawing.Size(300, 472);
        listView1.TabIndex = 1;
        listView1.UseCompatibleStateImageBehavior = false;
        // 
        // columnHeaderName
        // 
        columnHeaderName.Name = "columnHeaderName";
        columnHeaderName.Text = "Name";
        // 
        // columnHeaderSurmane
        // 
        columnHeaderSurmane.Name = "columnHeaderSurmane";
        // 
        // columnHeaderSalary
        // 
        columnHeaderSalary.Name = "columnHeaderSalary";
        // 
        // columnHeaderType
        // 
        columnHeaderType.Name = "columnHeaderType";
        // 
        // BackButton
        // 
        BackButton.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
        BackButton.BackColor = System.Drawing.Color.Orange;
        BackButton.Font = new System.Drawing.Font("Segoe UI", 3.6864002F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)238));
        BackButton.ForeColor = System.Drawing.Color.Black;
        BackButton.Location = new System.Drawing.Point(45, 376);
        BackButton.Name = "BackButton";
        BackButton.Size = new System.Drawing.Size(333, 71);
        BackButton.TabIndex = 2;
        BackButton.Text = "Back";
        BackButton.UseVisualStyleBackColor = false;
        BackButton.Click += BackButton_Click;
        // 
        // FireForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(814, 506);
        Controls.Add(BackButton);
        Controls.Add(listView1);
        Controls.Add(FireButton);
        Text = "FireForm";
        FormClosed += FireForm_FormClosed;
        ResumeLayout(false);
    }

    private System.Windows.Forms.ColumnHeader columnHeaderName;
    private System.Windows.Forms.ColumnHeader columnHeaderSurmane;
    private System.Windows.Forms.ColumnHeader columnHeaderSalary;
    private System.Windows.Forms.ColumnHeader columnHeaderType;

    private System.Windows.Forms.ListView listView1;
    private System.Windows.Forms.Button BackButton;

    private System.Windows.Forms.Button FireButton;

    #endregion
}