namespace SpecialIncomeCalculator;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblName = new Label();
        txtName = new TextBox();
        lblId = new Label();
        txtId = new TextBox();
        groupBoxType = new GroupBox();
        radPartTime = new RadioButton();
        radFullTime = new RadioButton();
        lblIncome = new Label();
        txtIncome = new TextBox();
        btnAdd = new Button();
        lstEmployees = new ListBox();
        lblTotalSpecialIncome = new Label();
        groupBoxType.SuspendLayout();
        SuspendLayout();
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Location = new Point(20, 20);
        lblName.Name = "lblName";
        lblName.Size = new Size(53, 15);
        lblName.TabIndex = 0;
        lblName.Text = "ชื่อ-สกุล";
        // 
        // txtName
        // 
        txtName.Location = new Point(20, 40);
        txtName.Name = "txtName";
        txtName.Size = new Size(200, 23);
        txtName.TabIndex = 1;
        // 
        // lblId
        // 
        lblId.AutoSize = true;
        lblId.Location = new Point(20, 75);
        lblId.Name = "lblId";
        lblId.Size = new Size(65, 15);
        lblId.TabIndex = 2;
        lblId.Text = "รหัสพนักงาน";
        // 
        // txtId
        // 
        txtId.Location = new Point(20, 95);
        txtId.Name = "txtId";
        txtId.Size = new Size(200, 23);
        txtId.TabIndex = 3;
        // 
        // groupBoxType
        // 
        groupBoxType.Controls.Add(radPartTime);
        groupBoxType.Controls.Add(radFullTime);
        groupBoxType.Location = new Point(20, 130);
        groupBoxType.Name = "groupBoxType";
        groupBoxType.Size = new Size(200, 80);
        groupBoxType.TabIndex = 4;
        groupBoxType.TabStop = false;
        groupBoxType.Text = "ประเภทการจ้างงาน";
        // 
        // radPartTime
        // 
        radPartTime.AutoSize = true;
        radPartTime.Location = new Point(10, 47);
        radPartTime.Name = "radPartTime";
        radPartTime.Size = new Size(110, 19);
        radPartTime.TabIndex = 1;
        radPartTime.Text = "พนักงานพาร์ทไทม์";
        radPartTime.UseVisualStyleBackColor = true;
        radPartTime.CheckedChanged += radType_CheckedChanged;
        // 
        // radFullTime
        // 
        radFullTime.AutoSize = true;
        radFullTime.Checked = true;
        radFullTime.Location = new Point(10, 22);
        radFullTime.Name = "radFullTime";
        radFullTime.Size = new Size(93, 19);
        radFullTime.TabIndex = 0;
        radFullTime.TabStop = true;
        radFullTime.Text = "พนักงานประจำ";
        radFullTime.UseVisualStyleBackColor = true;
        radFullTime.CheckedChanged += radType_CheckedChanged;
        // 
        // lblIncome
        // 
        lblIncome.AutoSize = true;
        lblIncome.Location = new Point(20, 220);
        lblIncome.Name = "lblIncome";
        lblIncome.Size = new Size(51, 15);
        lblIncome.TabIndex = 5;
        lblIncome.Text = "เงินเดือน";
        // 
        // txtIncome
        // 
        txtIncome.Location = new Point(20, 240);
        txtIncome.Name = "txtIncome";
        txtIncome.Size = new Size(200, 23);
        txtIncome.TabIndex = 6;
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(20, 280);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(200, 35);
        btnAdd.TabIndex = 7;
        btnAdd.Text = "บันทึก";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        // 
        // lstEmployees
        // 
        lstEmployees.FormattingEnabled = true;
        lstEmployees.ItemHeight = 15;
        lstEmployees.Location = new Point(250, 20);
        lstEmployees.Name = "lstEmployees";
        lstEmployees.Size = new Size(400, 289);
        lstEmployees.TabIndex = 8;
        // 
        // lblTotalSpecialIncome
        // 
        lblTotalSpecialIncome.AutoSize = true;
        lblTotalSpecialIncome.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTotalSpecialIncome.Location = new Point(250, 320);
        lblTotalSpecialIncome.Name = "lblTotalSpecialIncome";
        lblTotalSpecialIncome.Size = new Size(250, 21);
        lblTotalSpecialIncome.TabIndex = 9;
        lblTotalSpecialIncome.Text = "รายได้พิเศษของพนักงานทั้งหมด: 0";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(680, 380);
        Controls.Add(lblTotalSpecialIncome);
        Controls.Add(lstEmployees);
        Controls.Add(btnAdd);
        Controls.Add(txtIncome);
        Controls.Add(lblIncome);
        Controls.Add(groupBoxType);
        Controls.Add(txtId);
        Controls.Add(lblId);
        Controls.Add(txtName);
        Controls.Add(lblName);
        Name = "Form1";
        Text = "โปรแกรมคำนวณรายได้พิเศษพนักงาน";
        groupBoxType.ResumeLayout(false);
        groupBoxType.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblName;
    private TextBox txtName;
    private Label lblId;
    private TextBox txtId;
    private GroupBox groupBoxType;
    private RadioButton radPartTime;
    private RadioButton radFullTime;
    private Label lblIncome;
    private TextBox txtIncome;
    private Button btnAdd;
    private ListBox lstEmployees;
    private Label lblTotalSpecialIncome;
}
