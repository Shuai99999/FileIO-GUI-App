using static System.Windows.Forms.LinkLabel;

namespace FileIO_GUI_App
{
    public partial class Form_FileIOGUI : Form
    {
        BindingSource bs = new BindingSource();
        List<Person> people = new List<Person>();
        string filePath = "C:\\vscodeC#\\FileIO GUI App\\FileIO.txt";

        public Form_FileIOGUI()
        {
            InitializeComponent();
            bs.DataSource = people;
            listBox_content.DataSource = bs;
        }


        private void btn_addToList_Click(object sender, EventArgs e)
        {
            string firstName = txt_firstName.Text;
            string lastName = txt_lastName.Text;
            string url = txt_url.Text;

            //listBox_content.Items.Add(firstName + " " + lastName + " " + url);
            Person p = new Person(firstName, lastName, url);
            people.Add(p);
            bs.ResetBindings(false);
        }

        private void btn_saveToFile_Click(object sender, EventArgs e)
        {

            List<string> outContents = new List<string>();

            foreach (Person p in people)
            {
                //Console.WriteLine(p);
                outContents.Add(p.ToString());

            }

            File.WriteAllLines(filePath, outContents);
        }

        private void btn_readFromFile_Click(object sender, EventArgs e)
        {
            List<string> lines = new List<string>();
            lines = File.ReadAllLines(filePath).ToList();
            foreach (string line in lines)
            {
                string[] items = line.Split(',');
                Person p = new Person(items[0], items[1], items[2]);
                people.Add(p);
            }
            bs.ResetBindings(false);
        }
    }
}
