namespace Registering_And_Ticketing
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
            this.pnlViewEvents = new System.Windows.Forms.Panel();
            this.btnDeleteRow = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.txtEnterPrice = new System.Windows.Forms.TextBox();
            this.txtAddDate = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtAddName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnCloseEvents = new System.Windows.Forms.Button();
            this.dgvEvents = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnViewEvents = new System.Windows.Forms.Button();
            this.btnRegistration = new System.Windows.Forms.Button();
            this.pnlRegister = new System.Windows.Forms.Panel();
            this.label14 = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.btnCloseEvents2 = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.txtPhoneNumber = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtEnterName = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbSelectEvent = new System.Windows.Forms.ComboBox();
            this.pnlBookTickets = new System.Windows.Forms.Panel();
            this.btnClose3 = new System.Windows.Forms.Button();
            this.btnBook = new System.Windows.Forms.Button();
            this.txtNumTickets = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.btnBookTickets = new System.Windows.Forms.Button();
            this.btnDisplayTicket = new System.Windows.Forms.Button();
            this.pnlViewEvents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).BeginInit();
            this.pnlRegister.SuspendLayout();
            this.pnlBookTickets.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlViewEvents
            // 
            this.pnlViewEvents.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlViewEvents.Controls.Add(this.btnDeleteRow);
            this.pnlViewEvents.Controls.Add(this.btnClear);
            this.pnlViewEvents.Controls.Add(this.label6);
            this.pnlViewEvents.Controls.Add(this.txtEnterPrice);
            this.pnlViewEvents.Controls.Add(this.txtAddDate);
            this.pnlViewEvents.Controls.Add(this.label5);
            this.pnlViewEvents.Controls.Add(this.btnAdd);
            this.pnlViewEvents.Controls.Add(this.txtAddName);
            this.pnlViewEvents.Controls.Add(this.label4);
            this.pnlViewEvents.Controls.Add(this.btnCloseEvents);
            this.pnlViewEvents.Controls.Add(this.dgvEvents);
            this.pnlViewEvents.Controls.Add(this.label3);
            this.pnlViewEvents.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlViewEvents.Location = new System.Drawing.Point(701, 142);
            this.pnlViewEvents.Name = "pnlViewEvents";
            this.pnlViewEvents.Size = new System.Drawing.Size(633, 314);
            this.pnlViewEvents.TabIndex = 0;
            this.pnlViewEvents.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTicket_Paint);
            // 
            // btnDeleteRow
            // 
            this.btnDeleteRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteRow.Location = new System.Drawing.Point(430, 246);
            this.btnDeleteRow.Name = "btnDeleteRow";
            this.btnDeleteRow.Size = new System.Drawing.Size(179, 45);
            this.btnDeleteRow.TabIndex = 10;
            this.btnDeleteRow.Text = "SELECT AND DELETE ROW";
            this.btnDeleteRow.UseVisualStyleBackColor = true;
            this.btnDeleteRow.Click += new System.EventHandler(this.btnDeleteRow_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(227, 247);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(179, 45);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "CLEAR";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(437, 219);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 16);
            this.label6.TabIndex = 4;
            this.label6.Text = "Enter Price :";
            // 
            // txtEnterPrice
            // 
            this.txtEnterPrice.Location = new System.Drawing.Point(521, 216);
            this.txtEnterPrice.Name = "txtEnterPrice";
            this.txtEnterPrice.Size = new System.Drawing.Size(88, 22);
            this.txtEnterPrice.TabIndex = 4;
            // 
            // txtAddDate
            // 
            this.txtAddDate.Location = new System.Drawing.Point(326, 216);
            this.txtAddDate.Name = "txtAddDate";
            this.txtAddDate.Size = new System.Drawing.Size(105, 22);
            this.txtAddDate.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(241, 222);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(79, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "Event Date :";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(25, 247);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(179, 45);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "ADD";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnCreateEvent_Click);
            // 
            // txtAddName
            // 
            this.txtAddName.Location = new System.Drawing.Point(124, 219);
            this.txtAddName.Name = "txtAddName";
            this.txtAddName.Size = new System.Drawing.Size(111, 22);
            this.txtAddName.TabIndex = 5;
            this.txtAddName.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(22, 219);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "Event name :";
            // 
            // btnCloseEvents
            // 
            this.btnCloseEvents.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseEvents.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCloseEvents.ForeColor = System.Drawing.Color.Red;
            this.btnCloseEvents.Location = new System.Drawing.Point(592, 3);
            this.btnCloseEvents.Name = "btnCloseEvents";
            this.btnCloseEvents.Size = new System.Drawing.Size(36, 32);
            this.btnCloseEvents.TabIndex = 3;
            this.btnCloseEvents.Text = "X";
            this.btnCloseEvents.UseVisualStyleBackColor = true;
            this.btnCloseEvents.Click += new System.EventHandler(this.btnCloseEvents_Click);
            // 
            // dgvEvents
            // 
            this.dgvEvents.AllowUserToOrderColumns = true;
            this.dgvEvents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEvents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEvents.Location = new System.Drawing.Point(25, 48);
            this.dgvEvents.Name = "dgvEvents";
            this.dgvEvents.RowHeadersWidth = 51;
            this.dgvEvents.RowTemplate.Height = 24;
            this.dgvEvents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEvents.Size = new System.Drawing.Size(584, 150);
            this.dgvEvents.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(22, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(114, 16);
            this.label3.TabIndex = 1;
            this.label3.Text = "Available Events :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century", 12F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(149, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Welcome User ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(161, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Please select next action :";
            // 
            // btnViewEvents
            // 
            this.btnViewEvents.Font = new System.Drawing.Font("Century", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewEvents.Location = new System.Drawing.Point(12, 91);
            this.btnViewEvents.Name = "btnViewEvents";
            this.btnViewEvents.Size = new System.Drawing.Size(162, 56);
            this.btnViewEvents.TabIndex = 3;
            this.btnViewEvents.Text = "View Events";
            this.btnViewEvents.UseVisualStyleBackColor = true;
            this.btnViewEvents.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnRegistration
            // 
            this.btnRegistration.Font = new System.Drawing.Font("Century", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistration.Location = new System.Drawing.Point(12, 153);
            this.btnRegistration.Name = "btnRegistration";
            this.btnRegistration.Size = new System.Drawing.Size(162, 47);
            this.btnRegistration.TabIndex = 10;
            this.btnRegistration.Text = "Registration";
            this.btnRegistration.UseVisualStyleBackColor = true;
            this.btnRegistration.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // pnlRegister
            // 
            this.pnlRegister.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRegister.Controls.Add(this.label14);
            this.pnlRegister.Controls.Add(this.btnRegister);
            this.pnlRegister.Controls.Add(this.txtAge);
            this.pnlRegister.Controls.Add(this.label10);
            this.pnlRegister.Controls.Add(this.btnCloseEvents2);
            this.pnlRegister.Controls.Add(this.label9);
            this.pnlRegister.Controls.Add(this.txtPhoneNumber);
            this.pnlRegister.Controls.Add(this.txtEmail);
            this.pnlRegister.Controls.Add(this.label8);
            this.pnlRegister.Controls.Add(this.txtEnterName);
            this.pnlRegister.Controls.Add(this.label7);
            this.pnlRegister.Location = new System.Drawing.Point(204, 28);
            this.pnlRegister.Name = "pnlRegister";
            this.pnlRegister.Size = new System.Drawing.Size(491, 299);
            this.pnlRegister.TabIndex = 10;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(188, 3);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(99, 20);
            this.label14.TabIndex = 21;
            this.label14.Text = "Registration";
            // 
            // btnRegister
            // 
            this.btnRegister.Location = new System.Drawing.Point(29, 232);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(121, 23);
            this.btnRegister.TabIndex = 20;
            this.btnRegister.Text = "REGISTER";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // txtAge
            // 
            this.txtAge.Location = new System.Drawing.Point(104, 149);
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(100, 22);
            this.txtAge.TabIndex = 19;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(26, 152);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(72, 16);
            this.label10.TabIndex = 18;
            this.label10.Text = "Enter Age :";
            // 
            // btnCloseEvents2
            // 
            this.btnCloseEvents2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseEvents2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCloseEvents2.ForeColor = System.Drawing.Color.Red;
            this.btnCloseEvents2.Location = new System.Drawing.Point(450, 3);
            this.btnCloseEvents2.Name = "btnCloseEvents2";
            this.btnCloseEvents2.Size = new System.Drawing.Size(36, 32);
            this.btnCloseEvents2.TabIndex = 16;
            this.btnCloseEvents2.Text = "X";
            this.btnCloseEvents2.UseVisualStyleBackColor = true;
            this.btnCloseEvents2.Click += new System.EventHandler(this.btnCloseEvents2_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(26, 113);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(133, 16);
            this.label9.TabIndex = 15;
            this.label9.Text = "Enter phone number :";
            // 
            // txtPhoneNumber
            // 
            this.txtPhoneNumber.Location = new System.Drawing.Point(192, 110);
            this.txtPhoneNumber.Name = "txtPhoneNumber";
            this.txtPhoneNumber.Size = new System.Drawing.Size(126, 22);
            this.txtPhoneNumber.TabIndex = 14;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(192, 73);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(126, 22);
            this.txtEmail.TabIndex = 11;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(26, 73);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(133, 16);
            this.label8.TabIndex = 13;
            this.label8.Text = "Enter email address :";
            // 
            // txtEnterName
            // 
            this.txtEnterName.Location = new System.Drawing.Point(142, 38);
            this.txtEnterName.Name = "txtEnterName";
            this.txtEnterName.Size = new System.Drawing.Size(100, 22);
            this.txtEnterName.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(26, 41);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(100, 16);
            this.label7.TabIndex = 11;
            this.label7.Text = "Enter full name :";
            // 
            // cmbSelectEvent
            // 
            this.cmbSelectEvent.FormattingEnabled = true;
            this.cmbSelectEvent.Location = new System.Drawing.Point(120, 45);
            this.cmbSelectEvent.Name = "cmbSelectEvent";
            this.cmbSelectEvent.Size = new System.Drawing.Size(121, 24);
            this.cmbSelectEvent.TabIndex = 17;
            this.cmbSelectEvent.SelectedIndexChanged += new System.EventHandler(this.cmbSelectEvent_SelectedIndexChanged);
            // 
            // pnlBookTickets
            // 
            this.pnlBookTickets.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBookTickets.Controls.Add(this.btnClose3);
            this.pnlBookTickets.Controls.Add(this.btnBook);
            this.pnlBookTickets.Controls.Add(this.txtNumTickets);
            this.pnlBookTickets.Controls.Add(this.label13);
            this.pnlBookTickets.Controls.Add(this.label12);
            this.pnlBookTickets.Controls.Add(this.label11);
            this.pnlBookTickets.Controls.Add(this.cmbSelectEvent);
            this.pnlBookTickets.Location = new System.Drawing.Point(204, 333);
            this.pnlBookTickets.Name = "pnlBookTickets";
            this.pnlBookTickets.Size = new System.Drawing.Size(371, 190);
            this.pnlBookTickets.TabIndex = 11;
            // 
            // btnClose3
            // 
            this.btnClose3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose3.ForeColor = System.Drawing.Color.Red;
            this.btnClose3.Location = new System.Drawing.Point(330, 3);
            this.btnClose3.Name = "btnClose3";
            this.btnClose3.Size = new System.Drawing.Size(36, 32);
            this.btnClose3.TabIndex = 22;
            this.btnClose3.Text = "X";
            this.btnClose3.UseVisualStyleBackColor = true;
            this.btnClose3.Click += new System.EventHandler(this.btnClose3_Click);
            // 
            // btnBook
            // 
            this.btnBook.Location = new System.Drawing.Point(69, 141);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(88, 30);
            this.btnBook.TabIndex = 21;
            this.btnBook.Text = "BOOK";
            this.btnBook.UseVisualStyleBackColor = true;
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            // 
            // txtNumTickets
            // 
            this.txtNumTickets.Location = new System.Drawing.Point(125, 89);
            this.txtNumTickets.Name = "txtNumTickets";
            this.txtNumTickets.Size = new System.Drawing.Size(100, 22);
            this.txtNumTickets.TabIndex = 20;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(3, 92);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(116, 16);
            this.label13.TabIndex = 19;
            this.label13.Text = "Number of tickets :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(3, 48);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(87, 16);
            this.label12.TabIndex = 18;
            this.label12.Text = "Select event :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(142, 5);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(86, 16);
            this.label11.TabIndex = 0;
            this.label11.Text = "Book Tickets";
            // 
            // btnBookTickets
            // 
            this.btnBookTickets.Font = new System.Drawing.Font("Century", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBookTickets.Location = new System.Drawing.Point(12, 206);
            this.btnBookTickets.Name = "btnBookTickets";
            this.btnBookTickets.Size = new System.Drawing.Size(162, 45);
            this.btnBookTickets.TabIndex = 12;
            this.btnBookTickets.Text = "Book Tickets";
            this.btnBookTickets.UseVisualStyleBackColor = true;
            this.btnBookTickets.Click += new System.EventHandler(this.btnBookTickets_Click);
            // 
            // btnDisplayTicket
            // 
            this.btnDisplayTicket.Font = new System.Drawing.Font("Century", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDisplayTicket.Location = new System.Drawing.Point(12, 257);
            this.btnDisplayTicket.Name = "btnDisplayTicket";
            this.btnDisplayTicket.Size = new System.Drawing.Size(164, 45);
            this.btnDisplayTicket.TabIndex = 10;
            this.btnDisplayTicket.Text = "Display Ticket";
            this.btnDisplayTicket.UseVisualStyleBackColor = true;
            this.btnDisplayTicket.Click += new System.EventHandler(this.button2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1420, 535);
            this.Controls.Add(this.btnDisplayTicket);
            this.Controls.Add(this.btnBookTickets);
            this.Controls.Add(this.pnlBookTickets);
            this.Controls.Add(this.pnlRegister);
            this.Controls.Add(this.btnRegistration);
            this.Controls.Add(this.btnViewEvents);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pnlViewEvents);
            this.Name = "Form1";
            this.Text = "Form1";
            this.pnlViewEvents.ResumeLayout(false);
            this.pnlViewEvents.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).EndInit();
            this.pnlRegister.ResumeLayout(false);
            this.pnlRegister.PerformLayout();
            this.pnlBookTickets.ResumeLayout(false);
            this.pnlBookTickets.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlViewEvents;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnViewEvents;
        private System.Windows.Forms.DataGridView dgvEvents;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnCloseEvents;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtAddName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtEnterPrice;
        private System.Windows.Forms.TextBox txtAddDate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnRegistration;
        private System.Windows.Forms.Panel pnlRegister;
        private System.Windows.Forms.TextBox txtEnterName;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtPhoneNumber;
        private System.Windows.Forms.Button btnCloseEvents2;
        private System.Windows.Forms.ComboBox cmbSelectEvent;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Panel pnlBookTickets;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnBookTickets;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtNumTickets;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btnClose3;
        private System.Windows.Forms.Button btnDisplayTicket;
        private System.Windows.Forms.Button btnDeleteRow;
    }
}

