namespace Pul_Xirdalama
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int amount = int.Parse(input.Text);

            int temp;

            temp = amount / 500;
            label17.Text = temp.ToString();
            amount %= 500;

            temp = amount / 200;
            label15.Text = temp.ToString();
            amount %= 200;

            temp = amount / 100;
            label13.Text = temp.ToString();
            amount %= 100;

            temp = amount / 50;
            label11.Text = temp.ToString();
            amount %= 50;

            temp = amount / 20;
            label9.Text = temp.ToString();
            amount %= 20;

            temp = amount / 10;
            label7.Text = temp.ToString();
            amount %= 10;

            temp = amount / 5;
            label5.Text = temp.ToString();
            amount %= 5;

            label3.Text = amount.ToString();
        }
    }
}
