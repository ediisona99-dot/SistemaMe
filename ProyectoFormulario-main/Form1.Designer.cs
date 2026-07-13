namespace EventosWindowsForms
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            txtSoloNumeros = new TextBox();
            panelimagenes = new Panel();
            btnIniciarTimer = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(376, 120);
            label1.Name = "label1";
            label1.Size = new Size(132, 25);
            label1.TabIndex = 0;
            label1.Text = "Estado:Inactivo";
            // 
            // txtSoloNumeros
            // 
            txtSoloNumeros.Location = new Point(376, 158);
            txtSoloNumeros.Name = "txtSoloNumeros";
            txtSoloNumeros.Size = new Size(150, 31);
            txtSoloNumeros.TabIndex = 1;
            // 
            // panelimagenes
            // 
            panelimagenes.BackColor = SystemColors.AppWorkspace;
            panelimagenes.BorderStyle = BorderStyle.FixedSingle;
            panelimagenes.Location = new Point(347, 204);
            panelimagenes.Name = "panelimagenes";
            panelimagenes.Size = new Size(200, 300);
            panelimagenes.TabIndex = 2;
            // 
            // btnIniciarTimer
            // 
            btnIniciarTimer.Location = new Point(396, 510);
            btnIniciarTimer.Name = "btnIniciarTimer";
            btnIniciarTimer.Size = new Size(112, 34);
            btnIniciarTimer.TabIndex = 3;
            btnIniciarTimer.Text = "Iniciar Temporizador\r\n";
            btnIniciarTimer.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 550);
            Controls.Add(btnIniciarTimer);
            Controls.Add(panelimagenes);
            Controls.Add(txtSoloNumeros);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSoloNumeros;
        private Panel panelimagenes;
        private Button btnIniciarTimer;
        private System.Windows.Forms.Timer timer1;
    }
}
