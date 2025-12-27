namespace Clase_10_09_24
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            button1 = new Button();
            label2 = new Label();
            label3 = new Label();
            txtMatrícula = new TextBox();
            txtTipo = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Louis George Cafe", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(47, 38);
            label1.Name = "label1";
            label1.Size = new Size(184, 17);
            label1.TabIndex = 0;
            label1.Text = "TALLER DE REPARACIÓN";
            // 
            // button1
            // 
            button1.Font = new Font("Louis George Cafe", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.FromArgb(20, 20, 20);
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(484, 183);
            button1.Name = "button1";
            button1.Size = new Size(100, 36);
            button1.TabIndex = 1;
            button1.Text = "Agregar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Louis George Cafe", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(47, 126);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 2;
            label2.Text = "Matrícula:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Louis George Cafe", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(47, 194);
            label3.Name = "label3";
            label3.Size = new Size(124, 15);
            label3.TabIndex = 3;
            label3.Text = "Tipo de Reparación:";
            // 
            // txtMatrícula
            // 
            txtMatrícula.BackColor = Color.FromArgb(20, 20, 20);
            txtMatrícula.Location = new Point(190, 123);
            txtMatrícula.Name = "txtMatrícula";
            txtMatrícula.Size = new Size(250, 23);
            txtMatrícula.TabIndex = 4;
            // 
            // txtTipo
            // 
            txtTipo.BackColor = Color.FromArgb(20, 20, 20);
            txtTipo.Location = new Point(190, 191);
            txtTipo.Name = "txtTipo";
            txtTipo.Size = new Size(250, 23);
            txtTipo.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 20, 20);
            ClientSize = new Size(1180, 631);
            Controls.Add(txtTipo);
            Controls.Add(txtMatrícula);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Label label2;
        private Label label3;
        private TextBox txtMatrícula;
        private TextBox txtTipo;
    }
}
