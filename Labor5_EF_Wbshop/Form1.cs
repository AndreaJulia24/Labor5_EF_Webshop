using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;   

namespace Labor5_EF_Wbshop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RunDataOperation();
           // LoadProductsData();
        }

        private void LoadProductsData()
        {
            try
            {
                using (var context = new WebshopContext())
                {
                    var products = context.Products.ToList();
                    dataGridView1.DataSource = products;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }

        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 addProductForm = new Form2(); 
            if (addProductForm.ShowDialog() == DialogResult.OK)
            {
                LoadProductsData();
            }
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            RunDataOperation();
            //LoadProductsData();
        }

        private void saleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaleForm saleForm = new SaleForm();
            if (saleForm.ShowDialog() == DialogResult.OK)
            {
                LoadProductsData();
            }
        }
        
        private void searchProducts(string searchProduct)
        {
            if (string.IsNullOrWhiteSpace(searchProduct))
            {
                LoadProductsData();
                return;
            }
            try
            {
                using (var context = new WebshopContext())
                {
                    var products = from p in context.Products
                                   where p.name.Contains(searchProduct)
                                   select p;
                    var productList = products.ToList();
                    dataGridView1.DataSource = productList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching products: " + ex.Message);
            }
        }

        private void searchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //searchProducts(txtSearch.Text);
            RunDataOperation(txtSearch.Text);

        }

        private void newProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 addProductForm = new Form2();
            
            if(addProductForm.ShowDialog() == DialogResult.OK)
            {
                LoadProductsData();
            }

        }

        private void ascQuantityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QuantityForm addQuantityForm = new QuantityForm();

            if (addQuantityForm.ShowDialog() == DialogResult.OK)
            {
                LoadProductsData();
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];
                Product selectProduct = selectedRow.DataBoundItem as Product;

                if(selectProduct != null)
                {
                    SaleForm saleForm = new SaleForm(selectProduct);

                    if(saleForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadProductsData();
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error when choosing the product. ", ex.Message);
            }
        }

        private void RunDataOperation(string searchTerm = "")
        {
            Task.Run(delegate
            { List<Product> products = null;
                bool succes = false;

                //ez fut a hatterszalon-nem blokkolja a gui-t
                try
                {
                    using (var context = new WebshopContext())
                    {
                        var query = from p in context.Products
                                    select p;

                        if (!string.IsNullOrWhiteSpace(searchTerm))
                        {
                            query = from p in query
                                    where p.name.Contains(searchTerm)
                                    select p;
                        }

                        products = query.ToList();
                        succes = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error in the database", ex.Message);
                    succes = false;
                }
                //visszateres a gui szalra- az eredmeny megjelenitesere

                this.Invoke((MethodInvoker)delegate
                {
                    if (succes)
                    {
                        dataGridView1.DataSource = products;
                        if (!string.IsNullOrWhiteSpace(searchTerm) && products.Count == 0)
                        {
                            MessageBox.Show("No results for the search.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Async error.");
                    }
                });
            });
        }
    }
}
