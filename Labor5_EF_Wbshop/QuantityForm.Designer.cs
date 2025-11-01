namespace Labor5_EF_Wbshop
{
    partial class QuantityForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtProductID = new System.Windows.Forms.TextBox();
            this.txtQuantityAdd = new System.Windows.Forms.TextBox();
            this.IncQuantityButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Product ID:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(22, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Added Quantity:";
            // 
            // txtProductID
            // 
            this.txtProductID.Location = new System.Drawing.Point(111, 22);
            this.txtProductID.Name = "txtProductID";
            this.txtProductID.Size = new System.Drawing.Size(125, 20);
            this.txtProductID.TabIndex = 2;
            // 
            // txtQuantityAdd
            // 
            this.txtQuantityAdd.Location = new System.Drawing.Point(111, 67);
            this.txtQuantityAdd.Name = "txtQuantityAdd";
            this.txtQuantityAdd.Size = new System.Drawing.Size(125, 20);
            this.txtQuantityAdd.TabIndex = 3;
            // 
            // IncQuantityButton
            // 
            this.IncQuantityButton.Location = new System.Drawing.Point(28, 110);
            this.IncQuantityButton.Name = "IncQuantityButton";
            this.IncQuantityButton.Size = new System.Drawing.Size(83, 22);
            this.IncQuantityButton.TabIndex = 4;
            this.IncQuantityButton.Text = "IncQuantity";
            this.IncQuantityButton.UseVisualStyleBackColor = true;
            this.IncQuantityButton.Click += new System.EventHandler(this.IncQuantityButton_Click);
            // 
            // QuantityForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.IncQuantityButton);
            this.Controls.Add(this.txtQuantityAdd);
            this.Controls.Add(this.txtProductID);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "QuantityForm";
            this.Text = "QuantityForm";
            this.Load += new System.EventHandler(this.QuantityForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtProductID;
        private System.Windows.Forms.TextBox txtQuantityAdd;
        private System.Windows.Forms.Button IncQuantityButton;
    }
}