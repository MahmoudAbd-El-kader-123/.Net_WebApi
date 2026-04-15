namespace AppConsumer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        HttpClient client = new HttpClient();
        private void Form1_Load(object sender, EventArgs e)
        {
            
            HttpResponseMessage res = client.GetAsync("https://localhost:7151/api/Course").Result;
            if (res.IsSuccessStatusCode)
            {
                List<CoursesData> csdt = res.Content.ReadAsAsync<List<CoursesData>>().Result;
                dataGridView1.DataSource = csdt;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CoursesData c = new CoursesData()
            {
                crs_name = textBox1.Text,
                crs_desc = textBox2.Text,
                duration = Convert.ToInt32(textBox3.Text)
            };
            HttpResponseMessage mss= client.PostAsJsonAsync("https://localhost:7151/api/Course", c).Result;
            if (mss.IsSuccessStatusCode) 
            {
                Form1_Load(null, null);
                textBox1.Text = textBox2.Text = textBox3.Text = "";
                MessageBox.Show("nice add");
            }
        }
    }
}
