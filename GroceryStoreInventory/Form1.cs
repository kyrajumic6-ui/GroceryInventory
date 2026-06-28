using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GroceryStoreInventory
{
    public partial class Form1 : Form
    {
        private readonly SqlConnection conn = new SqlConnection(
            ConfigurationManager.ConnectionStrings["GroceryStoreDB"].ConnectionString);
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                MessageBox.Show("Connected successfully!");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLoadProducts_Click(object sender, EventArgs e)
        {
            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT * FROM Products", conn);

                DataTable table = new DataTable();

                adapter.Fill(table);

                dataGridViewProducts.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Products (ProductName, Price, CategoryID, SupplierID) VALUES (@name, @price, @category, @supplier)",
                    conn);

                cmd.Parameters.AddWithValue("@name", txtProductName.Text);
                cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@category", int.Parse(txtCategoryID.Text));
                cmd.Parameters.AddWithValue("@supplier", int.Parse(txtSupplierID.Text));

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Product added successfully!");

                btnLoadProducts.PerformClick();

                txtProductName.Clear();
                txtPrice.Clear();
                txtCategoryID.Clear();
                txtSupplierID.Clear();
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                MessageBox.Show(ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Products WHERE ProductName LIKE @name", conn);

                da.SelectCommand.Parameters.AddWithValue("@name", "%" + txtSearch.Text + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewProducts.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Products WHERE ProductID=@id", conn);

                cmd.Parameters.AddWithValue("@id", int.Parse(txtDeleteID.Text));

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Product deleted successfully!");

                btnLoadProducts.PerformClick();

                txtDeleteID.Clear();
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUpdateID.Text) ||
                    string.IsNullOrWhiteSpace(txtUpdateName.Text) ||
                    string.IsNullOrWhiteSpace(txtUpdatePrice.Text))
                {
                    MessageBox.Show("Please fill all fields.");
                    return;
                }

                int id = Convert.ToInt32(txtUpdateID.Text);
                decimal price = Convert.ToDecimal(txtUpdatePrice.Text);

                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Products SET ProductName=@name, Price=@price WHERE ProductID=@id",
                    conn);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", txtUpdateName.Text);
                cmd.Parameters.AddWithValue("@price", price);

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Product updated successfully!");

                btnLoadProducts.PerformClick();

                txtUpdateID.Clear();
                txtUpdateName.Clear();
                txtUpdatePrice.Clear();
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
