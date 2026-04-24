using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Wakabayashi_IT201WM_LabExam2_Midterm
{
    public partial class POINTOFSALE : Form
    {
        int qty;
        double price;
        double discount_amt;
        double discounted_amt;
        TextBox lastFocused = null;
        public POINTOFSALE()
        {
            InitializeComponent();
        }
        #region Helper Functions (From Book Page 200)

        private void quantityTxtbox()
        {
            txtQty.Clear();
            txtQty.Focus();
        }

        private void quantity_price_Convert()
        {
            qty = Convert.ToInt32(txtQty.Text);
            price = Convert.ToDouble(txtPrice.Text);
        }

        private void computation_Formula_and_DisplayData()
        {
            discounted_amt = (qty * price) - discount_amt;
            txtDiscountAmount.Text = discount_amt.ToString("N");
            txtDiscounted.Text = discounted_amt.ToString("N");

            txtTotQty.Text = qty.ToString();
            txtTotalDiscount.Text = discount_amt.ToString("N");
            txtTotalDiscountedGiven.Text = discounted_amt.ToString("N");
        }

        public void price_item_TextValue(string itemname, string itemprice)
        {
            txtItemNm.Text = itemname;
            txtPrice.Text = itemprice;
        }

        #endregion

        #region Radio Button Event Methods (From Book Pages 202-204)

        private void rbSCDiscount_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSCDiscount.Checked)
            {
                try
                {
                    quantity_price_Convert();
                    discount_amt = (qty * price) * 0.30;
                    computation_Formula_and_DisplayData();

                    rbNoDiscount.Checked = false;
                    rbDiscountCard.Checked = false;
                    rbEmployeeDiscount.Checked = false;
                }
                catch (Exception)
                {
                    MessageBox.Show("Input is invalid");
                    quantityTxtbox();
                }
            }
        }

        private void rbDiscountCard_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDiscountCard.Checked)
            {
                try
                {
                    quantity_price_Convert();
                    discount_amt = (qty * price) * 0.30;
                    computation_Formula_and_DisplayData();

                    rbSCDiscount.Checked = false;
                    rbNoDiscount.Checked = false;
                    rbEmployeeDiscount.Checked = false;
                }
                catch (Exception)
                {
                    MessageBox.Show("Input is invalid");
                    quantityTxtbox();
                }
            }
        }

        private void rbEmployeeDiscount_CheckedChanged(object sender, EventArgs e)
        {
            if (rbEmployeeDiscount.Checked)
            {
                try
                {
                    quantity_price_Convert();
                    discount_amt = (qty * price) * 0.15;
                    computation_Formula_and_DisplayData();

                    rbNoDiscount.Checked = false;
                    rbSCDiscount.Checked = false;
                    rbDiscountCard.Checked = false;
                }
                catch (Exception)
                {
                    MessageBox.Show("Invalid data input in quantity");
                    quantityTxtbox();
                }
            }
        }

        private void rbNoDiscount_CheckedChanged(object sender, EventArgs e)
        {
            if (rbNoDiscount.Checked)
            {
                try
                {
                    quantity_price_Convert();
                    discount_amt = (qty * price) * 0;
                    computation_Formula_and_DisplayData();

                    rbSCDiscount.Checked = false;
                    rbDiscountCard.Checked = false;
                    rbEmployeeDiscount.Checked = false;
                }
                catch (Exception)
                {
                    MessageBox.Show("Invalid data input in quantity");
                    quantityTxtbox();
                }
            }
        }

        #endregion

        #region PictureBox Click Events

        private void pictureBox1_Click(object sender, EventArgs e) 
        { 
            price_item_TextValue("Combo Meal A", "89.50"); 
            quantityTxtbox(); 
        }
        private void pictureBox2_Click(object sender, EventArgs e) 
        { 
            price_item_TextValue("Spag Meal 1", "101.50");
            quantityTxtbox(); 
        }
        private void pictureBox3_Click(object sender, EventArgs e) 
        { 
            price_item_TextValue("Jolly Shake", "100.50"); 
            quantityTxtbox(); 
        }
        private void pictureBox4_Click(object sender, EventArgs e) 
        { 
            price_item_TextValue("KFC Burger Combo", "111.50"); 
            quantityTxtbox();
        }
        private void pictureBox5_Click(object sender, EventArgs e)
        { 
            price_item_TextValue("Chicken Group Meal", "120.50");
            quantityTxtbox();
        }
        private void pictureBox6_Click(object sender, EventArgs e)
        { 
            price_item_TextValue("KFC Family Meal A", "90.50"); 
            quantityTxtbox(); 
        }
        private void pictureBox7_Click(object sender, EventArgs e) 
        {
            price_item_TextValue("KFC Chicken Strips", "101.50");
            quantityTxtbox(); 
        }
        private void pictureBox8_Click(object sender, EventArgs e) 
        { 
            price_item_TextValue("KFC ChowFun Meal", "123.50");
            quantityTxtbox();
        }
        private void pictureBox9_Click(object sender, EventArgs e) 
        { 
            price_item_TextValue("Burger & Chicken C", "188.00"); 
            quantityTxtbox(); 
        }
        private void pictureBox10_Click(object sender, EventArgs e)
        { 
            price_item_TextValue("Combo Meal B", "180.50"); 
            quantityTxtbox(); 
        }
        private void pictureBox11_Click(object sender, EventArgs e)
        { 
            price_item_TextValue("KFC Family Meal B", "199.50");
            quantityTxtbox(); 
        }
        private void pictureBox12_Click(object sender, EventArgs e)
        { 
            price_item_TextValue("Zinger Combo", "99.00"); 
            quantityTxtbox(); 
        }
        private void pictureBox13_Click(object sender, EventArgs e)
        { 
            price_item_TextValue("Fully Loaded Meal", "190.50");
            quantityTxtbox();
        }
        private void pictureBox14_Click(object sender, EventArgs e)
        { 
            price_item_TextValue("1pc Chicken Rice", "121.50");
            quantityTxtbox(); 
        }
        private void pictureBox15_Click(object sender, EventArgs e)
        { 
            price_item_TextValue("2pc Chicken Rice", "199.50");
            quantityTxtbox();
        }
        private void pictureBox16_Click(object sender, EventArgs e)
        { 
            price_item_TextValue("Bucket of Fries", "91.50");
            quantityTxtbox(); 
        }

        #endregion

        #region Operational Buttons

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double cash = Convert.ToDouble(txtCashRendered.Text);

                double totalToPay = Convert.ToDouble(txtDiscounted.Text);

                if (cash < totalToPay)
                {
                    MessageBox.Show("Insufficient Cash! The customer needs to pay " + totalToPay.ToString("N2"), "Payment Error");
                    txtChange.Text = "0.00";
                }
                else
                {
                    double change = cash - totalToPay;
                    txtChange.Text = change.ToString("N2");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Please ensure Quantity and Cash are valid numbers.");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            quantityTxtbox();
            txtItemNm.Clear();
            txtPrice.Clear();
            txtQty.Clear();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtItemNm.Clear();
            txtQty.Clear();
            txtPrice.Clear();
            txtDiscountAmount.Clear();
            txtDiscounted.Clear();
            txtTotQty.Clear();
            txtTotalDiscount.Clear();
            txtTotalDiscountedGiven.Clear();
            txtCashRendered.Clear();
            txtChange.Clear();
            rbNoDiscount.Checked = true;
        }
        #region

        private void SendToFocusedTextbox(string value)
        {
            if (txtQty.Focused)
            {
                txtQty.Text += value;
            }
            else if (txtCashRendered.Focused)
            {
                txtCashRendered.Text += value;
            }
        }

        private void txtQty_Enter(object sender, EventArgs e)
        {
            lastFocused = txtQty;
        }

        private void txtCashRendered_Enter(object sender, EventArgs e)
        {
            lastFocused = txtCashRendered;
        }

        private void SendNumber(string num)
        {
            if (lastFocused == null)
            {
                lastFocused = txtQty;
            }

            lastFocused.Text += num;
            lastFocused.Focus();
        }

        private void btnZero_Click(object sender, EventArgs e) 
        { 
            SendNumber("0"); 
        }
        private void btnOne_Click(object sender, EventArgs e) 
        { 
            SendNumber("1"); 
        }
        private void btnTwo_Click(object sender, EventArgs e) 
        { 
            SendNumber("2");
        }
        private void btnThree_Click(object sender, EventArgs e) 
        { 
            SendNumber("3");
        }
        private void btnFour_Click(object sender, EventArgs e)
        {
            SendNumber("4");
        }
        private void btnFive_Click(object sender, EventArgs e)
        { 
            SendNumber("5");
        }
        private void btnSix_Click(object sender, EventArgs e)
        { 
            SendNumber("6"); 
        }
        private void btnSeven_Click(object sender, EventArgs e)
        { 
            SendNumber("7");
        }
        private void btnEight_Click(object sender, EventArgs e)
        { 
            SendNumber("8");
        }
        private void btnNine_Click(object sender, EventArgs e) 
        { 
            SendNumber("9");
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            if (lastFocused != null && !lastFocused.Text.Contains("."))
            {
                SendNumber(".");
            }
        }


        #endregion

        #endregion
    }
}
