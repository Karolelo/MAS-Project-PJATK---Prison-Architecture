using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Models.Prison;
using PrisonArchitecture.Models.Workers;
using PrisonArchitecture.Repos;
using Logger = PrisonArchitecture.Utilities.Logger;
namespace PrisonArchitecture.Forms;

public partial class HireForm : Form
{
    private readonly Prison _prison;
    private readonly IPrisonWorkersManagement _prisonWorkersManagement;
    private ListViewItem _lastCheckedItem = null;
    private PrisonWorker _selectedWorker = null;
    public HireForm(Prison prison)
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
        LoadWorkers();
    }

    private void LoadWorkers()
    {
        listView1.Items.Clear();
        var workers = _prisonWorkersManagement.GetPrisonWorkersWithoutJob();
        //string prisonName = workers.Select(e=>e.Name).Aggregate((a,b)=>a+","+b);
        //MessageBox.Show(prisonName);
        foreach (var worker in workers)
        {
            var item = new ListViewItem(worker.Name);
            item.SubItems.Add(worker.Surname.ToString());
            item.SubItems.Add(worker.Age.ToString());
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

            item.Tag = worker;
            listView1.Items.Add(item);
        }
    }

    private void buttonBack_Click(object sender, EventArgs e)
    {
        new PrisonInfoForm(_prison).Show();
        Close();
    }

    private void buttonHire_Click(object sender, EventArgs e)
    {
        bool hasError = false;
        errorProvider1.Clear();
        if (_selectedWorker == null)
        {
            errorProvider1.SetError(buttonHire, "You must select a worker to hire.");
        }

        if (_selectedWorker.Contract != null)
        {
            return;
        }
        if (string.IsNullOrEmpty(textBoxSalary.Text) || !int.TryParse(textBoxSalary.Text, out int salary))
        {
            errorProvider1.SetError(textBoxSalary, "Salary must be a valid number.");
            hasError = true;
        }
        else if (salary < PrisonWorker.MinSalary)
        {
            errorProvider1.SetError(textBoxSalary, $"Salary must be at least {PrisonWorker.MinSalary}.");
            hasError = true;
        }

        if(hasError)
        {
            Logger.Warning("Can't Hire worker");
            return;
        }
        
        
        _prison.HirePrisonWorker( _selectedWorker, int.Parse(textBoxSalary.Text));
        RestartForm();
        
        Logger.Info($"Hired worker: {_selectedWorker.Name} {_selectedWorker.Surname} with salary {textBoxSalary.Text}");
        MessageBox.Show("Successfully hired worker!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
    
    private void RestartForm()
    {
        var prison = _prison; 
        Hide();
        var newForm = new HireForm(prison);
        newForm.Show();
        Close();
    }
    

    private void HireForm_FormClosed(object sender, FormClosedEventArgs e)
    {
        if (Application.OpenForms.Count == 0)
            Application.Exit();
    }
}