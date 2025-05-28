using PrisonArchitecture.Controls;
using PrisonArchitecture.Forms;
using PrisonArchitecture.Models.Prison;

namespace PrisonArchitecture;

public partial class MainForm : Form
{
    private Prison selectedPrison;
    public MainForm()
    {
        InitializeComponent();
        var prisonList = new PrisonList();
        
        prisonList.Location = new Point(0, 0);
        prisonList.Height = 300;
        prisonList.Dock = DockStyle.Top;
        prisonList.PrisonSelected += (sender, args) =>
        {
            selectedPrison = args.prison;
        };
        
        this.Controls.Add(prisonList);
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        var workingRect = Screen.PrimaryScreen.WorkingArea;
        Size = new Size(Convert.ToInt32(0.5*workingRect.Width),Convert.ToInt32(0.5 * workingRect.Height));
        Location = new Point(10, 10);
    }

    private void button1_Click(object sender, EventArgs e)
    {
        if (selectedPrison != null)
        {
            var prisonInfoForm = new PrisonInfoForm(selectedPrison);
            prisonInfoForm.Show();
            Close();
        }
        else
        {
            MessageBox.Show("Please select prison",
                "No selected prison",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        
    }

    private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
    {
        if (Application.OpenForms.Count == 0)
            Application.Exit();
    }
}