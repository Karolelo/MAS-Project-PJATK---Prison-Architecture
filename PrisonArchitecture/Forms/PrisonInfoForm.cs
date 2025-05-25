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
        label1.Text = $"Prison: {_prison.Name}";
    }

    
}