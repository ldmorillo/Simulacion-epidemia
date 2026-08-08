namespace Frontend
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.btnIniciar = new System.Windows.Forms.Button();
            this.pictureBoxSecuencial = new System.Windows.Forms.PictureBox();
            this.pictureBoxParalelo = new System.Windows.Forms.PictureBox();
            this.lblEstadoSecuencial = new System.Windows.Forms.Label();
            this.lblEstadoParalelo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSecuencial)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxParalelo)).BeginInit();
            this.SuspendLayout();
            //
            // btnIniciar
            //
            this.btnIniciar.Location = new System.Drawing.Point(350, 20);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(180, 35);
            this.btnIniciar.TabIndex = 0;
            this.btnIniciar.Text = "Iniciar Simulación";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.BtnIniciar_Click);
            //
            // pictureBoxSecuencial
            //
            this.pictureBoxSecuencial.BackColor = System.Drawing.Color.White;
            this.pictureBoxSecuencial.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxSecuencial.Location = new System.Drawing.Point(30, 80);
            this.pictureBoxSecuencial.Name = "pictureBoxSecuencial";
            this.pictureBoxSecuencial.Size = new System.Drawing.Size(380, 380);
            this.pictureBoxSecuencial.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxSecuencial.TabIndex = 1;
            this.pictureBoxSecuencial.TabStop = false;
            //
            // pictureBoxParalelo
            //
            this.pictureBoxParalelo.BackColor = System.Drawing.Color.White;
            this.pictureBoxParalelo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxParalelo.Location = new System.Drawing.Point(450, 80);
            this.pictureBoxParalelo.Name = "pictureBoxParalelo";
            this.pictureBoxParalelo.Size = new System.Drawing.Size(380, 380);
            this.pictureBoxParalelo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxParalelo.TabIndex = 2;
            this.pictureBoxParalelo.TabStop = false;
            //
            // lblEstadoSecuencial
            //
            this.lblEstadoSecuencial.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEstadoSecuencial.Location = new System.Drawing.Point(30, 470);
            this.lblEstadoSecuencial.Name = "lblEstadoSecuencial";
            this.lblEstadoSecuencial.Size = new System.Drawing.Size(380, 23);
            this.lblEstadoSecuencial.TabIndex = 3;
            this.lblEstadoSecuencial.Text = "Secuencial - Día 0";
            this.lblEstadoSecuencial.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblEstadoParalelo
            //
            this.lblEstadoParalelo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEstadoParalelo.Location = new System.Drawing.Point(450, 470);
            this.lblEstadoParalelo.Name = "lblEstadoParalelo";
            this.lblEstadoParalelo.Size = new System.Drawing.Size(380, 23);
            this.lblEstadoParalelo.TabIndex = 4;
            this.lblEstadoParalelo.Text = "Paralelo - Día 0";
            this.lblEstadoParalelo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // Form1
            //
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.lblEstadoParalelo);
            this.Controls.Add(this.lblEstadoSecuencial);
            this.Controls.Add(this.pictureBoxParalelo);
            this.Controls.Add(this.pictureBoxSecuencial);
            this.Controls.Add(this.btnIniciar);
            this.Name = "Form1";
            this.Text = "Simulación Monte-Carlo de Epidemias";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSecuencial)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxParalelo)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.PictureBox pictureBoxSecuencial;
        private System.Windows.Forms.PictureBox pictureBoxParalelo;
        private System.Windows.Forms.Label lblEstadoSecuencial;
        private System.Windows.Forms.Label lblEstadoParalelo;
    }
}
