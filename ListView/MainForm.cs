namespace ListView
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            var drivers = Environment.GetLogicalDrives();
            foreach (var driver in drivers)
            {
                cbDrivers.Items.Add(driver);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {



            myListView.Items.Add(new ListViewItem
            {
                Text = "Привіт козаки"
            });
        }

        private void cbDrivers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbDrivers.SelectedItem == null) return;

            string selectedDrive = cbDrivers.SelectedItem.ToString();

            try
            {
                DirectoryInfo dirInfo = new DirectoryInfo(selectedDrive);
                DirectoryInfo[] folders = dirInfo.GetDirectories();
                foreach (DirectoryInfo folder in folders)
                {
                    myListView.Items.Add(folder.Name);
                }
                FileInfo[] files = dirInfo.GetFiles();
                foreach (FileInfo file in files)
                {
                    myListView.Items.Add(file.Name);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка читання диска: \n" + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
