using ItemNamespace;

namespace CashierApplication
{
    public partial class frmDiscountedPurchaseItem : Form
    {
        public frmDiscountedPurchaseItem()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                DiscountedItem newdis = new DiscountedItem(textBox1.Text, Convert.ToDouble(textBox2.Text), Convert.ToInt32(textBox4.Text), Convert.ToDouble(textBox3.Text));
                textBox5.Text = Convert.ToString(newdis.getTotalPrice());
            }
            catch (Exception ex) { MessageBox.Show("Invalid Input"); }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                DiscountedItem newdis = new DiscountedItem(textBox1.Text, Convert.ToDouble(textBox2.Text), Convert.ToInt32(textBox4.Text), Convert.ToDouble(textBox3.Text));
                double amount = Convert.ToDouble(textBox6.Text);

                double newchange = amount - newdis.getTotalPrice();

                if (newchange < 0)
                {
                    MessageBox.Show("Insufficient amount");
                }
                else
                {
                    textBox7.Text = Convert.ToString(newchange);
                }
            }
            catch (Exception ex) { MessageBox.Show("Invalid Input"); }
        }
    }
}