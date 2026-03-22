using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SpecialIncomeCalculator;

public partial class Form1 : Form
{
    private List<Employee> employees = new List<Employee>();

    public Form1()
    {
        InitializeComponent();
    }

    private void radType_CheckedChanged(object sender, EventArgs e)
    {
        if (radFullTime.Checked)
        {
            lblIncome.Text = "เงินเดือน";
        }
        else
        {
            lblIncome.Text = "ค่าจ้างรายวัน";
        }
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        string name = txtName.Text.Trim();
        string id = txtId.Text.Trim();
        
        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(id))
        {
            MessageBox.Show("กรุณากรอกชื่อและรหัสพนักงานให้ครบถ้วน", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!decimal.TryParse(txtIncome.Text, out decimal income) || income < 0)
        {
            MessageBox.Show("กรุณากรอกจำนวนเงินให้ถูกต้อง", "ข้อมูลไม่ถูกต้อง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Employee newEmployee;
        if (radFullTime.Checked)
        {
            newEmployee = new FullTimeEmployee(name, id, income);
        }
        else
        {
            newEmployee = new PartTimeEmployee(name, id, income);
        }

        employees.Add(newEmployee);
        
        // Update ListBox
        string empType = radFullTime.Checked ? "ประจำ" : "พาร์ทไทม์";
        lstEmployees.Items.Add($"{id} - {name} ({empType}) - รายได้พิเศษ: {newEmployee.CalculateSpecialIncome():N2}");

        // Update Total
        UpdateTotalSpecialIncome();

        // Clear Form
        txtName.Clear();
        txtId.Clear();
        txtIncome.Clear();
        txtName.Focus();
    }

    private void UpdateTotalSpecialIncome()
    {
        decimal total = employees.Sum(emp => emp.CalculateSpecialIncome());
        lblTotalSpecialIncome.Text = $"รายได้พิเศษของพนักงานทั้งหมด: {total:N2}";
    }
}
