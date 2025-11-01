using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Labor5_EF_Wbshop
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                Product newProduct = new Product
                {
                    id = int.Parse(txtId.Text),
                    name = txtName.Text,
                    description = txtDescripition.Text,
                    EntryDate = DateTime.ParseExact(txtEntrydate.Text,"dd.mm.yyyy",CultureInfo.InvariantCulture),
                    ExpireDate = DateTime.ParseExact(txtExpireDate.Text,"dd.mm.yyyy", CultureInfo.InvariantCulture),
                    Quantity = int.Parse(txtQuantity.Text)
                };

                using (var context = new WebshopContext())
                {
                    context.Products.Add(newProduct);
                    context.SaveChanges();
                }
                MessageBox.Show("Product added successfully.");
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding product: " + ex.Message);
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
