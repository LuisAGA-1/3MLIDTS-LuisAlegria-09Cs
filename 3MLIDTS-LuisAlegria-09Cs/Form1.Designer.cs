namespace _3MLIDTS_LuisAlegria_09Cs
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
            this.btnConectar = new System.Windows.Forms.Button();
            this.lbTemperatura = new System.Windows.Forms.Label();
            this.btnDesconectar = new System.Windows.Forms.Button();
            this.tbLimiteTemp = new System.Windows.Forms.TextBox();
            this.lbConexxion = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnConectar
            // 
            this.btnConectar.Location = new System.Drawing.Point(161, 253);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(75, 23);
            this.btnConectar.TabIndex = 0;
            this.btnConectar.Text = "Conectar";
            this.btnConectar.UseVisualStyleBackColor = false;
            // 
            // lbTemperatura
            // 
            this.lbTemperatura.AutoSize = true;
            this.lbTemperatura.Location = new System.Drawing.Point(173, 170);
            this.lbTemperatura.Name = "lbTemperatura";
            this.lbTemperatura.Size = new System.Drawing.Size(85, 16);
            this.lbTemperatura.TabIndex = 1;
            this.lbTemperatura.Text = "Temperatura";
            // 
            // btnDesconectar
            // 
            this.btnDesconectar.Location = new System.Drawing.Point(275, 253);
            this.btnDesconectar.Name = "btnDesconectar";
            this.btnDesconectar.Size = new System.Drawing.Size(108, 23);
            this.btnDesconectar.TabIndex = 2;
            this.btnDesconectar.Text = "Desconectar";
            this.btnDesconectar.UseVisualStyleBackColor = true;
            // 
            // tbLimiteTemp
            // 
            this.tbLimiteTemp.Location = new System.Drawing.Point(176, 97);
            this.tbLimiteTemp.Name = "tbLimiteTemp";
            this.tbLimiteTemp.Size = new System.Drawing.Size(150, 22);
            this.tbLimiteTemp.TabIndex = 5;
            // 
            // lbConexxion
            // 
            this.lbConexxion.AutoSize = true;
            this.lbConexxion.Location = new System.Drawing.Point(173, 205);
            this.lbConexxion.Name = "lbConexxion";
            this.lbConexxion.Size = new System.Drawing.Size(63, 16);
            this.lbConexxion.TabIndex = 6;
            this.lbConexxion.Text = "Conexion";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(173, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Limite de Temperatura";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbConexxion);
            this.Controls.Add(this.tbLimiteTemp);
            this.Controls.Add(this.btnDesconectar);
            this.Controls.Add(this.lbTemperatura);
            this.Controls.Add(this.btnConectar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.Label lbTemperatura;
        private System.Windows.Forms.Button btnDesconectar;
        private System.Windows.Forms.TextBox tbLimiteTemp;
        private System.Windows.Forms.Label lbConexxion;
        private System.Windows.Forms.Label label1;
    }
}

