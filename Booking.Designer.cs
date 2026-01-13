namespace Mini_Project_2699902
{
    partial class Booking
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bookingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbMatch = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.UpDwnNumPpl = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.chckPark = new System.Windows.Forms.CheckBox();
            this.chckHospServ = new System.Windows.Forms.CheckBox();
            this.grpSeating = new System.Windows.Forms.GroupBox();
            this.radSuite = new System.Windows.Forms.RadioButton();
            this.radBehindStmp = new System.Windows.Forms.RadioButton();
            this.radGeneral = new System.Windows.Forms.RadioButton();
            this.radBestStands = new System.Windows.Forms.RadioButton();
            this.label5 = new System.Windows.Forms.Label();
            this.lblNumTickets = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblMatchName = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblTotCost = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UpDwnNumPpl)).BeginInit();
            this.grpSeating.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.bookingToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(732, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clearToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // clearToolStripMenuItem
            // 
            this.clearToolStripMenuItem.Name = "clearToolStripMenuItem";
            this.clearToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.clearToolStripMenuItem.Text = "Clear";
            this.clearToolStripMenuItem.Click += new System.EventHandler(this.clearToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.exitToolStripMenuItem.Text = "Return";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // bookingToolStripMenuItem
            // 
            this.bookingToolStripMenuItem.Name = "bookingToolStripMenuItem";
            this.bookingToolStripMenuItem.Size = new System.Drawing.Size(95, 20);
            this.bookingToolStripMenuItem.Text = "Make Booking";
            this.bookingToolStripMenuItem.Click += new System.EventHandler(this.bookingToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Nova", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(294, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(121, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "STARS 2024";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(24, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Match";
            // 
            // cmbMatch
            // 
            this.cmbMatch.FormattingEnabled = true;
            this.cmbMatch.Location = new System.Drawing.Point(148, 73);
            this.cmbMatch.Name = "cmbMatch";
            this.cmbMatch.Size = new System.Drawing.Size(121, 21);
            this.cmbMatch.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(24, 118);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Number of People";
            // 
            // UpDwnNumPpl
            // 
            this.UpDwnNumPpl.Location = new System.Drawing.Point(148, 118);
            this.UpDwnNumPpl.Name = "UpDwnNumPpl";
            this.UpDwnNumPpl.Size = new System.Drawing.Size(120, 20);
            this.UpDwnNumPpl.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(24, 160);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(30, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Date";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(148, 160);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker1.TabIndex = 7;
            // 
            // chckPark
            // 
            this.chckPark.AutoSize = true;
            this.chckPark.Location = new System.Drawing.Point(393, 72);
            this.chckPark.Name = "chckPark";
            this.chckPark.Size = new System.Drawing.Size(109, 17);
            this.chckPark.TabIndex = 8;
            this.chckPark.Text = "Parking required?";
            this.chckPark.UseVisualStyleBackColor = true;
            // 
            // chckHospServ
            // 
            this.chckHospServ.AutoSize = true;
            this.chckHospServ.Location = new System.Drawing.Point(526, 72);
            this.chckHospServ.Name = "chckHospServ";
            this.chckHospServ.Size = new System.Drawing.Size(124, 17);
            this.chckHospServ.TabIndex = 9;
            this.chckHospServ.Text = "Full hospital service?";
            this.chckHospServ.UseVisualStyleBackColor = true;
            // 
            // grpSeating
            // 
            this.grpSeating.Controls.Add(this.radSuite);
            this.grpSeating.Controls.Add(this.radBehindStmp);
            this.grpSeating.Controls.Add(this.radGeneral);
            this.grpSeating.Controls.Add(this.radBestStands);
            this.grpSeating.Location = new System.Drawing.Point(393, 118);
            this.grpSeating.Name = "grpSeating";
            this.grpSeating.Size = new System.Drawing.Size(200, 107);
            this.grpSeating.TabIndex = 10;
            this.grpSeating.TabStop = false;
            this.grpSeating.Text = "Seating";
            // 
            // radSuite
            // 
            this.radSuite.AutoSize = true;
            this.radSuite.Location = new System.Drawing.Point(13, 84);
            this.radSuite.Name = "radSuite";
            this.radSuite.Size = new System.Drawing.Size(49, 17);
            this.radSuite.TabIndex = 3;
            this.radSuite.TabStop = true;
            this.radSuite.Text = "Suite";
            this.radSuite.UseVisualStyleBackColor = true;
            // 
            // radBehindStmp
            // 
            this.radBehindStmp.AutoSize = true;
            this.radBehindStmp.Location = new System.Drawing.Point(13, 63);
            this.radBehindStmp.Name = "radBehindStmp";
            this.radBehindStmp.Size = new System.Drawing.Size(135, 17);
            this.radBehindStmp.TabIndex = 2;
            this.radBehindStmp.TabStop = true;
            this.radBehindStmp.Text = "Behind Stumps (lowest)";
            this.radBehindStmp.UseVisualStyleBackColor = true;
            // 
            // radGeneral
            // 
            this.radGeneral.AutoSize = true;
            this.radGeneral.Location = new System.Drawing.Point(13, 40);
            this.radGeneral.Name = "radGeneral";
            this.radGeneral.Size = new System.Drawing.Size(89, 17);
            this.radGeneral.TabIndex = 1;
            this.radGeneral.TabStop = true;
            this.radGeneral.Text = "General open";
            this.radGeneral.UseVisualStyleBackColor = true;
            // 
            // radBestStands
            // 
            this.radBestStands.AutoSize = true;
            this.radBestStands.Location = new System.Drawing.Point(13, 19);
            this.radBestStands.Name = "radBestStands";
            this.radBestStands.Size = new System.Drawing.Size(91, 17);
            this.radBestStands.TabIndex = 0;
            this.radBestStands.TabStop = true;
            this.radBestStands.Text = "Best in stands";
            this.radBestStands.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(24, 270);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "You have booked:";
            // 
            // lblNumTickets
            // 
            this.lblNumTickets.AutoSize = true;
            this.lblNumTickets.Location = new System.Drawing.Point(136, 270);
            this.lblNumTickets.Name = "lblNumTickets";
            this.lblNumTickets.Size = new System.Drawing.Size(14, 13);
            this.lblNumTickets.TabIndex = 13;
            this.lblNumTickets.Text = "X";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(176, 270);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 13);
            this.label6.TabIndex = 14;
            this.label6.Text = "tickets for";
            // 
            // lblMatchName
            // 
            this.lblMatchName.AutoSize = true;
            this.lblMatchName.Location = new System.Drawing.Point(249, 270);
            this.lblMatchName.Name = "lblMatchName";
            this.lblMatchName.Size = new System.Drawing.Size(28, 13);
            this.lblMatchName.TabIndex = 15;
            this.lblMatchName.Text = "XXX";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(304, 270);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(19, 13);
            this.label7.TabIndex = 16;
            this.label7.Text = "on";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(358, 270);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(42, 13);
            this.lblDate.TabIndex = 17;
            this.lblDate.Text = "XXXXX";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(24, 308);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(84, 13);
            this.label8.TabIndex = 18;
            this.label8.Text = "The cost will be:";
            // 
            // lblTotCost
            // 
            this.lblTotCost.AutoSize = true;
            this.lblTotCost.Location = new System.Drawing.Point(136, 308);
            this.lblTotCost.Name = "lblTotCost";
            this.lblTotCost.Size = new System.Drawing.Size(21, 13);
            this.lblTotCost.TabIndex = 19;
            this.lblTotCost.Text = "XX";
            // 
            // Booking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(732, 337);
            this.Controls.Add(this.chckHospServ);
            this.Controls.Add(this.chckPark);
            this.Controls.Add(this.lblTotCost);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.lblMatchName);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblNumTickets);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.grpSeating);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.UpDwnNumPpl);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbMatch);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Booking";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UpDwnNumPpl)).EndInit();
            this.grpSeating.ResumeLayout(false);
            this.grpSeating.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem bookingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clearToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbMatch;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown UpDwnNumPpl;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox chckPark;
        private System.Windows.Forms.CheckBox chckHospServ;
        private System.Windows.Forms.GroupBox grpSeating;
        private System.Windows.Forms.RadioButton radBestStands;
        private System.Windows.Forms.RadioButton radBehindStmp;
        private System.Windows.Forms.RadioButton radGeneral;
        private System.Windows.Forms.RadioButton radSuite;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblNumTickets;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblMatchName;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblTotCost;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
    }
}