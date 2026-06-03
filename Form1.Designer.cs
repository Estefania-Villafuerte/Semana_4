namespace ProyectoEventos
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        // Controles añadidos: labelStatus, textBoxDigits, panelDrop, buttonStartTimer, timer1
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.labelStatus = new System.Windows.Forms.Label();
            this.textBoxDigits = new System.Windows.Forms.TextBox();
            this.panelDrop = new System.Windows.Forms.Panel();
            this.buttonStartTimer = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // labelStatus
            // 
            this.labelStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelStatus.Location = new System.Drawing.Point(12, 9);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(200, 30);
            this.labelStatus.TabIndex = 0;
            this.labelStatus.Text = "Estado: listo (haz click)";
            this.labelStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelStatus.Click += new System.EventHandler(this.labelStatus_Click);
            // 
            // textBoxDigits
            // 
            this.textBoxDigits.Location = new System.Drawing.Point(12, 50);
            this.textBoxDigits.Name = "textBoxDigits";
            this.textBoxDigits.Size = new System.Drawing.Size(200, 26);
            this.textBoxDigits.TabIndex = 1;
            // 
            // panelDrop
            // 
            this.panelDrop.AllowDrop = true;
            this.panelDrop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDrop.Location = new System.Drawing.Point(230, 9);
            this.panelDrop.Name = "panelDrop";
            this.panelDrop.Size = new System.Drawing.Size(350, 300);
            this.panelDrop.TabIndex = 2;
            // 
            // buttonStartTimer
            // 
            this.buttonStartTimer.Location = new System.Drawing.Point(12, 70);
            this.buttonStartTimer.Name = "buttonStartTimer";
            this.buttonStartTimer.Size = new System.Drawing.Size(200, 30);
            this.buttonStartTimer.TabIndex = 3;
            this.buttonStartTimer.Text = "Iniciar Timer";
            this.buttonStartTimer.UseVisualStyleBackColor = true;
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonStartTimer);
            this.Controls.Add(this.panelDrop);
            this.Controls.Add(this.textBoxDigits);
            this.Controls.Add(this.labelStatus);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.TextBox textBoxDigits;
        private System.Windows.Forms.Panel panelDrop;
        private System.Windows.Forms.Button buttonStartTimer;
        private System.Windows.Forms.Timer timer1;

        #endregion
    }
}

