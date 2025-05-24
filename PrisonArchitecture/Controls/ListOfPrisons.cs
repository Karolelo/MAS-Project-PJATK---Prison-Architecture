using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Models.Prison;
using PrisonArchitecture.Repos;

namespace PrisonArchitecture.Controls;

public partial class ListOfPrisons : UserControl
{
    private readonly IPrisonWorkersManagement _prisonWorkersManagement;
    private Prison? _selectedPrison;

    // Event do powiadomienia o wybranym więzieniu
    public event EventHandler<PrisonSelectedEventArgs> PrisonSelected;

    public ListOfPrisons()
    {
        InitializeComponent();
        _prisonWorkersManagement = new PrisonWorkersManagement();
        LoadPrisons();
    }

    private void LoadPrisons()
    {
        listView1.Items.Clear();
        var prisons = _prisonWorkersManagement.GetPrisons();

        foreach (var prison in prisons)
        {
            var item = new ListViewItem(prison.Name);
            item.SubItems.Add(prison.Capacity.ToString());
            item.SubItems.Add(prison.NumberOfPrisoners.ToString());
            item.SubItems.Add(prison.Cells.Count.ToString());
            item.Tag = prison;
            listView1.Items.Add(item);
        }
      
    }
    private void ListOfPrisoners_Click(object sender, EventArgs e)
    {
        if (listView1.SelectedItems.Count > 0)
        {
            var selectedItem = listView1.SelectedItems[0];
            _selectedPrison = (Prison)selectedItem.Tag;
            
            // Wywołanie eventu z wybranym więzieniem
            OnPrisonSelected(_selectedPrison);
        }
    }

    // Metoda do wywołania eventu
    protected virtual void OnPrisonSelected(Prison prison)
    {
        PrisonSelected?.Invoke(this, new PrisonSelectedEventArgs { SelectedPrison = prison });
    }
}

// Klasa argumentów eventu
public class PrisonSelectedEventArgs : EventArgs
{
    public Prison SelectedPrison { get; set; }
}




 