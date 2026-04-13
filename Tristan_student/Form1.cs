using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Agapito_bct.MODELS;
using Agapito_bct.DAL;

namespace Agapito_bct
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //DATABASE CONNECTION--->
        private MySqlConnection GetConnection()
        {
            string connStr = "server=localhost;" +
                             "port=3306;" +
                             "database=bct_db;" +
                             "user=root;" +
                             "password=;";
            return new MySqlConnection(connStr);
        }//<----

        private void closeBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void logins_switch_Click(object sender, EventArgs e)
        {
           
            INS_login.BringToFront();
            login_panel.BringToFront();
        }

        private void regBtn_switch_Click(object sender, EventArgs e)
        {
            INS_register.BringToFront();
            reg_panel.BringToFront();
        }

        private void registerBtn_Click(object sender, EventArgs e)
        {
            string studentId = id_txtBox.Text.Trim();
            string fullName = name_txtBox.Text.Trim();
            string course = course_txtBox.Text.Trim();
            string password = password_txtBox.Text;
            string confirmPassword = confirmPass_txtBox.Text;

            //input & placeholder verification-->
            if (name_txtBox.Text == "" ||
                   id_txtBox.Text == "" ||
                   course_txtBox.Text == "" ||
                   yearlv_txtBox.Text == "" ||
                   password_txtBox.Text == "" ||
                   confirmPass_txtBox.Text == "")
            {
                MessageBox.Show("Please complete inputs.");
                return;
            }//<--


            //PASSWORD CHECKER-->
            if (password != confirmPassword)
            {
                MessageBox.Show("PasswordS does not match.");
                return;
            }//<---


            //YEAR LEVEL CHECKER--->
            int yearLevel;
            if (!int.TryParse(yearlv_txtBox.Text.Trim(), out yearLevel))
            {
                MessageBox.Show("Year level must be a number.");
                return;
            }

            if (yearLevel < 1 || yearLevel > 4)
            {
                MessageBox.Show("Year level must be between 1 and 4.");
                return;
            }//<---



            //INSERT TO DATABASE--->
            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();

                //ID UNIQUENESS CHEKER--->
                string checkSql = "SELECT COUNT(*) FROM inputs WHERE student_id = @studentId";
                using (MySqlCommand checkCmd = new MySqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@studentId", studentId);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("Student ID already exists. Please choose a different one.");
                        return;
                    }
                }//<----


                string sql = @"INSERT INTO inputs (student_id, full_name, course, year_level, password)
                             VALUES(@student_id, @full_name, @course, @year_level, @password)";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@student_id", studentId);
                    cmd.Parameters.AddWithValue("@full_name", fullName);
                    cmd.Parameters.AddWithValue("@course", course);
                    cmd.Parameters.AddWithValue("@year_level", yearLevel);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.ExecuteNonQuery();
                }

            }//<----
            MessageBox.Show("Registered Succesfully.");
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            string studentId = login_id_txtBox.Text.Trim();
            string password = login_password_txtBox.Text;

            //CHECK FOR EMPTY TEXTBOX---->
            if (studentId == "" || password == "")
            {
                MessageBox.Show("Please complete inputs.");
                return;
            }//<----


            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT student_id, full_name FROM inputs WHERE student_id=@student_id AND password=@password";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@student_id", studentId);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string id = reader.GetString("student_id");
                                string name = reader.GetString("full_name");


                                //GO TO HOME SCREEN
                                Form2 loginForm = new Form2();
                                this.Hide();
                                loginForm.Show();
                            }
                            else
                            {
                                MessageBox.Show("Invalid Student ID or Password.");
                            }
                        }
                    }
                }

            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void GoTo_INS_login_Click(object sender, EventArgs e)
        {
            INS.BringToFront();
        }

        private void loginBtn_Click_1(object sender, EventArgs e)
        {
            string studentId = login_id_txtBox.Text.Trim();
            string password = login_password_txtBox.Text;

            //CHECK FOR EMPTY TEXTBOX---->
            if (studentId == "" || password == "")
            {
                MessageBox.Show("Please complete inputs.");
                return;
            }//<----


            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT student_id, full_name FROM inputs WHERE student_id=@student_id AND password=@password";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@student_id", studentId);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string id = reader.GetString("student_id");
                                string name = reader.GetString("full_name");


                                //GO TO HOME SCREEN
                                Form2 loginForm = new Form2();
                                this.Hide();
                                loginForm.Show();
                            }
                            else
                            {
                                MessageBox.Show("Invalid Student ID or Password.");
                            }
                        }
                    }
                }

            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void GoTo_INS_reg_Click(object sender, EventArgs e)
        {
            INS.BringToFront();
        }

        private void registerBtn_Click_1(object sender, EventArgs e)
        {
            string studentId = id_txtBox.Text.Trim();
            string fullName = name_txtBox.Text.Trim();
            string course = course_txtBox.Text.Trim();
            string password = password_txtBox.Text;
            string confirmPassword = confirmPass_txtBox.Text;

            //input & placeholder verification-->
            if (name_txtBox.Text == "" ||
                   id_txtBox.Text == "" ||
                   course_txtBox.Text == "" ||
                   yearlv_txtBox.Text == "" ||
                   password_txtBox.Text == "" ||
                   confirmPass_txtBox.Text == "")
            {
                MessageBox.Show("Please complete inputs.");
                return;
            }//<--


            //PASSWORD CHECKER-->
            if (password != confirmPassword)
            {
                MessageBox.Show("PasswordS does not match.");
                return;
            }//<---


            //YEAR LEVEL CHECKER--->
            int yearLevel;
            if (!int.TryParse(yearlv_txtBox.Text.Trim(), out yearLevel))
            {
                MessageBox.Show("Year level must be a number.");
                return;
            }

            if (yearLevel < 1 || yearLevel > 4)
            {
                MessageBox.Show("Year level must be between 1 and 4.");
                return;
            }//<---



            //INSERT TO DATABASE--->
            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();

                //ID UNIQUENESS CHEKER--->
                string checkSql = "SELECT COUNT(*) FROM inputs WHERE student_id = @studentId";
                using (MySqlCommand checkCmd = new MySqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@studentId", studentId);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("Student ID already exists. Please choose a different one.");
                        return;
                    }
                }//<----


                string sql = @"INSERT INTO inputs (student_id, full_name,  year_level, password)
                             VALUES(@student_id, @full_name,  @year_level, @password)";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@student_id", studentId);
                    cmd.Parameters.AddWithValue("@full_name", fullName);

                    cmd.Parameters.AddWithValue("@year_level", yearLevel);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.ExecuteNonQuery();
                }

            }//<----
            MessageBox.Show("Registered Succesfully.");
        }

        private void GoTo_studentLogin_Click(object sender, EventArgs e)
        {
            Student.BringToFront();
        }

        private void button3_Click(object sender, EventArgs e)
        {
           
        }

        private void INS_signUp_Click(object sender, EventArgs e)
        {
            string Ins_name = INS_name.Text.Trim();
            string Ins_email = INS_email.Text.Trim();
            string Ins_phone = INS_phone.Text.Trim();
            string Ins_department = INS_department.Text.Trim();

            string password = INS_pass.Text;
            string confirmPassword = INS_cnfrm_pass.Text;

            //input & placeholder verification-->
            if (INS_name.Text == "" || INS_name.Text == "Enter Fullname" ||
                   INS_email.Text == "" || INS_email.Text == "Email" ||
                   INS_phone.Text == "" || INS_phone.Text == "Phone" ||
                   INS_department.Text == "" || INS_department.Text == "Department" ||

                   INS_pass.Text == "" || INS_pass.Text == "Enter Password" ||
                   INS_cnfrm_pass.Text == "" || INS_cnfrm_pass.Text == "Confirm Password")
            {
                MessageBox.Show("Please complete inputs!");
                return;
            }//<--


            //PASSWORD CHECKER-->
            if (password != confirmPassword)
            {
                MessageBox.Show("PasswordS does not match!");
                return;
            }//<---



            Instructor instructor = new Instructor
            {
                FullName = INS_name.Text.Trim(),
                Email = INS_email.Text.Trim(),
                Phone = INS_phone.Text.Trim(),
                Department = INS_department.Text.Trim(),
                Password = INS_pass.Text.Trim()
            };

            DBHelper.PendingINS(instructor);
        }

        private void GoTo_studentReg_Click(object sender, EventArgs e)
        {
            Student.BringToFront();
        }
    }
}
