using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Labor5_EF_Wbshop
{
    public partial class QuantityForm : Form
    {
        public QuantityForm()
        {
            InitializeComponent();
        }

        private void QuantityForm_Load(object sender, EventArgs e)
        {

        }

        private void IncQuantityButton_Click(object sender, EventArgs e)
        {
            int productId = int.Parse(txtProductID.Text);
            int quantityAdd = int.Parse(txtQuantityAdd.Text);


            try
            {
                using (var context= new WebshopContext())
                {
                    var product = context.Products.Find(productId);
                    if (product == null)
                    {
                     MessageBox.Show($"The {productId} with this ID not exist in the database");
                    }

                    product.Quantity += quantityAdd;
                    context.SaveChanges();

                    MessageBox.Show($"The {product.name} is saved succesfully,New quantity: {product.Quantity}");

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error adding a new quantity ",ex.Message);
            }
        }
    }
}
