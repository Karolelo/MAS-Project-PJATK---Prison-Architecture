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
        components = new Container();
        textBoxSalary = new TextBox();
        label1 = new Label();
        buttonHire = new Button();
        tableLayoutPanel1 = new TableLayoutPanel();
        buttonBack = new Button();
        errorProvider1 = new ErrorProvider(components);
        panel1 = new Panel();
        listView1 = new ListView();
        WorkerName = new ColumnHeader();
        Surname = new ColumnHeader();
        Age = new ColumnHeader();
        Type = new ColumnHeader();
        tableLayoutPanel1.SuspendLayout();
        ((ISupportInitialize)errorProvider1).BeginInit();
        panel1.SuspendLayout();
        SuspendLayout();
        // 
        // textBoxSalary
        // 
        textBoxSalary.BackColor = Color.Moccasin;
        textBoxSalary.Location = new Point(34, 200);
        textBoxSalary.Name = "textBoxSalary";
        textBoxSalary.Size = new Size(171, 27);
        textBoxSalary.TabIndex = 0;
        // 
        // label1
        // 
        label1.BackColor = Color.Transparent;
        label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        label1.ForeColor = Color.Orange;
        label1.Location = new Point(34, 143);
        label1.Name = "label1";
        label1.Size = new Size(170, 29);
        label1.TabIndex = 1;
        label1.Text = "Input salary: ";
        label1.TextAlign = ContentAlignment.BottomCenter;
        // 
        // buttonHire
        // 
        buttonHire.BackColor = Color.Orange;
        buttonHire.Font = new Font("Segoe UI", 12F);
        buttonHire.Location = new Point(3, 3);
        buttonHire.Name = "buttonHire";
        buttonHire.Size = new Size(267, 73);
        buttonHire.TabIndex = 2;
        buttonHire.Text = "Hire";
        buttonHire.UseVisualStyleBackColor = false;
        buttonHire.Click += buttonHire_Click;
        // 
        // tableLayoutPanel1
        // 
        tableLayoutPanel1.BackColor = Color.Transparent;
        tableLayoutPanel1.ColumnCount = 3;
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48.1481476F));
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 51.8518524F));
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 261F));
        tableLayoutPanel1.Controls.Add(buttonHire, 0, 0);
        tableLayoutPanel1.Controls.Add(buttonBack, 1, 1);
        tableLayoutPanel1.Location = new Point(1, 400);
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.RowCount = 2;
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tableLayoutPanel1.Size = new Size(830, 158);
        tableLayoutPanel1.TabIndex = 3;
        // 
        // buttonBack
        // 
        buttonBack.BackColor = Color.Orange;
        buttonBack.Font = new Font("Segoe UI", 12F);
        buttonBack.Location = new Point(276, 82);
        buttonBack.Name = "buttonBack";
        buttonBack.Size = new Size(287, 70);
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
        panel1.BackColor = Color.Transparent;
        panel1.Controls.Add(listView1);
        panel1.Location = new Point(497, 1);
        panel1.Name = "panel1";
        panel1.Size = new Size(346, 399);
        panel1.TabIndex = 4;
        // 
        // listView1
        // 
        listView1.Columns.AddRange(new ColumnHeader[] { WorkerName, Surname, Age, Type });
        listView1.Dock = DockStyle.Fill;
        listView1.Location = new Point(0, 0);
        listView1.Name = "listView1";
        listView1.Size = new Size(346, 399);
        listView1.TabIndex = 0;
        listView1.UseCompatibleStateImageBehavior = false;
        listView1.View = View.Details;
        // 
        // Name
        // 
        WorkerName.Name = "WorkerName";
        // 
        // Surname
        // 
        Surname.Name = "Surname";
        // 
        // HireForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackgroundImage = Properties.Resources.PrisonWorkersHire;
        ClientSize = new Size(844, 618);
        Controls.Add(panel1);
        Controls.Add(tableLayoutPanel1);
        Controls.Add(label1);
        Controls.Add(textBoxSalary);
        Margin = new Padding(3, 4, 3, 4);
        Name = "HireForm";
        Text = "HireForm";
        tableLayoutPanel1.ResumeLayout(false);
        ((ISupportInitialize)errorProvider1).EndInit();
        panel1.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.ColumnHeader WorkerType;

    private System.Windows.Forms.ColumnHeader WorkerName;
    private System.Windows.Forms.ColumnHeader Surname;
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

    private ColumnHeader Age;
    private ColumnHeader Type;
}