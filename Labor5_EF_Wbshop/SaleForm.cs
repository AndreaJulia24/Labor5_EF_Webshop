using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Labor5_EF_Wbshop;

namespace Labor5_EF_Wbshop
{
    public partial class SaleForm : Form
    {
        private Product productToSell;
        public SaleForm()
        {
            InitializeComponent();
            SetUpForMenuSale();
        }

        public SaleForm(Product productToSell)
        {
            InitializeComponent();
            this.productToSell = productToSell;
            SetUpForDoubleClickSale();
        }
        

        private void SaleForm_Load(object sender, EventArgs e)
        {
            LoadProductsForSale();
        }

        private void LoadProductsForSale()
        {
            try
            {
                using (var context = new WebshopContext())
                {
                    var products= 
                        from p in context.Products
                        where p.Quantity > 0 //csak azokat amik raktaron vannak 
                        select p;

                    var productList = products.ToList();

                    comboProducts.DataSource = productList;
                    comboProducts.DisplayMember = "Name";
                    comboProducts.ValueMember = "Id";

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products for sale: " + ex.Message);
            }
        }

        private void buttonSell_Click(object sender, EventArgs e)
        {

            if (comboProducts.SelectedItem == null)
            {
                MessageBox.Show("Please select a product to sell.");
                return;
            }

            try
            {
                using (var context = new WebshopContext())
                {
                    int selectedProductId = (int)comboProducts.SelectedValue;
                    var productToSell = context.Products.Find(selectedProductId);
                    if (productToSell != null && productToSell.Quantity > 0)
                    {
                        productToSell.Quantity -= 1; //elad egyet
                        context.SaveChanges();
                        MessageBox.Show("Product sold successfully.");
                        LoadProductsForSale(); //frissiti a listat

                        bool wasDeleted = false;
                        if (productToSell.Quantity == 0)
                        {
                            context.Products.Remove(productToSell);
                            wasDeleted = true;
                            MessageBox.Show($"{productToSell.name} out of stock and was deleted.");
                        }
                        context.SaveChanges();

                        if (!wasDeleted)
                        {
                            txtProductName.Text = productToSell.name;
                            txtProductQuantity.Text = productToSell.Quantity.ToString();
                            MessageBox.Show("Succes sale.New quantity updated.");
                        }
                        else
                        {
                            txtProductName.Text = "Out of stock and deleted.";
                            txtProductQuantity.Text = "0";
                        }
                    }
                    else
                    {
                        MessageBox.Show("Selected product is out of stock.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selling product: " + ex.Message);
            }

        }

        private void comboProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(comboProducts.SelectedItem is Product selectedProduct)
            {
                txtSale.Text = selectedProduct.Quantity.ToString();
            }
            else
            {
                txtSale.Text = string.Empty;
            }
        }

        private void SetUpForMenuSale()
        {
            comboProducts.Visible = false;
        }

        private void SetUpForDoubleClickSale()
        {
            comboProducts.Visible = true;
            LoadProductsForSale();

            txtProductName.Text = productToSell.name;
            txtProductQuantity.Text = productToSell.Quantity.ToString();
        }
    }
}
