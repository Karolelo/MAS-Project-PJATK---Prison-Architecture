using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Models.Prison;
using PrisonArchitecture.Models.Workers;
using PrisonArchitecture.Repos;

namespace PrisonArchitecture.Forms;

public partial class FireForm : Form
{
    private readonly Prison _prison;
    private readonly IPrisonWorkersManagement _prisonWorkersManagement;
    private ListViewItem _lastCheckedItem = null;
    private PrisonWorker _selectedWorker = null;
    
    public FireForm(Prison prison)
    {
        InitializeComponent();
        _prison = prison;
        _prisonWorkersManagement = new PrisonWorkersManagement();
        listView1.ItemCheck += (s, e) =>
        {
            if (_lastCheckedItem != null && _lastCheckedItem != listView1.Items[e.Index])
            {
                _lastCheckedItem.Checked = false;
            }

            _lastCheckedItem = listView1.Items[e.Index];
            this._selectedWorker = (PrisonWorker)_lastCheckedItem.Tag;
        };
    }

    private void LoadWorkers()
    {
        var list = _prisonWorkersManagement.GetPrisonWorkersWithoutJob();

        foreach (var worker in list)
        {
            var item = new ListViewItem(worker.Name);
            item.SubItems.Add(worker.Surname);
            item.SubItems.Add(worker.Salary.ToString());
            if (worker is Guard)
            {
                item.SubItems.Add("Guard");
            }
            else if (worker is ArmedGuard)
            {
                item.SubItems.Add("Armed Guard");
            }
            else if (worker is AdministrationWorker)
            {
                item.SubItems.Add("Administration Worker");
            }
            else
            {
                item.SubItems.Add("Unknown");
            }
            
            listView1.Items.Add(item);
        }
    }
    private void button1_Click(object sender, EventArgs e)
    {
        _prison.FirePrisonWorker(_selectedWorker);
        RestartForm();
    }

    private void BackButton_Click(object sender, EventArgs e)
    {
        new PrisonInfoForm(_prison).Show();
        Close();
    }

    private void FireForm_FormClosed(object sender, FormClosedEventArgs e)
    {
        if(Application.OpenForms.Count == 0)
            Application.Exit();
    }
    
    private void RestartForm()
    {
        var prison = _prison; 
        Hide();
        var newForm = new FireForm(prison);
        newForm.Show();
        Close();
    }
}