namespace Assignment_3._4
{
    partial class AddForm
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
            groupBox1 = new GroupBox();
            btnSubmit = new Button();
            cmbRoastLevel = new ComboBox();
            cmbCoffeeType = new ComboBox();
            txtCoffeeDesc = new TextBox();
            chkDecaf = new CheckBox();
            txtCoffeePrice = new TextBox();
            txtCoffeeName = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtCoffeeID = new TextBox();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSubmit);
            groupBox1.Controls.Add(cmbRoastLevel);
            groupBox1.Controls.Add(cmbCoffeeType);
            groupBox1.Controls.Add(txtCoffeeDesc);
            groupBox1.Controls.Add(chkDecaf);
            groupBox1.Controls.Add(txtCoffeePrice);
            groupBox1.Controls.Add(txtCoffeeName);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtCoffeeID);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Microsoft Tai Le", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(94, 36);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(408, 390);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Coffee List";
            // 
            // btnSubmit
            // 
            btnSubmit.Font = new Font("Microsoft Tai Le", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSubmit.Location = new Point(132, 336);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(113, 39);
            btnSubmit.TabIndex = 16;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // cmbRoastLevel
            // 
            cmbRoastLevel.Font = new Font("Microsoft Tai Le", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbRoastLevel.FormattingEnabled = true;
            cmbRoastLevel.Location = new Point(180, 162);
            cmbRoastLevel.Name = "cmbRoastLevel";
            cmbRoastLevel.Size = new Size(176, 24);
            cmbRoastLevel.TabIndex = 15;
            // 
            // cmbCoffeeType
            // 
            cmbCoffeeType.Font = new Font("Microsoft Tai Le", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCoffeeType.FormattingEnabled = true;
            cmbCoffeeType.Location = new Point(180, 102);
            cmbCoffeeType.Name = "cmbCoffeeType";
            cmbCoffeeType.Size = new Size(176, 24);
            cmbCoffeeType.TabIndex = 14;
            // 
            // txtCoffeeDesc
            // 
            txtCoffeeDesc.Font = new Font("Microsoft Tai Le", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCoffeeDesc.Location = new Point(180, 250);
            txtCoffeeDesc.Multiline = true;
            txtCoffeeDesc.Name = "txtCoffeeDesc";
            txtCoffeeDesc.Size = new Size(176, 68);
            txtCoffeeDesc.TabIndex = 13;
            // 
            // chkDecaf
            // 
            chkDecaf.AutoSize = true;
            chkDecaf.CheckAlign = ContentAlignment.MiddleRight;
            chkDecaf.Font = new Font("Microsoft Tai Le", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkDecaf.Location = new Point(115, 223);
            chkDecaf.Name = "chkDecaf";
            chkDecaf.Size = new Size(59, 20);
            chkDecaf.TabIndex = 12;
            chkDecaf.Text = "Decaf";
            chkDecaf.TextAlign = ContentAlignment.MiddleCenter;
            chkDecaf.UseVisualStyleBackColor = true;
            // 
            // txtCoffeePrice
            // 
            txtCoffeePrice.Font = new Font("Microsoft Tai Le", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCoffeePrice.Location = new Point(180, 192);
            txtCoffeePrice.Name = "txtCoffeePrice";
            txtCoffeePrice.Size = new Size(176, 24);
            txtCoffeePrice.TabIndex = 11;
            txtCoffeePrice.Validating += txtCoffeePrice_Validating;
            // 
            // txtCoffeeName
            // 
            txtCoffeeName.Font = new Font("Microsoft Tai Le", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCoffeeName.Location = new Point(180, 132);
            txtCoffeeName.Name = "txtCoffeeName";
            txtCoffeeName.Size = new Size(176, 24);
            txtCoffeeName.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Tai Le", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(70, 258);
            label7.Name = "label7";
            label7.Size = new Size(73, 16);
            label7.TabIndex = 7;
            label7.Text = "Description";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Tai Le", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(115, 195);
            label6.Name = "label6";
            label6.Size = new Size(35, 16);
            label6.TabIndex = 6;
            label6.Text = "Price";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Tai Le", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(77, 165);
            label4.Name = "label4";
            label4.Size = new Size(73, 16);
            label4.TabIndex = 4;
            label4.Text = "Roast Level";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Tai Le", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(70, 135);
            label3.Name = "label3";
            label3.Size = new Size(84, 16);
            label3.TabIndex = 3;
            label3.Text = "Coffee Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Tai Le", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(77, 105);
            label2.Name = "label2";
            label2.Size = new Size(77, 16);
            label2.TabIndex = 2;
            label2.Text = "Coffee Type";
            // 
            // txtCoffeeID
            // 
            txtCoffeeID.Font = new Font("Microsoft Tai Le", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCoffeeID.Location = new Point(180, 72);
            txtCoffeeID.Name = "txtCoffeeID";
            txtCoffeeID.Size = new Size(176, 24);
            txtCoffeeID.TabIndex = 1;
            txtCoffeeID.Validating += txtCoffeeID_Validating;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Tai Le", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(89, 75);
            label1.Name = "label1";
            label1.Size = new Size(61, 16);
            label1.TabIndex = 0;
            label1.Text = "Coffee ID";
            // 
            // AddForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(656, 450);
            Controls.Add(groupBox1);
            Name = "AddForm";
            Text = "AddForm";
            Load += AddForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtCoffeeID;
        private Label label1;
        private Label label7;
        private Label label6;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtCoffeePrice;
        private TextBox txtCoffeeName;
        private TextBox txtCoffeeDesc;
        private CheckBox chkDecaf;
        private ComboBox cmbRoastLevel;
        private ComboBox cmbCoffeeType;
        private Button btnSubmit;
    }
}