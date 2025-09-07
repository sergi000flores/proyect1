namespace proyect1
{
    public partial class Form1 : Form
    {
        double[] califications = new double[3];
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Record the grades in the vector

                califications[0] = Convert.ToDouble(txtCal1.Text);
                califications[1] = Convert.ToDouble(txtCal2.Text);
                califications[2] = Convert.ToDouble(txtCal3.Text);

                // calculate average
                double sum = 0;
                for (int i = 0; i < califications.Length; i++)
                {
                    sum += califications[i];
                }
                double average = sum / califications.Length;

                // result
                label1.Text = $"The average is: {average:F2}";
            }
            catch
            {
                MessageBox.Show("Please enter valid numeric values.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
        