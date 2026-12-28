using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace statics
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private DataTable ExecuteQuery(string sql, params SqlParameter[] myparameters)
        {
            string connString = @"Data Source=.\SQLExpress;Initial Catalog=project;Integrated Security=True;Encrypt=False";
            SqlConnection conn = new SqlConnection(connString);
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddRange(myparameters);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            cmd.Connection.Close();
            cmd.Parameters.Clear(); // 清除cmd的參數集合，才能共用參數集合
            return dt;
        }
        private void record_comboBox1_SelectedIndexChanged()
        {
            // 當選擇年份後，顯示出該年每個月的來客數
            
        }

        // 當選擇年份後，顯示出該年每個月的來客數 以及 過去五年每一季的資訊
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox1.Clear();
            string sql = "select Month(SeatedAt) as N'月份', sum(ActualPartySize) as N'來客總數' from Reservations where StoreID = @StoreID and Year(SeatedAt) = @Year group by Month(SeatedAt) order by Month(SeatedAt)";
            SqlParameter[] myparameters = { new SqlParameter("@StoreID", 1), new SqlParameter("@Year", comboBox1.SelectedItem) };
            DataTable dt = ExecuteQuery(sql, myparameters);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                textBox1.AppendText($"年份:{comboBox1.SelectedItem} 月份:{dt.Rows[i][0]} 人數:{dt.Rows[i][1]}\r\n");
            }

            textBox2.Clear();
            string sql2 = "select Year(SeatedAt) as year,DATEPART(QUARTER,SeatedAt) as quater, sum(ActualPartySize) as total from Reservations where StoreID=@StoreID and YEAR(SeatedAt) between  @Year-4 and  @Year group by Year(SeatedAt) ,DATEPART(QUARTER,SeatedAt) order by Year(SeatedAt), DATEPART(QUARTER,SeatedAt)";
            //SqlParameter[] myparameters2 = { new SqlParameter("@StoreID", 1), new SqlParameter("@Year", comboBox1.SelectedItem) };

            DataTable dt2 = ExecuteQuery(sql2, myparameters);
            for (int i = 0; i < dt2.Rows.Count; i++)
            {
                textBox2.AppendText($"年份:{dt2.Rows[i][0]} 季度:{dt2.Rows[i][1]} 人數:{dt2.Rows[i][2]}\r\n");
            }
        }

        
        // 點選載入按鈕，將該storeID=1的店家訂位表的紀錄年份顯示於下拉選單中
        private void button1_Click(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            string sql = "select distinct Year(SeatedAt) from Reservations where StoreID = @StoreID and SeatedAt is not null order by Year(SeatedAt)";
            //SqlParameter[] myparameters = { new SqlParameter("@StoreID", 1) }; // 可以把參數寫在外面再傳入function，也可以直接再傳入的時候給，如下面操作
            DataTable dt = ExecuteQuery(sql, new SqlParameter("@StoreID", 1));
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                comboBox1.Items.Add(dt.Rows[i][0]); // 一定要.Rows才可以用index取值
            }
           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            


        }
    }
}
