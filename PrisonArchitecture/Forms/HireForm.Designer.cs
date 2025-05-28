using System.ComponentModel;

namespace PrisonArchitecture.Forms;

partial class HireForm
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
        components = new System.ComponentModel.Container();
        textBoxSalary = new System.Windows.Forms.TextBox();
        label1 = new System.Windows.Forms.Label();
        buttonHire = new System.Windows.Forms.Button();
        tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
        buttonBack = new System.Windows.Forms.Button();
        errorProvider1 = new System.Windows.Forms.ErrorProvider(components);
        panel1 = new System.Windows.Forms.Panel();
        listView1 = new System.Windows.Forms.ListView();
        columnHeaderName = new System.Windows.Forms.ColumnHeader();
        columnHeaderSurname = new System.Windows.Forms.ColumnHeader();
        columnHeaderAge = new System.Windows.Forms.ColumnHeader();
        columnHeaderType = new System.Windows.Forms.ColumnHeader();
        tableLayoutPanel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
        panel1.SuspendLayout();
        SuspendLayout();
        // 
        // textBoxSalary
        // 
        textBoxSalary.BackColor = System.Drawing.Color.Moccasin;
        textBoxSalary.Location = new System.Drawing.Point(34, 200);
        textBoxSalary.Name = "textBoxSalary";
        textBoxSalary.Size = new System.Drawing.Size(171, 27);
        textBoxSalary.TabIndex = 0;
        // 
        // label1
        // 
        label1.BackColor = System.Drawing.Color.Transparent;
        label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.6F, System.Drawing.FontStyle.Bold);
        label1.ForeColor = System.Drawing.Color.Orange;
        label1.Location = new System.Drawing.Point(34, 143);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(170, 29);
        label1.TabIndex = 1;
        label1.Text = "Input salary: ";
        label1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
        // 
        // buttonHire
        // 
        buttonHire.BackColor = System.Drawing.Color.Orange;
        buttonHire.Font = new System.Drawing.Font("Segoe UI", 9.6F);
        buttonHire.Location = new System.Drawing.Point(3, 3);
        buttonHire.Name = "buttonHire";
        buttonHire.Size = new System.Drawing.Size(267, 73);
        buttonHire.TabIndex = 2;
        buttonHire.Text = "Hire";
        buttonHire.UseVisualStyleBackColor = false;
        buttonHire.Click += buttonHire_Click;
        // 
        // tableLayoutPanel1
        // 
        tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
        tableLayoutPanel1.ColumnCount = 3;
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48.148148F));
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 51.851852F));
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 261F));
        tableLayoutPanel1.Controls.Add(buttonHire, 0, 0);
        tableLayoutPanel1.Controls.Add(buttonBack, 1, 1);
        tableLayoutPanel1.Location = new System.Drawing.Point(1, 400);
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.RowCount = 2;
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        tableLayoutPanel1.Size = new System.Drawing.Size(830, 158);
        tableLayoutPanel1.TabIndex = 3;
        // 
        // buttonBack
        // 
        buttonBack.BackColor = System.Drawing.Color.Orange;
        buttonBack.Font = new System.Drawing.Font("Segoe UI", 9.6F);
        buttonBack.Location = new System.Drawing.Point(276, 82);
        buttonBack.Name = "buttonBack";
        buttonBack.Size = new System.Drawing.Size(287, 70);
        buttonBack.TabIndex = 3;
        buttonBack.Text = "Back";
        buttonBack.UseVisualStyleBackColor = false;
        buttonBack.Click += buttonBack_Click;
        // 
        // errorProvider1
        // 
        errorProvider1.ContainerControl = this;
        // 
        // panel1
        // 
        panel1.BackColor = System.Drawing.Color.Transparent;
        panel1.Controls.Add(listView1);
        panel1.Location = new System.Drawing.Point(497, 1);
        panel1.Name = "panel1";
        panel1.Size = new System.Drawing.Size(346, 399);
        panel1.TabIndex = 4;
        // 
        // listView1
        // 
        listView1.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
        listView1.CheckBoxes = true;
        listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { columnHeaderName, columnHeaderSurname, columnHeaderAge, columnHeaderType });
        listView1.Location = new System.Drawing.Point(0, 0);
        listView1.Name = "listView1";
        listView1.Size = new System.Drawing.Size(346, 399);
        listView1.TabIndex = 0;
        listView1.UseCompatibleStateImageBehavior = false;
        listView1.View = System.Windows.Forms.View.Details;
        // 
        // columnHeaderName
        // 
        columnHeaderName.Name = "columnHeaderName";
        columnHeaderName.Text = "Name";
        // 
        // columnHeaderSurname
        // 
        columnHeaderSurname.Name = "columnHeaderSurname";
        columnHeaderSurname.Text = "Surname";
        // 
        // columnHeaderAge
        // 
        columnHeaderAge.Name = "columnHeaderAge";
        columnHeaderAge.Text = "Age";
        // 
        // columnHeaderType
        // 
        columnHeaderType.Name = "columnHeaderType";
        columnHeaderType.Text = "Type";
        // 
        // HireForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackgroundImage = global::PrisonArchitecture.Properties.Resources.PrisonWorkersHire;
        ClientSize = new System.Drawing.Size(846, 626);
        Controls.Add(panel1);
        Controls.Add(tableLayoutPanel1);
        Controls.Add(label1);
        Controls.Add(textBoxSalary);
        Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
        Text = "HireForm";
        FormClosed += HireForm_FormClosed;
        tableLayoutPanel1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
        panel1.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.ColumnHeader columnHeaderName;
    private System.Windows.Forms.ColumnHeader columnHeaderSurname;
    private System.Windows.Forms.ColumnHeader columnHeaderAge;
    private System.Windows.Forms.ColumnHeader columnHeaderType;

    private System.Windows.Forms.ColumnHeader WorkerType;

    private System.Windows.Forms.ColumnHeader HasGunLicences;

    private System.Windows.Forms.ListView listView1;

    private System.Windows.Forms.ErrorProvider errorProvider1;
    private System.Windows.Forms.Panel panel1;

    private System.Windows.Forms.Button buttonHire;
    private System.Windows.Forms.Button buttonBack;

    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.TextBox textBoxSalary;

    #endregion
}