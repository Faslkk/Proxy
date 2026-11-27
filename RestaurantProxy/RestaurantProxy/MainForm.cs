using System;
using System.Windows.Forms;

namespace RestaurantProxy
{
    public partial class MainForm : Form
    {
        private OrderProxy proxy = new OrderProxy();

        public MainForm()
        {
            InitializeComponent();
            cmbDish.Items.Add("Борщ");
            cmbDish.Items.Add("Вареники");
            cmbDish.Items.Add("Котлета з пюре");
            cmbDish.Items.Add("Салат");
            cmbDish.Items.Add("Компот");
            cmbDish.SelectedIndex = 0;
            UpdateView();
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            int table = (int)numTable.Value;
            int count = (int)numCount.Value;
            string result = proxy.PlaceOrder(table, cmbDish.Text, count);
            lblResult.Text = result;
            UpdateView();
        }

        private void UpdateView()
        {
            lstLog.Items.Clear();
            foreach (string line in proxy.GetLog())
            {
                lstLog.Items.Add(line);
            }

            if (proxy.IsKitchenCreated())
            {
                lblKitchen.Text = "Кухня: створена";
            }
            else
            {
                lblKitchen.Text = "Кухня: ще не створена";
            }
            lblTotal.Text = "Сума замовлень: " + proxy.GetTotal() + " грн";
        }
    }
}
