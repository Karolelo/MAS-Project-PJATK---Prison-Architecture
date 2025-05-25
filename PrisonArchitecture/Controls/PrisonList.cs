using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Models.Prison;
using PrisonArchitecture.Repos;

namespace PrisonArchitecture.Controls;

public partial class PrisonList : UserControl
{
    IPrisonWorkersManagement _prisonWorkersManagement;
    private ListViewItem _lastCheckedItem = null;
    public event EventHandler<PrisonEvent> PrisonSelected;
    public PrisonList()
    {
        InitializeComponent();
        _prisonWorkersManagement = new PrisonWorkersManagement();
        LoadPrisons();
        //W desinger nie da się ustawić tych eventów .....
        listView1.ItemCheck += (s, e) =>
        {
            if (_lastCheckedItem != null && _lastCheckedItem != listView1.Items[e.Index])
            {
                _lastCheckedItem.Checked = false;
            }

            _lastCheckedItem = listView1.Items[e.Index];
            var selectedItem = listView1.Items[e.Index];
            var selectedPrison = (Prison)selectedItem.Tag;

            PrisonSelected?.Invoke(this, new PrisonEvent(selectedPrison));
            
        };
        /*listView1.SelectedIndexChanged += (s, e) =>
        {
            if (listView1.SelectedItems.Count > 0)
            {
                var selectedItem = listView1.SelectedItems[0];
                var selectedPrison = (Prison)selectedItem.Tag;

                PrisonSelected?.Invoke(this, new PrisonEvent(selectedPrison));
            }
        };*/
    }

    private void LoadPrisons()
    {
        var prisons = _prisonWorkersManagement.GetPrisons();
        foreach (var prison in prisons)
        {
            ListViewItem item = new ListViewItem(prison.Name);
            item.SubItems.Add(prison.Capacity.ToString());
            item.SubItems.Add(prison.NumberOfPrisoners.ToString());
            item.SubItems.Add(prison.Contracts.Count.ToString());
            //Referencja tutaj
            item.Tag = prison;

            listView1.Items.Add(item);
        }
    }  
    
    public class PrisonEvent : EventArgs
    {
      public Prison prison;
      
      public PrisonEvent(Prison prison)
      {
        this.prison = prison;
      }
    }
    
}