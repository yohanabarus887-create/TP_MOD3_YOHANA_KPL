namespace TP_MODUL3_103022400097
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            label2.Text += "3";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label2.Text += "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label2.Text += "2";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            label2.Text += "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            label2.Text += "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            label2.Text += "6";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            label2.Text += "7";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            label2.Text += "8";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            label2.Text += "9";
        }

        private void buttonTambah_Click(object sender, EventArgs e)
        {
            angka1 = int.Parse(label2.Text);
            operasi = "+";
            label2.Text = "";
        }

        private void button0_Click(object sender, EventArgs e)
        {
            label2.Text += "0";
        }

        private void buttonSamaDengan_Click(object sender, EventArgs e)
        {
            angka2 = int.Parse(label2.Text);

            if (operasi == "+")
            {
                int hasil = angka1 + angka2;
                label2.Text = hasil.ToString();

            }
        }
    }
}
