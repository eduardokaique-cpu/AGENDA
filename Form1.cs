using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data; //<-- IMPORTANTE
using MySql.Data.MySqlClient; /* <-- IMPORTANTE --> */

namespace Agenda
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string MysqlClientString = "Server = localhost; Port = 3306;" +
"User Id = root; Database = bdagenda2025; SSL Mode = 0";

        private void button1_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection(MysqlClientString);
            conn.Open();
            DataTable dt = new DataTable();
            MySqlDataAdapter da = new MySqlDataAdapter
            ("SELECT * from tbalunos", conn);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            dataGridView1.Columns[0].Width = 100;
            dataGridView1.Columns[1].Width = 200;
            dataGridView1.Columns[2].Width = 100;
            dataGridView1.Columns[3].Width = 300;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string sql = "insert into tbalunos(id,nome,classe,email) values = ('\"+txtid.Text+\"','\"+txtnome.Text+\"','\"+cboclasse.Text+\"','\"+txtemail.Text+\"')";
            MySqlConnection conn = new MySqlConnection(MysqlClientString);
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = conn;
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
            MessageBox.Show("Gravado com sucesso");
            button1_Click(sender, e);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string sql = "update tbalunos set nome = '"+txtnome.Text+"', classe = '"+cboclasse.Text+"', email = '"+txtemail.Text+"' where id = '"+txtid.Text+"'";
            MySqlConnection conn = new MySqlConnection(MysqlClientString);
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = conn;
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
            MessageBox.Show("Auterado com sucesso");
            button1_Click(sender, e);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(MysqlClientString);
                conn.Open();
                DataTable dt = new DataTable();
                MySqlDataAdapter da = new MySqlDataAdapter("select * from tbalunos where id = '" + txtid.Text + "'", conn);
                da.Fill(dt);
                txtnome.Text = dt.Rows[0].Field<string>("nome");
                cboclasse.Text = dt.Rows[0].Field<string>("classe");
                txtemail.Text = dt.Rows[0].Field<string>("email");
                dataGridView1.DataSource = dt;
            }
            catch
            {
                MessageBox.Show("id não cadastrado","Alerta", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
}
