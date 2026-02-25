namespace Karingal_IT201NS_Lesson2Activity_New_
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.txtStudentNumber = new System.Windows.Forms.TextBox();
            this.txtYearLevel = new System.Windows.Forms.TextBox();
            this.comboBoxPrograms = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDateEnrolled = new System.Windows.Forms.DateTimePicker();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblScholar = new System.Windows.Forms.Label();
            this.txtScholar = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnNewCancel = new System.Windows.Forms.Button();
            this.txtCourseNumber = new System.Windows.Forms.TextBox();
            this.txtCourseCode = new System.Windows.Forms.TextBox();
            this.txtCourseDescription = new System.Windows.Forms.TextBox();
            this.txtUnitLecture = new System.Windows.Forms.TextBox();
            this.txtUnitLaboratory = new System.Windows.Forms.TextBox();
            this.txtTime = new System.Windows.Forms.TextBox();
            this.txtDay = new System.Windows.Forms.TextBox();
            this.lblCourseNumber = new System.Windows.Forms.Label();
            this.lblCourseCode = new System.Windows.Forms.Label();
            this.lblCourseDescription = new System.Windows.Forms.Label();
            this.lblUnitLecture = new System.Windows.Forms.Label();
            this.lblUnitLaboratory = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblDay = new System.Windows.Forms.Label();
            this.txtCreditUnits = new System.Windows.Forms.TextBox();
            this.lblCreditUnits = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.txtTotalNumberOfUnits = new System.Windows.Forms.TextBox();
            this.txtLabFee = new System.Windows.Forms.TextBox();
            this.txtTotalTuitionFee = new System.Windows.Forms.TextBox();
            this.txtTotalMiscFee = new System.Windows.Forms.TextBox();
            this.txtCiscoLabFee = new System.Windows.Forms.TextBox();
            this.txtExamBookletFee = new System.Windows.Forms.TextBox();
            this.txtTotalTuitionAndFee = new System.Windows.Forms.TextBox();
            this.dgvCourses = new System.Windows.Forms.DataGridView();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.Number = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CourseCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CourseDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UnitLecture = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UnitLab = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreditUnits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Time = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Day = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.listBoxTotalTuitionFee = new System.Windows.Forms.ListBox();
            this.listBoxTotalMiscFee = new System.Windows.Forms.ListBox();
            this.listBoxCiscoLabFee = new System.Windows.Forms.ListBox();
            this.listBoxLabFee = new System.Windows.Forms.ListBox();
            this.listBoxExamBookletFee = new System.Windows.Forms.ListBox();
            this.listBox2 = new System.Windows.Forms.ListBox();
            this.listBoxTotalNumberOfUnits = new System.Windows.Forms.ListBox();
            this.listBoxTotalTuitionAndFee = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).BeginInit();
            this.SuspendLayout();
            // 
            // txtStudentName
            // 
            this.txtStudentName.Location = new System.Drawing.Point(394, 12);
            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.Size = new System.Drawing.Size(197, 22);
            this.txtStudentName.TabIndex = 0;
            // 
            // txtStudentNumber
            // 
            this.txtStudentNumber.Location = new System.Drawing.Point(394, 73);
            this.txtStudentNumber.Name = "txtStudentNumber";
            this.txtStudentNumber.Size = new System.Drawing.Size(197, 22);
            this.txtStudentNumber.TabIndex = 1;
            this.txtStudentNumber.TextChanged += new System.EventHandler(this.txtStudentNumber_TextChanged);
            // 
            // txtYearLevel
            // 
            this.txtYearLevel.Location = new System.Drawing.Point(394, 101);
            this.txtYearLevel.Name = "txtYearLevel";
            this.txtYearLevel.Size = new System.Drawing.Size(123, 22);
            this.txtYearLevel.TabIndex = 2;
            // 
            // comboBoxPrograms
            // 
            this.comboBoxPrograms.FormattingEnabled = true;
            this.comboBoxPrograms.Location = new System.Drawing.Point(394, 43);
            this.comboBoxPrograms.Name = "comboBoxPrograms";
            this.comboBoxPrograms.Size = new System.Drawing.Size(195, 24);
            this.comboBoxPrograms.TabIndex = 3;
            this.comboBoxPrograms.SelectedIndexChanged += new System.EventHandler(this.comboBoxPrograms_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(282, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Student Name:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(282, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Programs:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(282, 76);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Student Number:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(282, 104);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Year Level:";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(282, 135);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 16);
            this.label5.TabIndex = 8;
            this.label5.Text = "Date Enrolled:";
            // 
            // txtDateEnrolled
            // 
            this.txtDateEnrolled.Location = new System.Drawing.Point(394, 129);
            this.txtDateEnrolled.Name = "txtDateEnrolled";
            this.txtDateEnrolled.Size = new System.Drawing.Size(256, 22);
            this.txtDateEnrolled.TabIndex = 9;
            this.txtDateEnrolled.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(26, 7);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(215, 144);
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // lblScholar
            // 
            this.lblScholar.AutoSize = true;
            this.lblScholar.Location = new System.Drawing.Point(282, 160);
            this.lblScholar.Name = "lblScholar";
            this.lblScholar.Size = new System.Drawing.Size(56, 16);
            this.lblScholar.TabIndex = 11;
            this.lblScholar.Text = "Scholar:";
            this.lblScholar.Click += new System.EventHandler(this.txtScholar_Click);
            // 
            // txtScholar
            // 
            this.txtScholar.Location = new System.Drawing.Point(394, 157);
            this.txtScholar.Name = "txtScholar";
            this.txtScholar.Size = new System.Drawing.Size(256, 22);
            this.txtScholar.TabIndex = 12;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(92, 160);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(75, 23);
            this.btnBrowse.TabIndex = 13;
            this.btnBrowse.Text = "Browse";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(685, 22);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(122, 37);
            this.btnSubmit.TabIndex = 14;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // btnNewCancel
            // 
            this.btnNewCancel.Location = new System.Drawing.Point(685, 65);
            this.btnNewCancel.Name = "btnNewCancel";
            this.btnNewCancel.Size = new System.Drawing.Size(122, 38);
            this.btnNewCancel.TabIndex = 15;
            this.btnNewCancel.Text = "New / Cancel";
            this.btnNewCancel.UseVisualStyleBackColor = true;
            this.btnNewCancel.Click += new System.EventHandler(this.btnNewCancel_Click);
            // 
            // txtCourseNumber
            // 
            this.txtCourseNumber.Location = new System.Drawing.Point(159, 205);
            this.txtCourseNumber.Name = "txtCourseNumber";
            this.txtCourseNumber.Size = new System.Drawing.Size(225, 22);
            this.txtCourseNumber.TabIndex = 16;
            // 
            // txtCourseCode
            // 
            this.txtCourseCode.Location = new System.Drawing.Point(159, 233);
            this.txtCourseCode.Name = "txtCourseCode";
            this.txtCourseCode.Size = new System.Drawing.Size(225, 22);
            this.txtCourseCode.TabIndex = 17;
            // 
            // txtCourseDescription
            // 
            this.txtCourseDescription.Location = new System.Drawing.Point(159, 261);
            this.txtCourseDescription.Name = "txtCourseDescription";
            this.txtCourseDescription.Size = new System.Drawing.Size(225, 22);
            this.txtCourseDescription.TabIndex = 18;
            // 
            // txtUnitLecture
            // 
            this.txtUnitLecture.Location = new System.Drawing.Point(159, 289);
            this.txtUnitLecture.Name = "txtUnitLecture";
            this.txtUnitLecture.Size = new System.Drawing.Size(225, 22);
            this.txtUnitLecture.TabIndex = 19;
            // 
            // txtUnitLaboratory
            // 
            this.txtUnitLaboratory.Location = new System.Drawing.Point(159, 317);
            this.txtUnitLaboratory.Name = "txtUnitLaboratory";
            this.txtUnitLaboratory.Size = new System.Drawing.Size(225, 22);
            this.txtUnitLaboratory.TabIndex = 20;
            // 
            // txtTime
            // 
            this.txtTime.Location = new System.Drawing.Point(159, 345);
            this.txtTime.Name = "txtTime";
            this.txtTime.Size = new System.Drawing.Size(225, 22);
            this.txtTime.TabIndex = 21;
            // 
            // txtDay
            // 
            this.txtDay.Location = new System.Drawing.Point(159, 373);
            this.txtDay.Name = "txtDay";
            this.txtDay.Size = new System.Drawing.Size(225, 22);
            this.txtDay.TabIndex = 22;
            // 
            // lblCourseNumber
            // 
            this.lblCourseNumber.AutoSize = true;
            this.lblCourseNumber.Location = new System.Drawing.Point(36, 211);
            this.lblCourseNumber.Name = "lblCourseNumber";
            this.lblCourseNumber.Size = new System.Drawing.Size(104, 16);
            this.lblCourseNumber.TabIndex = 23;
            this.lblCourseNumber.Text = "Course Number:";
            // 
            // lblCourseCode
            // 
            this.lblCourseCode.AutoSize = true;
            this.lblCourseCode.Location = new System.Drawing.Point(36, 236);
            this.lblCourseCode.Name = "lblCourseCode";
            this.lblCourseCode.Size = new System.Drawing.Size(89, 16);
            this.lblCourseCode.TabIndex = 24;
            this.lblCourseCode.Text = "Course Code:";
            // 
            // lblCourseDescription
            // 
            this.lblCourseDescription.AutoSize = true;
            this.lblCourseDescription.Location = new System.Drawing.Point(36, 261);
            this.lblCourseDescription.Name = "lblCourseDescription";
            this.lblCourseDescription.Size = new System.Drawing.Size(88, 16);
            this.lblCourseDescription.TabIndex = 25;
            this.lblCourseDescription.Text = "Course Desc:";
            // 
            // lblUnitLecture
            // 
            this.lblUnitLecture.AutoSize = true;
            this.lblUnitLecture.Location = new System.Drawing.Point(36, 289);
            this.lblUnitLecture.Name = "lblUnitLecture";
            this.lblUnitLecture.Size = new System.Drawing.Size(80, 16);
            this.lblUnitLecture.TabIndex = 26;
            this.lblUnitLecture.Text = "Unit Lecture:";
            // 
            // lblUnitLaboratory
            // 
            this.lblUnitLaboratory.AutoSize = true;
            this.lblUnitLaboratory.Location = new System.Drawing.Point(36, 317);
            this.lblUnitLaboratory.Name = "lblUnitLaboratory";
            this.lblUnitLaboratory.Size = new System.Drawing.Size(101, 16);
            this.lblUnitLaboratory.TabIndex = 27;
            this.lblUnitLaboratory.Text = "Unit Laboratory:";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(36, 348);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(41, 16);
            this.lblTime.TabIndex = 28;
            this.lblTime.Text = "Time:";
            // 
            // lblDay
            // 
            this.lblDay.AutoSize = true;
            this.lblDay.Location = new System.Drawing.Point(36, 373);
            this.lblDay.Name = "lblDay";
            this.lblDay.Size = new System.Drawing.Size(35, 16);
            this.lblDay.TabIndex = 29;
            this.lblDay.Text = "Day:";
            // 
            // txtCreditUnits
            // 
            this.txtCreditUnits.Location = new System.Drawing.Point(621, 187);
            this.txtCreditUnits.Name = "txtCreditUnits";
            this.txtCreditUnits.Size = new System.Drawing.Size(194, 22);
            this.txtCreditUnits.TabIndex = 30;
            // 
            // lblCreditUnits
            // 
            this.lblCreditUnits.AutoSize = true;
            this.lblCreditUnits.Location = new System.Drawing.Point(469, 193);
            this.lblCreditUnits.Name = "lblCreditUnits";
            this.lblCreditUnits.Size = new System.Drawing.Size(78, 16);
            this.lblCreditUnits.TabIndex = 31;
            this.lblCreditUnits.Text = "Credit Units:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(469, 218);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(98, 16);
            this.label9.TabIndex = 32;
            this.label9.Text = "Total # of Units:";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(471, 246);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(102, 16);
            this.label10.TabIndex = 33;
            this.label10.Text = "Laboratory Fee:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(469, 274);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(111, 16);
            this.label11.TabIndex = 34;
            this.label11.Text = "Total Tuition Fee:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(469, 302);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(102, 16);
            this.label12.TabIndex = 35;
            this.label12.Text = "Total Misc. Fee:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(469, 330);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(97, 16);
            this.label13.TabIndex = 36;
            this.label13.Text = "Cisco Lab Fee:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(469, 358);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(120, 16);
            this.label14.TabIndex = 37;
            this.label14.Text = "Exam Booklet Fee:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(469, 387);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(137, 16);
            this.label15.TabIndex = 38;
            this.label15.Text = "Total Tuition and Fee:";
            // 
            // txtTotalNumberOfUnits
            // 
            this.txtTotalNumberOfUnits.Location = new System.Drawing.Point(621, 215);
            this.txtTotalNumberOfUnits.Name = "txtTotalNumberOfUnits";
            this.txtTotalNumberOfUnits.Size = new System.Drawing.Size(194, 22);
            this.txtTotalNumberOfUnits.TabIndex = 39;
            // 
            // txtLabFee
            // 
            this.txtLabFee.Location = new System.Drawing.Point(621, 246);
            this.txtLabFee.Name = "txtLabFee";
            this.txtLabFee.Size = new System.Drawing.Size(194, 22);
            this.txtLabFee.TabIndex = 40;
            // 
            // txtTotalTuitionFee
            // 
            this.txtTotalTuitionFee.Location = new System.Drawing.Point(621, 274);
            this.txtTotalTuitionFee.Name = "txtTotalTuitionFee";
            this.txtTotalTuitionFee.Size = new System.Drawing.Size(194, 22);
            this.txtTotalTuitionFee.TabIndex = 41;
            // 
            // txtTotalMiscFee
            // 
            this.txtTotalMiscFee.Location = new System.Drawing.Point(621, 302);
            this.txtTotalMiscFee.Name = "txtTotalMiscFee";
            this.txtTotalMiscFee.Size = new System.Drawing.Size(194, 22);
            this.txtTotalMiscFee.TabIndex = 42;
            // 
            // txtCiscoLabFee
            // 
            this.txtCiscoLabFee.Location = new System.Drawing.Point(621, 333);
            this.txtCiscoLabFee.Name = "txtCiscoLabFee";
            this.txtCiscoLabFee.Size = new System.Drawing.Size(194, 22);
            this.txtCiscoLabFee.TabIndex = 43;
            // 
            // txtExamBookletFee
            // 
            this.txtExamBookletFee.Location = new System.Drawing.Point(621, 361);
            this.txtExamBookletFee.Name = "txtExamBookletFee";
            this.txtExamBookletFee.Size = new System.Drawing.Size(194, 22);
            this.txtExamBookletFee.TabIndex = 44;
            // 
            // txtTotalTuitionAndFee
            // 
            this.txtTotalTuitionAndFee.Location = new System.Drawing.Point(621, 389);
            this.txtTotalTuitionAndFee.Name = "txtTotalTuitionAndFee";
            this.txtTotalTuitionAndFee.Size = new System.Drawing.Size(194, 22);
            this.txtTotalTuitionAndFee.TabIndex = 45;
            this.txtTotalTuitionAndFee.TextChanged += new System.EventHandler(this.textBox16_TextChanged);
            // 
            // dgvCourses
            // 
            this.dgvCourses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCourses.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Number,
            this.CourseCode,
            this.CourseDesc,
            this.UnitLecture,
            this.UnitLab,
            this.CreditUnits,
            this.Time,
            this.Day});
            this.dgvCourses.Location = new System.Drawing.Point(26, 423);
            this.dgvCourses.Name = "dgvCourses";
            this.dgvCourses.RowHeadersWidth = 51;
            this.dgvCourses.RowTemplate.Height = 24;
            this.dgvCourses.Size = new System.Drawing.Size(814, 78);
            this.dgvCourses.TabIndex = 46;
            this.dgvCourses.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(26, 552);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(102, 16);
            this.label16.TabIndex = 48;
            this.label16.Text = "Total Misc. Fee:";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(26, 524);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(111, 16);
            this.label17.TabIndex = 47;
            this.label17.Text = "Total Tuition Fee:";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(26, 580);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(121, 16);
            this.label18.TabIndex = 51;
            this.label18.Text = "Other School Fees:";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(49, 613);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(91, 16);
            this.label19.TabIndex = 52;
            this.label19.Text = "Com Lab Fee:";
            this.label19.Click += new System.EventHandler(this.label19_Click);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(49, 638);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(97, 16);
            this.label20.TabIndex = 53;
            this.label20.Text = "Cisco Lab Fee:";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(50, 663);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(93, 16);
            this.label21.TabIndex = 54;
            this.label21.Text = "Exam Booklet:";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(12, 693);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(155, 16);
            this.label22.TabIndex = 55;
            this.label22.Text = "Total Other School Fees:";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(501, 527);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(139, 16);
            this.label23.TabIndex = 60;
            this.label23.Text = "Total Number of Units:";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(501, 558);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(137, 16);
            this.label24.TabIndex = 61;
            this.label24.Text = "Total Tuition and Fee:";
            // 
            // Number
            // 
            this.Number.HeaderText = "#";
            this.Number.MinimumWidth = 6;
            this.Number.Name = "Number";
            this.Number.Width = 50;
            // 
            // CourseCode
            // 
            this.CourseCode.HeaderText = "Course Code:";
            this.CourseCode.MinimumWidth = 6;
            this.CourseCode.Name = "CourseCode";
            this.CourseCode.Width = 125;
            // 
            // CourseDesc
            // 
            this.CourseDesc.HeaderText = "Course Desc.:";
            this.CourseDesc.MinimumWidth = 6;
            this.CourseDesc.Name = "CourseDesc";
            this.CourseDesc.Width = 125;
            // 
            // UnitLecture
            // 
            this.UnitLecture.HeaderText = "Unit Lec:";
            this.UnitLecture.MinimumWidth = 6;
            this.UnitLecture.Name = "UnitLecture";
            // 
            // UnitLab
            // 
            this.UnitLab.HeaderText = "Unit Lab:";
            this.UnitLab.MinimumWidth = 6;
            this.UnitLab.Name = "UnitLab";
            // 
            // CreditUnits
            // 
            this.CreditUnits.HeaderText = "Credit Units:";
            this.CreditUnits.MinimumWidth = 6;
            this.CreditUnits.Name = "CreditUnits";
            this.CreditUnits.Width = 125;
            // 
            // Time
            // 
            this.Time.HeaderText = "Time:";
            this.Time.MinimumWidth = 6;
            this.Time.Name = "Time";
            this.Time.Width = 70;
            // 
            // Day
            // 
            this.Day.HeaderText = "Day:";
            this.Day.MinimumWidth = 6;
            this.Day.Name = "Day";
            this.Day.Width = 70;
            // 
            // listBoxTotalTuitionFee
            // 
            this.listBoxTotalTuitionFee.ItemHeight = 16;
            this.listBoxTotalTuitionFee.Location = new System.Drawing.Point(149, 524);
            this.listBoxTotalTuitionFee.Name = "listBoxTotalTuitionFee";
            this.listBoxTotalTuitionFee.Size = new System.Drawing.Size(208, 20);
            this.listBoxTotalTuitionFee.TabIndex = 62;
            this.listBoxTotalTuitionFee.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // listBoxTotalMiscFee
            // 
            this.listBoxTotalMiscFee.ItemHeight = 16;
            this.listBoxTotalMiscFee.Location = new System.Drawing.Point(149, 552);
            this.listBoxTotalMiscFee.Name = "listBoxTotalMiscFee";
            this.listBoxTotalMiscFee.Size = new System.Drawing.Size(208, 20);
            this.listBoxTotalMiscFee.TabIndex = 63;
            // 
            // listBoxCiscoLabFee
            // 
            this.listBoxCiscoLabFee.ItemHeight = 16;
            this.listBoxCiscoLabFee.Location = new System.Drawing.Point(152, 639);
            this.listBoxCiscoLabFee.Name = "listBoxCiscoLabFee";
            this.listBoxCiscoLabFee.Size = new System.Drawing.Size(208, 20);
            this.listBoxCiscoLabFee.TabIndex = 65;
            this.listBoxCiscoLabFee.SelectedIndexChanged += new System.EventHandler(this.listBoxCiscoLabFee_SelectedIndexChanged);
            // 
            // listBoxLabFee
            // 
            this.listBoxLabFee.ItemHeight = 16;
            this.listBoxLabFee.Location = new System.Drawing.Point(152, 613);
            this.listBoxLabFee.Name = "listBoxLabFee";
            this.listBoxLabFee.Size = new System.Drawing.Size(208, 20);
            this.listBoxLabFee.TabIndex = 66;
            // 
            // listBoxExamBookletFee
            // 
            this.listBoxExamBookletFee.ItemHeight = 16;
            this.listBoxExamBookletFee.Location = new System.Drawing.Point(152, 665);
            this.listBoxExamBookletFee.Name = "listBoxExamBookletFee";
            this.listBoxExamBookletFee.Size = new System.Drawing.Size(208, 20);
            this.listBoxExamBookletFee.TabIndex = 67;
            // 
            // listBox2
            // 
            this.listBox2.ItemHeight = 16;
            this.listBox2.Location = new System.Drawing.Point(169, 693);
            this.listBox2.Name = "listBox2";
            this.listBox2.Size = new System.Drawing.Size(208, 20);
            this.listBox2.TabIndex = 68;
            // 
            // listBoxTotalNumberOfUnits
            // 
            this.listBoxTotalNumberOfUnits.ItemHeight = 16;
            this.listBoxTotalNumberOfUnits.Location = new System.Drawing.Point(646, 524);
            this.listBoxTotalNumberOfUnits.Name = "listBoxTotalNumberOfUnits";
            this.listBoxTotalNumberOfUnits.Size = new System.Drawing.Size(208, 20);
            this.listBoxTotalNumberOfUnits.TabIndex = 69;
            this.listBoxTotalNumberOfUnits.SelectedIndexChanged += new System.EventHandler(this.listBox6_SelectedIndexChanged);
            // 
            // listBoxTotalTuitionAndFee
            // 
            this.listBoxTotalTuitionAndFee.ItemHeight = 16;
            this.listBoxTotalTuitionAndFee.Location = new System.Drawing.Point(646, 558);
            this.listBoxTotalTuitionAndFee.Name = "listBoxTotalTuitionAndFee";
            this.listBoxTotalTuitionAndFee.Size = new System.Drawing.Size(208, 20);
            this.listBoxTotalTuitionAndFee.TabIndex = 70;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(875, 729);
            this.Controls.Add(this.listBoxTotalTuitionAndFee);
            this.Controls.Add(this.listBoxTotalNumberOfUnits);
            this.Controls.Add(this.listBox2);
            this.Controls.Add(this.listBoxExamBookletFee);
            this.Controls.Add(this.listBoxLabFee);
            this.Controls.Add(this.listBoxCiscoLabFee);
            this.Controls.Add(this.listBoxTotalMiscFee);
            this.Controls.Add(this.listBoxTotalTuitionFee);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.dgvCourses);
            this.Controls.Add(this.txtTotalTuitionAndFee);
            this.Controls.Add(this.txtExamBookletFee);
            this.Controls.Add(this.txtCiscoLabFee);
            this.Controls.Add(this.txtTotalMiscFee);
            this.Controls.Add(this.txtTotalTuitionFee);
            this.Controls.Add(this.txtLabFee);
            this.Controls.Add(this.txtTotalNumberOfUnits);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.lblCreditUnits);
            this.Controls.Add(this.txtCreditUnits);
            this.Controls.Add(this.lblDay);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.lblUnitLaboratory);
            this.Controls.Add(this.lblUnitLecture);
            this.Controls.Add(this.lblCourseDescription);
            this.Controls.Add(this.lblCourseCode);
            this.Controls.Add(this.lblCourseNumber);
            this.Controls.Add(this.txtDay);
            this.Controls.Add(this.txtTime);
            this.Controls.Add(this.txtUnitLaboratory);
            this.Controls.Add(this.txtUnitLecture);
            this.Controls.Add(this.txtCourseDescription);
            this.Controls.Add(this.txtCourseCode);
            this.Controls.Add(this.txtCourseNumber);
            this.Controls.Add(this.btnNewCancel);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.txtScholar);
            this.Controls.Add(this.lblScholar);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.txtDateEnrolled);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBoxPrograms);
            this.Controls.Add(this.txtYearLevel);
            this.Controls.Add(this.txtStudentNumber);
            this.Controls.Add(this.txtStudentName);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.TextBox txtStudentNumber;
        private System.Windows.Forms.TextBox txtYearLevel;
        private System.Windows.Forms.ComboBox comboBoxPrograms;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker txtDateEnrolled;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblScholar;
        private System.Windows.Forms.TextBox txtScholar;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnNewCancel;
        private System.Windows.Forms.TextBox txtCourseNumber;
        private System.Windows.Forms.TextBox txtCourseCode;
        private System.Windows.Forms.TextBox txtCourseDescription;
        private System.Windows.Forms.TextBox txtUnitLecture;
        private System.Windows.Forms.TextBox txtUnitLaboratory;
        private System.Windows.Forms.TextBox txtTime;
        private System.Windows.Forms.TextBox txtDay;
        private System.Windows.Forms.Label lblCourseNumber;
        private System.Windows.Forms.Label lblCourseCode;
        private System.Windows.Forms.Label lblCourseDescription;
        private System.Windows.Forms.Label lblUnitLecture;
        private System.Windows.Forms.Label lblUnitLaboratory;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblDay;
        private System.Windows.Forms.TextBox txtCreditUnits;
        private System.Windows.Forms.Label lblCreditUnits;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtTotalNumberOfUnits;
        private System.Windows.Forms.TextBox txtLabFee;
        private System.Windows.Forms.TextBox txtTotalTuitionFee;
        private System.Windows.Forms.TextBox txtTotalMiscFee;
        private System.Windows.Forms.TextBox txtCiscoLabFee;
        private System.Windows.Forms.TextBox txtExamBookletFee;
        private System.Windows.Forms.TextBox txtTotalTuitionAndFee;
        private System.Windows.Forms.DataGridView dgvCourses;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.DataGridViewTextBoxColumn Number;
        private System.Windows.Forms.DataGridViewTextBoxColumn CourseCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn CourseDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn UnitLecture;
        private System.Windows.Forms.DataGridViewTextBoxColumn UnitLab;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreditUnits;
        private System.Windows.Forms.DataGridViewTextBoxColumn Time;
        private System.Windows.Forms.DataGridViewTextBoxColumn Day;
        private System.Windows.Forms.ListBox listBoxTotalTuitionFee;
        private System.Windows.Forms.ListBox listBoxTotalMiscFee;
        private System.Windows.Forms.ListBox listBoxCiscoLabFee;
        private System.Windows.Forms.ListBox listBoxLabFee;
        private System.Windows.Forms.ListBox listBoxExamBookletFee;
        private System.Windows.Forms.ListBox listBox2;
        private System.Windows.Forms.ListBox listBoxTotalNumberOfUnits;
        private System.Windows.Forms.ListBox listBoxTotalTuitionAndFee;
    }
}

