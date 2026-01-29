using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment_3._4
{
    public partial class AddForm : Form
    {
        public AddForm()
        {
            InitializeComponent();
        }

        private void AddForm_Load(object sender, EventArgs e)
        {
            cmbCoffeeType.DataSource = Enum.GetValues(typeof(CoffeeType));
            cmbRoastLevel.DataSource = Enum.GetValues(typeof(RoastLevel));
        }
        private void txtCoffeeID_Validating(object sender, CancelEventArgs e)
        {
            int value;
            if (!int.TryParse(txtCoffeeID.Text, out value))
            {
                MessageBox.Show("Please enter a valid number.");
                e.Cancel = true;
                txtCoffeeID.Clear();
            }
            else if (int.Parse(txtCoffeeID.Text) <= 0)
            {
                MessageBox.Show("Please enter a positive number.");
                e.Cancel = true;
                txtCoffeeID.Clear();
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtCoffeeID.Text != string.Empty && txtCoffeeName.Text != string.Empty)
            {
                var coffee = new Coffee();
                coffee.CoffeeID = int.Parse(txtCoffeeID.Text);
                coffee.BeverageName = txtCoffeeName.Text;
                coffee.BeverageDescription = txtCoffeeDesc.Text;
                coffee.CoffeePrice = double.Parse(txtCoffeePrice.Text);
                coffee.CoffeeType = (CoffeeType)(cmbCoffeeType.SelectedIndex + 1);
                coffee.RoastLevel = (RoastLevel)(cmbRoastLevel.SelectedIndex + 1);
                coffee.isDecaf = chkDecaf.Checked;
                Data.coffeeMenu.Add(coffee);
                MessageBox.Show("Coffee added successfully.");

                txtCoffeeID.Clear();
                txtCoffeeName.Clear();
                txtCoffeeDesc.Clear();
                txtCoffeePrice.Clear();
                cmbCoffeeType.SelectedIndex = -1;
                cmbRoastLevel.SelectedIndex = -1;
                chkDecaf.Checked = false;
            }
        }

        private void txtCoffeePrice_Validating(object sender, CancelEventArgs e)
        {
            double value;
            if (!double.TryParse(txtCoffeeID.Text, out value))
            {
                MessageBox.Show("Please enter a valid number.");
                e.Cancel = true;
                txtCoffeeID.Clear();
            }
            else if (double.Parse(txtCoffeeID.Text) <= 0)
            {
                MessageBox.Show("Please enter a positive number.");
                e.Cancel = true;
                txtCoffeeID.Clear();
            }
        }
    }
}
