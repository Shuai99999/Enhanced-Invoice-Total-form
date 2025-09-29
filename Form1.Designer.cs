namespace Enhanced_Invoice_Total_form
{
    partial class Form_invoiceTotal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCustomerType = new Label();
            lblSubtotal = new Label();
            lblDiscountPercent = new Label();
            lblDiscountAmount = new Label();
            lblTotal = new Label();
            txtCustomerType = new TextBox();
            txtSubtotal = new TextBox();
            txtDiscountPct = new TextBox();
            txtDiscountAmt = new TextBox();
            txtTotal = new TextBox();
            btnCalculate = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblCustomerType
            // 
            lblCustomerType.AutoSize = true;
            lblCustomerType.Location = new Point(47, 67);
            lblCustomerType.Name = "lblCustomerType";
            lblCustomerType.Size = new Size(110, 20);
            lblCustomerType.TabIndex = 0;
            lblCustomerType.Text = "Customer Type:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(47, 116);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(68, 20);
            lblSubtotal.TabIndex = 1;
            lblSubtotal.Text = "&Subtotal:";
            // 
            // lblDiscountPercent
            // 
            lblDiscountPercent.AutoSize = true;
            lblDiscountPercent.Location = new Point(47, 165);
            lblDiscountPercent.Name = "lblDiscountPercent";
            lblDiscountPercent.Size = new Size(122, 20);
            lblDiscountPercent.TabIndex = 2;
            lblDiscountPercent.Text = "Discount Percent:";
            // 
            // lblDiscountAmount
            // 
            lblDiscountAmount.AutoSize = true;
            lblDiscountAmount.Location = new Point(47, 214);
            lblDiscountAmount.Name = "lblDiscountAmount";
            lblDiscountAmount.Size = new Size(127, 20);
            lblDiscountAmount.TabIndex = 3;
            lblDiscountAmount.Text = "Discount Amount:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(47, 263);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(45, 20);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "Total:";
            // 
            // txtCustomerType
            // 
            txtCustomerType.Location = new Point(238, 64);
            txtCustomerType.Name = "txtCustomerType";
            txtCustomerType.Size = new Size(125, 27);
            txtCustomerType.TabIndex = 5;
            // 
            // txtSubtotal
            // 
            txtSubtotal.Location = new Point(238, 113);
            txtSubtotal.Name = "txtSubtotal";
            txtSubtotal.Size = new Size(125, 27);
            txtSubtotal.TabIndex = 6;
            // 
            // txtDiscountPct
            // 
            txtDiscountPct.Location = new Point(238, 162);
            txtDiscountPct.Name = "txtDiscountPct";
            txtDiscountPct.ReadOnly = true;
            txtDiscountPct.Size = new Size(125, 27);
            txtDiscountPct.TabIndex = 7;
            // 
            // txtDiscountAmt
            // 
            txtDiscountAmt.Location = new Point(238, 211);
            txtDiscountAmt.Name = "txtDiscountAmt";
            txtDiscountAmt.ReadOnly = true;
            txtDiscountAmt.Size = new Size(125, 27);
            txtDiscountAmt.TabIndex = 8;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(238, 260);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(125, 27);
            txtTotal.TabIndex = 9;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(96, 337);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(94, 29);
            btnCalculate.TabIndex = 10;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(238, 337);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(94, 29);
            btnExit.TabIndex = 11;
            btnExit.Text = "E&xit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form_invoiceTotal
            // 
            AcceptButton = btnCalculate;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnExit;
            ClientSize = new Size(437, 450);
            Controls.Add(btnExit);
            Controls.Add(btnCalculate);
            Controls.Add(txtTotal);
            Controls.Add(txtDiscountAmt);
            Controls.Add(txtDiscountPct);
            Controls.Add(txtSubtotal);
            Controls.Add(txtCustomerType);
            Controls.Add(lblTotal);
            Controls.Add(lblDiscountAmount);
            Controls.Add(lblDiscountPercent);
            Controls.Add(lblSubtotal);
            Controls.Add(lblCustomerType);
            Name = "Form_invoiceTotal";
            Text = "Invoice Total";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCustomerType;
        private Label lblSubtotal;
        private Label lblDiscountPercent;
        private Label lblDiscountAmount;
        private Label lblTotal;
        private TextBox txtCustomerType;
        private TextBox txtSubtotal;
        private TextBox txtDiscountPct;
        private TextBox txtDiscountAmt;
        private TextBox txtTotal;
        private Button btnCalculate;
        private Button btnExit;
    }
}
