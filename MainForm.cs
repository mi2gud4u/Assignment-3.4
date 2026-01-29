namespace Assignment_3._4
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Bind the coffee menu to the DataGridView
            dataGridView1.DataSource = Data.coffeeMenu;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            addForm.ShowDialog();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to delete?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                Data.coffeeMenu.RemoveAt(dataGridView1.CurrentRow.Index);
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = Data.coffeeMenu;
            }
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Data.coffeeMenu;
        }
    }
}
