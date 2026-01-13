namespace Mini_Project_2699902
{
    partial class Admin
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
            this.btnAddMathes = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnAddMathes
            // 
            this.btnAddMathes.Location = new System.Drawing.Point(36, 64);
            this.btnAddMathes.Name = "btnAddMathes";
            this.btnAddMathes.Size = new System.Drawing.Size(114, 52);
            this.btnAddMathes.TabIndex = 0;
            this.btnAddMathes.Text = "Add Matches";
            this.btnAddMathes.UseVisualStyleBackColor = true;
            this.btnAddMathes.Click += new System.EventHandler(this.btnAddMathes_Click);
            // 
            // btnReturn
            // 
            this.btnReturn.Location = new System.Drawing.Point(178, 64);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(114, 52);
            this.btnReturn.TabIndex = 1;
            this.btnReturn.Text = "Return";
            this.btnReturn.UseVisualStyleBackColor = true;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // Admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(333, 198);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.btnAddMathes);
            this.Name = "Admin";
            this.Text = "Form2";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnAddMathes;
        private System.Windows.Forms.Button btnReturn;
    }
}