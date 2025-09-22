namespace reloj_checador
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
        private void InitializeComponent()
        {
            this.txtSalid = new System.Windows.Forms.TextBox();
            this.notificacion = new System.Windows.Forms.Label();
            this.fechaCompleta = new System.Windows.Forms.Label();
            this.userId = new System.Windows.Forms.TextBox();
            this.checar = new System.Windows.Forms.Button();
            this.timer_lab = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtSalid
            // 
            this.txtSalid.Location = new System.Drawing.Point(483, 203);
            this.txtSalid.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSalid.Multiline = true;
            this.txtSalid.Name = "txtSalid";
            this.txtSalid.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSalid.Size = new System.Drawing.Size(467, 166);
            this.txtSalid.TabIndex = 16;
            // 
            // notificacion
            // 
            this.notificacion.AutoSize = true;
            this.notificacion.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notificacion.Location = new System.Drawing.Point(20, 405);
            this.notificacion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.notificacion.Name = "notificacion";
            this.notificacion.Size = new System.Drawing.Size(118, 28);
            this.notificacion.TabIndex = 15;
            this.notificacion.Text = "Notificación";
            // 
            // fechaCompleta
            // 
            this.fechaCompleta.AutoSize = true;
            this.fechaCompleta.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fechaCompleta.Location = new System.Drawing.Point(43, 241);
            this.fechaCompleta.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.fechaCompleta.Name = "fechaCompleta";
            this.fechaCompleta.Size = new System.Drawing.Size(232, 41);
            this.fechaCompleta.TabIndex = 14;
            this.fechaCompleta.Text = "Fecha Completa";
            // 
            // userId
            // 
            this.userId.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.userId.Location = new System.Drawing.Point(563, 34);
            this.userId.Margin = new System.Windows.Forms.Padding(4);
            this.userId.Name = "userId";
            this.userId.Size = new System.Drawing.Size(275, 29);
            this.userId.TabIndex = 13;
            this.userId.Text = "Ingrese ID";
            this.userId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.userId.TextChanged += new System.EventHandler(this.userId_TextChanged);
            // 
            // checar
            // 
            this.checar.BackColor = System.Drawing.Color.LightGreen;
            this.checar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.checar.Location = new System.Drawing.Point(609, 85);
            this.checar.Margin = new System.Windows.Forms.Padding(4);
            this.checar.Name = "checar";
            this.checar.Size = new System.Drawing.Size(181, 33);
            this.checar.TabIndex = 12;
            this.checar.Text = "Checar";
            this.checar.UseVisualStyleBackColor = false;
            this.checar.Click += new System.EventHandler(this.checar_Click);
            // 
            // timer_lab
            // 
            this.timer_lab.AutoSize = true;
            this.timer_lab.Font = new System.Drawing.Font("Segoe UI", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.timer_lab.Location = new System.Drawing.Point(31, 145);
            this.timer_lab.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.timer_lab.Name = "timer_lab";
            this.timer_lab.Size = new System.Drawing.Size(230, 106);
            this.timer_lab.TabIndex = 11;
            this.timer_lab.Text = "Hora";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(970, 467);
            this.Controls.Add(this.txtSalid);
            this.Controls.Add(this.notificacion);
            this.Controls.Add(this.fechaCompleta);
            this.Controls.Add(this.userId);
            this.Controls.Add(this.checar);
            this.Controls.Add(this.timer_lab);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtSalid;
        private System.Windows.Forms.Label notificacion;
        private System.Windows.Forms.Label fechaCompleta;
        private System.Windows.Forms.TextBox userId;
        private System.Windows.Forms.Button checar;
        private System.Windows.Forms.Label timer_lab;
    }
}

