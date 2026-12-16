using Tyuiu.SologubNV.Sprint6.Task3.V2.Lib;
namespace Tyuiu.SologubNV.Sprint6.Task3.V2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DataService ds=new DataService();
        int[,] m = new int[5,5]{ {-12,  -4, -20,   5,  -5},{  2 , 15,   1, -20,   7},{15, -15,   2,  11, 5},{ -19,-9,16,0,1},{17,16,5,12,-8}};
        private void Form1_Load(object sender, EventArgs e)
        {
            int r = m.GetUpperBound(0)+1 ;
            int g = m.GetUpperBound(1)+1;
            dataGridView1.ColumnCount = r;
            dataGridView1.RowCount = g;
            m = ds.Calculate(m);
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < g; j++)
                {
                    dataGridView1.Rows[i].Cells[j].Value = Convert.ToString(m[i,j]);
                }
            }
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
