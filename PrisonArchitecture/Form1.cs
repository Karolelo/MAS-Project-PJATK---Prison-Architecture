using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Repos;

namespace PrisonArchitecture;

public partial class Form1 : Form
{
    private readonly IPrisonWorkersManagement _prisonManagement;
    public Form1()
    {
        InitializeComponent();
        _prisonManagement = new PrisonWorkersManagement();
        
    }
    
    private void LoadPrisons()
    {
        var prisons = _prisonManagement.GetPrisons();
        bindingSource1.DataSource = prisons;
        PrisonList.DisplayMember = "Name"; // nazwa właściwości do wyświetlenia
    }

    private void PrisonList_SelectedIndexChanged(object sender, EventArgs e)
    {
        throw new System.NotImplementedException();
    }
}