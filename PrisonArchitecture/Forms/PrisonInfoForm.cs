using PrisonArchitecture.Models.Prison;

namespace PrisonArchitecture.Forms;

public partial class PrisonInfoForm : Form
{
    private readonly Prison _prison;
    public PrisonInfoForm(Prison prison)
    {
        InitializeComponent();
        _prison = prison;
    }


    private void PrisonInfoForm_Load(object sender, EventArgs e)
    {
        labelNamePrison.Text = $"Prison: {_prison.Name}";
        labelNamePrison.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        labelAddress.Text = _prison.Address?.ToString() ?? "Secret";
        labelEmployeeNum.Text = $"Employee number: {_prison.Contracts.Count}";
        labelPrsionType.Text = $"Prison is {_prison.GetType().Name}";
    }


    private void buttonBack_Click(object sender, EventArgs e)
    {
        new MainForm().Show();
        Close();
    }

    private void buttonHire_Click(object sender, EventArgs e)
    {
        new HireForm(_prison).Show();
        Close();
    }

    private void PrisonInfoForm_FormClosed(object sender, FormClosedEventArgs e)
    {
        if (Application.OpenForms.Count == 0)
            Application.Exit();
    }

    private void buttonFire_Click(object sender, EventArgs e)
    {
        new FireForm(_prison).Show();
        Close();
    }
}