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
    public partial class frmPrograms : Form
    {
        public frmPrograms()
        {
            InitializeComponent();
        }

        private void frmPrograms_Load(object sender, EventArgs e)
        {
            NextProgramCode();
        }

        private void NextProgramCode()
        {
            SqlConnection con = new SqlConnection("Data Source=OMERPC\\SQLEXPRESS24;Initial Catalog=UMS_db;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT MAX(ProgramCode) FROM Programs", con);
            object result = cmd.ExecuteScalar();
            int nextProgramCode = 1;
            if (result != DBNull.Value)
            {
                nextProgramCode = Convert.ToInt32(result) + 1;
            }
            txtProgramCode.Text = nextProgramCode.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=OMERPC\\SQLEXPRESS24;Initial Catalog=UMS_db;Integrated Security=True");
            con.Open();
            SqlCommand cmd = null;
            if (isUpdate)
            {
                cmd = new SqlCommand(string.Format("UPDATE Programs SET ProgramName='{0}', ProgramDescription='{1}' WHERE ProgramCode={2};", txtProgramTitle.Text, txtProgramDescription.Text, txtProgramCode.Text), con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Program updated successfully.");
                cmd.Dispose();
                con.Close();
                isUpdate = false;
                return;
            }
            cmd = new SqlCommand(string.Format("INSERT INTO Programs (ProgramCode, ProgramName,ProgramDescription) VALUES ({0}, '{1}','{2}');",txtProgramCode.Text,txtProgramTitle.Text,txtProgramDescription.Text), con);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Program saved successfully.");
            cmd.Dispose();
            con.Close();
            ClearFields();
            NextProgramCode();
            txtProgramTitle.Focus();
        }
        bool isUpdate = false;
        private void btnSearch_Click(object sender, EventArgs e)
        {
            frmSearchProgram frm = new frmSearchProgram();
            frm.ShowDialog();
                if (frm.DialogResult == DialogResult.OK)
                {
                    isUpdate = true;
                    txtProgramCode.Text = frm.ProgramID;
                    txtProgramTitle.Text = frm.ProgramName;
                    txtProgramDescription.Text = frm.ProgramDescription;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (isUpdate == true)
            {
                SqlConnection con = new SqlConnection("Data Source=OMERPC\\SQLEXPRESS24;Initial Catalog=UMS_db;Integrated Security=True");
                con.Open();
                SqlCommand cmd = new SqlCommand(string.Format("DELETE FROM Programs WHERE ProgramCode={0};", txtProgramCode.Text), con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Program deleted successfully.");
                cmd.Dispose();
                con.Close();
                isUpdate = false;
                ClearFields();
                    NextProgramCode();
                    txtProgramTitle.Focus();
            }
        }
        private void ClearFields()
        {
            this.txtProgramCode.Clear();
            this.txtProgramTitle.Clear();
            this.txtProgramDescription.Clear();
        }
    }
}
