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
        ConfigureListView();
        LoadPrisons();
    }

    private void ConfigureListView()
    {
        // Konfiguracja kolumn ListView
        ListOfPrisoners.View = View.Details;
        ListOfPrisoners.FullRowSelect = true;
        
        // Dodanie kolumn
        ListOfPrisoners.Columns.Add("Nazwa", 150);
        ListOfPrisoners.Columns.Add("Pojemność", 100);
        ListOfPrisoners.Columns.Add("Liczba więźniów", 120);
        ListOfPrisoners.Columns.Add("Liczba cel", 100);
    }

    private void LoadPrisons()
    {
        ListOfPrisoners.Items.Clear();
        var prisons = _prisonWorkersManagement.GetPrisons();

        foreach (var prison in prisons)
        {
            var item = new ListViewItem(prison.Name);
            item.SubItems.Add(prison.Capacity.ToString());
            item.SubItems.Add(prison.NumberOfPrisoners.ToString());
            item.SubItems.Add(prison.Cells.Count.ToString());
            
            // Zapisanie referencji do obiektu więzienia
            item.Tag = prison;
            
            ListOfPrisoners.Items.Add(item);
        }
        //AutoResizeColumns();
    }
    /*private void AutoResizeColumns()
    {
        ListOfPrisoners.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
       
        foreach (ColumnHeader column in ListOfPrisoners.Columns)
        {
            column.Width = -2; 
        }
    }*/

    private void ListOfPrisoners_Click(object sender, EventArgs e)
    {
        if (ListOfPrisoners.SelectedItems.Count > 0)
        {
            var selectedItem = ListOfPrisoners.SelectedItems[0];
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




 