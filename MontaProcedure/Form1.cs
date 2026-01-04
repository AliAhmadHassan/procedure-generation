using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace MontaProcedure
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(tbStringConexao.Text))
            {
                SqlCommand cmd = new SqlCommand(@"SELECT name 
FROM sysobjects
WHERE xtype='U'", conn);

                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    clbTabelas.Items.Add(dr["name"].ToString(), true);
                }
            }
        }

        private void lbldeselecionartodos_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            for (int i = 0; i < clbTabelas.Items.Count; i++)
			{
			    clbTabelas.SetItemChecked(i, false);
			}
        }

        private void lblSelecionaTodos_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            for (int i = 0; i < clbTabelas.Items.Count; i++)
            {
                clbTabelas.SetItemChecked(i, true);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < clbTabelas.SelectedItems.Count; i++)
            {
                string Nome = clbTabelas.SelectedItems[0].ToString();


            }
        }
    }
}
