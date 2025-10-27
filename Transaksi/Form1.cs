using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Transaksi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        DataTable dt;
        DataTable dtransAsli;
        DataTable dtransFake;
        MySqlDataAdapter da;
        MySqlCommandBuilder builder;
        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = getProduct();
            comboBox1.DisplayMember = "nama_produk";
            comboBox1.ValueMember = "id_produk";

            comboBox2.DataSource = getPelanggan2();
            comboBox2.DisplayMember = "nama";
            comboBox2.ValueMember = "id_pelanggan";

            dataGridView1.DataSource = getdtTransAsli();
            dataGridView2.DataSource = getdtTransFake();
        }

        public DataTable getProduct()
        {
            dt = new DataTable();
            using (MySqlConnection conn = Koneksi.getConn())
            {
                string query = "SELECT * FROM produk ORDER BY 2";
                conn.Open();
                using (MySqlDataAdapter da = new MySqlDataAdapter(query, conn))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }
        public DataTable getPelanggan()
        {
            dt = new DataTable();
            using (MySqlConnection conn = Koneksi.getConn())
            {
                string query = "SELECT * FROM pelanggan ORDER BY 2";
                conn.Open();
                using (MySqlDataAdapter da = new MySqlDataAdapter(query, conn))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }
        public DataTable getdtTransFake()
        {
            dtransFake = new DataTable();
            using (MySqlConnection conn = Koneksi.getConn())
            {
                string query = "SELECT " +
                    "dt.id_detail, dt.id_transaksi, p.nama_produk, " +
                    "dt.jumlah, dt.harga_satuan, dt.subtotal " +
                    "FROM detail_transaksi dt " +
                    "JOIN produk p on p.id_produk = dt.id_produk where 1 = 2";
                conn.Open();
                using (MySqlDataAdapter da = new MySqlDataAdapter(query, conn))
                {
                    da.Fill(dtransFake);
                }
            }
            return dtransFake;
        }

        public DataTable getdtTransAsli()
        {
            dtransAsli = new DataTable();
            using (MySqlConnection conn = Koneksi.getConn())
            {
                string query = "SELECT * FROM detail_transaksi where 1 = 2";
                conn.Open();
                using (MySqlDataAdapter da = new MySqlDataAdapter(query, conn))
                {
                    builder = new MySqlCommandBuilder(da);
                    da.InsertCommand = builder.GetInsertCommand();
                    da.UpdateCommand = builder.GetUpdateCommand();
                    da.DeleteCommand = builder.GetDeleteCommand();
                    da.Fill(dtransAsli);
                }
            }
            return dtransAsli;
        }

        public int savedtTransAsli(DataTable table)
        {
            using (MySqlConnection conn = Koneksi.getConn())
            {
                conn.Open();
                string query = "select * from detail_transaksi where 1=2";
                using (MySqlDataAdapter da = new MySqlDataAdapter(query, conn))
                {
                    builder = new MySqlCommandBuilder(da);
                    da.InsertCommand = builder.GetInsertCommand();
                    da.UpdateCommand = builder.GetUpdateCommand();
                    da.DeleteCommand = builder.GetDeleteCommand();
                    return da.Update(dtransAsli);
                }
            }

        }

        public List<Pelanggan> getPelanggan2()
        {
            List<Pelanggan> list = new List<Pelanggan>();
            using (MySqlConnection conn = Koneksi.getConn())
            {
                string query = "SELECT id_pelanggan, nama FROM pelanggan";
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Pelanggan p = new Pelanggan();
                            p.id_pelanggan = reader.GetInt32("id_pelanggan");
                            p.nama = reader.GetString("nama");
                            list.Add(p);
                        }
                    }
                }
            }
            return list;
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataRow dr = dtransAsli.NewRow();
            dr["id_transaksi"] = Convert.ToInt32(textBox1.Text);
            dr["id_produk"] = comboBox1.SelectedValue;
            dr["jumlah"] = numericUpDown1.Value;
            dr["harga_satuan"] = dt.Rows[comboBox1.SelectedIndex]["harga"];
            dr["subtotal"] = Convert.ToInt32(dr["jumlah"]) * Convert.ToInt32(dr["harga_satuan"]);
            dtransAsli.Rows.Add(dr);

            label5.Text = (Convert.ToInt32(label5.Text) + Convert.ToInt32(dr["subtotal"])).ToString();

            DataRow dr2 = dtransFake.NewRow();
            dr2["id_transaksi"] = dr["id_transaksi"];
            dr2["nama_produk"] = dt.Rows[comboBox1.SelectedIndex]["nama_produk"];
            dr2["jumlah"] = dr["jumlah"];
            dr2["harga_satuan"] = dr["harga_satuan"];
            dr2["subtotal"] = dr["subtotal"];
            dtransFake.Rows.Add(dr2);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                numericUpDown1.Maximum = Convert.ToInt32(dt.Rows[comboBox1.SelectedIndex]["stok"]);
            }
            catch (Exception)
            {
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = Koneksi.getConn())
            {
                conn.Open();
                //using (MySqlTransaction trans = conn.BeginTransaction())
                //{
                    try
                    {
                        MySqlCommand cmd = new MySqlCommand();
                        cmd.CommandText = "INSERT INTO transaksi " +
                            "VALUES (0, @id_pelanggan, sysdate(), @total);select max(id_transaksi) from transaksi;";
                        cmd.Connection = conn;
                        cmd.Parameters.AddWithValue("@id_pelanggan", comboBox2.SelectedValue);
                        cmd.Parameters.AddWithValue("@total", Convert.ToInt32(label5.Text));
                        int id_transaksi = Convert.ToInt32(cmd.ExecuteScalar());
                        foreach (DataRow item in dtransAsli.Rows)
                        {
                            item[0] = id_transaksi;
                        }

                        MessageBox.Show(savedtTransAsli(dtransAsli).ToString());
                        //trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        //trans.Rollback();
                        MessageBox.Show(ex.Message);
                    }
                //}
            }
        }
    }
}
