namespace Tour_Booking
{
    partial class addprogram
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
            pnlHeader = new Panel();
            lblTitle = new Label();
            grpAdd = new GroupBox();
            txtaddto = new TextBox();
            lbladdfrom = new TextBox();
            lblStart = new Label();
            dtpStart = new DateTimePicker();
            lblEnd = new Label();
            dtpEnd = new DateTimePicker();
            lblnumberofseats = new Label();
            nudnumofseats = new NumericUpDown();
            lblform = new Label();
            lblprogramnumber = new Label();
            txtprogramName = new TextBox();
            lblto = new Label();
            lblprice = new Label();
            txtaddprice = new TextBox();
            btnAdd = new Button();
            btnClear = new Button();
            pnlHeader.SuspendLayout();
            grpAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudnumofseats).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(225, 245, 238);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(827, 94);
            pnlHeader.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(8, 80, 65);
            lblTitle.Location = new Point(18, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(271, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add a program ";
            // 
            // grpAdd
            // 
            grpAdd.BackColor = Color.White;
            grpAdd.Controls.Add(txtaddto);
            grpAdd.Controls.Add(lbladdfrom);
            grpAdd.Controls.Add(lblStart);
            grpAdd.Controls.Add(dtpStart);
            grpAdd.Controls.Add(lblEnd);
            grpAdd.Controls.Add(dtpEnd);
            grpAdd.Controls.Add(lblnumberofseats);
            grpAdd.Controls.Add(nudnumofseats);
            grpAdd.Controls.Add(lblform);
            grpAdd.Controls.Add(lblprogramnumber);
            grpAdd.Controls.Add(txtprogramName);
            grpAdd.Controls.Add(lblto);
            grpAdd.Controls.Add(lblprice);
            grpAdd.Controls.Add(txtaddprice);
            grpAdd.Controls.Add(btnAdd);
            grpAdd.Controls.Add(btnClear);
            grpAdd.ForeColor = Color.FromArgb(8, 80, 65);
            grpAdd.Location = new Point(18, 115);
            grpAdd.Margin = new Padding(3, 4, 3, 4);
            grpAdd.Name = "grpAdd";
            grpAdd.Padding = new Padding(3, 4, 3, 4);
            grpAdd.Size = new Size(793, 612);
            grpAdd.TabIndex = 1;
            grpAdd.TabStop = false;
            grpAdd.Text = "Program details";
            // 
            // txtaddto
            // 
            txtaddto.Location = new Point(18, 146);
            txtaddto.Margin = new Padding(3, 4, 3, 4);
            txtaddto.MaxLength = 50;
            txtaddto.Name = "txtaddto";
            txtaddto.Size = new Size(338, 27);
            txtaddto.TabIndex = 24;
            txtaddto.KeyPress += txtaddto_KeyPress;
            // 
            // lbladdfrom
            // 
            lbladdfrom.Location = new Point(424, 66);
            lbladdfrom.Margin = new Padding(3, 4, 3, 4);
            lbladdfrom.MaxLength = 60;
            lbladdfrom.Name = "lbladdfrom";
            lbladdfrom.Size = new Size(338, 27);
            lbladdfrom.TabIndex = 23;
            lbladdfrom.KeyPress += lbladdfrom_KeyPress;
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.ForeColor = Color.FromArgb(31, 42, 39);
            lblStart.Location = new Point(424, 200);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(74, 20);
            lblStart.TabIndex = 11;
            lblStart.Text = "Start date";
            // 
            // dtpStart
            // 
            dtpStart.CustomFormat = "dd/MM/yyyy";
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.Location = new Point(424, 226);
            dtpStart.Margin = new Padding(3, 4, 3, 4);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(165, 27);
            dtpStart.TabIndex = 12;
            // 
            // lblEnd
            // 
            lblEnd.AutoSize = true;
            lblEnd.ForeColor = Color.FromArgb(31, 42, 39);
            lblEnd.Location = new Point(600, 200);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(68, 20);
            lblEnd.TabIndex = 13;
            lblEnd.Text = "End date";
            // 
            // dtpEnd
            // 
            dtpEnd.CustomFormat = "dd/MM/yyyy";
            dtpEnd.Format = DateTimePickerFormat.Custom;
            dtpEnd.Location = new Point(600, 226);
            dtpEnd.Margin = new Padding(3, 4, 3, 4);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(165, 27);
            dtpEnd.TabIndex = 14;
            // 
            // lblnumberofseats
            // 
            lblnumberofseats.AutoSize = true;
            lblnumberofseats.ForeColor = Color.FromArgb(31, 42, 39);
            lblnumberofseats.Location = new Point(424, 120);
            lblnumberofseats.Name = "lblnumberofseats";
            lblnumberofseats.Size = new Size(122, 20);
            lblnumberofseats.TabIndex = 7;
            lblnumberofseats.Text = "Number Of Seats";
            // 
            // nudnumofseats
            // 
            nudnumofseats.Location = new Point(424, 146);
            nudnumofseats.Margin = new Padding(3, 4, 3, 4);
            nudnumofseats.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            nudnumofseats.Name = "nudnumofseats";
            nudnumofseats.Size = new Size(90, 27);
            nudnumofseats.TabIndex = 8;
            // 
            // lblform
            // 
            lblform.AutoSize = true;
            lblform.ForeColor = Color.FromArgb(31, 42, 39);
            lblform.Location = new Point(424, 40);
            lblform.Name = "lblform";
            lblform.Size = new Size(43, 20);
            lblform.TabIndex = 6;
            lblform.Text = "Form";
            // 
            // lblprogramnumber
            // 
            lblprogramnumber.AutoSize = true;
            lblprogramnumber.ForeColor = Color.FromArgb(31, 42, 39);
            lblprogramnumber.Location = new Point(18, 40);
            lblprogramnumber.Name = "lblprogramnumber";
            lblprogramnumber.Size = new Size(124, 20);
            lblprogramnumber.TabIndex = 0;
            lblprogramnumber.Text = "Program Number";
            // 
            // txtprogramName
            // 
            txtprogramName.Location = new Point(18, 66);
            txtprogramName.Margin = new Padding(3, 4, 3, 4);
            txtprogramName.MaxLength = 60;
            txtprogramName.Name = "txtprogramName";
            txtprogramName.Size = new Size(338, 27);
            txtprogramName.TabIndex = 0;
            txtprogramName.KeyPress += txtprogramName_KeyPress;
            // 
            // lblto
            // 
            lblto.AutoSize = true;
            lblto.ForeColor = Color.FromArgb(31, 42, 39);
            lblto.Location = new Point(18, 120);
            lblto.Name = "lblto";
            lblto.Size = new Size(25, 20);
            lblto.TabIndex = 1;
            lblto.Text = "To";
            // 
            // lblprice
            // 
            lblprice.AutoSize = true;
            lblprice.ForeColor = Color.FromArgb(31, 42, 39);
            lblprice.Location = new Point(18, 200);
            lblprice.Name = "lblprice";
            lblprice.Size = new Size(41, 20);
            lblprice.TabIndex = 2;
            lblprice.Text = "Price";
            // 
            // txtaddprice
            // 
            txtaddprice.Location = new Point(18, 226);
            txtaddprice.Margin = new Padding(3, 4, 3, 4);
            txtaddprice.MaxLength = 50;
            txtaddprice.Name = "txtaddprice";
            txtaddprice.Size = new Size(338, 27);
            txtaddprice.TabIndex = 2;
            txtaddprice.KeyPress += txtaddprice_KeyPress;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(15, 110, 86);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(18, 429);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(149, 45);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add program";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.White;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(159, 179, 172);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.FromArgb(31, 42, 39);
            btnClear.Location = new Point(178, 429);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(103, 45);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // addprogram
            // 
            AcceptButton = btnAdd;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 249, 248);
            ClientSize = new Size(827, 704);
            Controls.Add(grpAdd);
            Controls.Add(pnlHeader);
            Margin = new Padding(3, 4, 3, 4);
            Name = "addprogram";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add Program";
            FormClosed += addprogram_FormClosed;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpAdd.ResumeLayout(false);
            grpAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudnumofseats).EndInit();
            ResumeLayout(false);

        }
        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private GroupBox grpAdd;
        private TextBox txtprogramName;
        private Label lblto;
        private Label lblprice;
        private TextBox txtaddprice;
        private Button btnAdd;
        private Button btnClear;
        private Label lblform;
        private Label lblprogramnumber;
        private Label lblnumberofseats;
        private NumericUpDown nudnumofseats;
        private Label lblStart;
        private DateTimePicker dtpStart;
        private Label lblEnd;
        private DateTimePicker dtpEnd;
        private TextBox lbladdfrom;
        private TextBox txtaddto;
    }
}
