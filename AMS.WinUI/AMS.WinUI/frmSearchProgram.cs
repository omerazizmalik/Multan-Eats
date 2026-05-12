using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace AMS.WinUI
{
    public partial class frmSearchProgram : Form
    {
        public frmSearchProgram()
        {
            InitializeComponent();
        }
        DataTable dt = new DataTable();
        private void frmSearchProgram_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=OMERPC\\SQLEXPRESS24;Initial Catalog=UMS_db;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM Programs", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
           
            da.Fill(dt);
            dgvPrograms.DataSource = dt;
            cmd.Dispose();
            da.Dispose();
            con.Close();
        }
        public string ProgramID { get; set; }
        public string ProgramName { get; set; }
        public string ProgramDescription { get; set; }
        private void btnOk_Click(object sender, EventArgs e)
        {
            DataRow dr = dt.Rows[dgvPrograms.CurrentRow.Index];
            ProgramID = dr[0].ToString();
            ProgramName = dr[1].ToString();
            ProgramDescription = dr[2].ToString();
            this.DialogResult = DialogResult.OK;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearchProgramName_TextChanged(object sender, EventArgs e)
        {
            int count = dt.Select(string.Format("ProgramName LIKE '%{0}%'", txtSearchProgramName.Text)).Length;
            if (count == 0)
                return;
            dgvPrograms.DataSource = dt.Select(string.Format("ProgramName LIKE '%{0}%'", txtSearchProgramName.Text)).CopyToDataTable();        

        }
    }
}
