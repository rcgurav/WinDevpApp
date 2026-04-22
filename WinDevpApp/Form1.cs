namespace WinDevpApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Program to find the duplicate in array.
            int[] i = { 1, 2, 2, 3, 4, 4, 6, 7, 7, 8 };
            for (int x = 0; x < i.Length; x++)
            {
                for (int y = x + 1; y < i.Length; y++)
                {
                    if (i[x] == i[y])
                    {
                        Console.WriteLine(i[x]);
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int[] i = { 1, 3, 4, 6, 88, 2, 3, 3 };
            int min = i[0];
            int max = i[0];
            for (int x = 0; x < i.Length; x++)
            {
                if (i[x] < min)
                {
                    min = i[x];
                }

                if (i[x] > max)
                {
                    max = i[x];
                }
            }
            label1.Text = Convert.ToString(min);
            label2.Text = Convert.ToString(max);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int[] i = { 2, 4, 8, 7 };
            int k = 0;
            for (int j = 0; j < i.Length; j++)
            {
                k = k + i[j];

            }
            double l = k / i.Length;
            label1.Text = Convert.ToString(l);
        }

        private void btnSmallest_Click(object sender, EventArgs e)
        {
            int[] i = { 3, 5, 6, 2, 8, 9, 14 };
            int numbers = i[0];
            for (int j = 0; j < i.Length; j++)
            {
                if (i[j] < numbers)
                { numbers = i[j]; }

            }
            label1.Text = Convert.ToString(numbers);
        }

        private void btnDuplicate_Click(object sender, EventArgs e)
        {
            string[] dup = { "wer", "res", "ansh", "texs", "ansh" };

            for (int j = 0; j < dup.Length; j++)
            {
                for (int k = j + 1; k < dup.Length; k++)
                {
                    if (dup[j] == dup[k])
                    {
                        label1.Text = dup[j];
                    }
                }
            }
        }

        private void btnMinMax_Click(object sender, EventArgs e)
        {
            int[] i = { 3, 5, 8, 2, 45, 1 };
            int min = i[0];
            int max = i[1];
            for (int j = 0; j < i.Length; j++)
            {
                if (i[j] < min)
                {
                    min = i[j];
                }
                else
                {
                    max = i[j];
                }
            }
            label1.Text = Convert.ToString(min);
            label2.Text = Convert.ToString(max);
        }

        private void btnEnum_Click(object sender, EventArgs e)
        {
            IEnumerable<int> numbers = new List<int> {2,4,5,6,3 };
            foreach(int i in numbers)
            {
                label1.Text = Convert.ToString(i);
            }
        }
    }
}
