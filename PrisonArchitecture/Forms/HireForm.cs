using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Models.Prison;
using PrisonArchitecture.Repos;

namespace PrisonArchitecture.Forms;

public partial class HireForm : Form
{
    private readonly Prison _prison;
    private readonly IPrisonWorkersManagement _prisonWorkersManagement;
    public HireForm(Prison prison)
    {
        InitializeComponent();
        _prison = prison;
        _prisonWorkersManagement = new PrisonWorkersManagement();
    }


    private void buttonBack_Click(object sender, EventArgs e)
    {
        new PrisonInfoForm(_prison).Show();
        Close();
    }

    private void HireForm_Load(object sender, EventArgs e)
    {
        this.label1.Font = new System.Drawing.Font("Segoe UI", 16F);
        this.buttonHire.Font = new System.Drawing.Font("Segoe UI", 16F);
        this.buttonBack.Font = new System.Drawing.Font("Segoe UI", 16F);
    }

    private loadWorkers()
    {
        
    }
    private void buttonHire_Click(object sender, EventArgs e)
    {
        throw new System.NotImplementedException();
    }
}