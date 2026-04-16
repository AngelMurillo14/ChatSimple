namespace ChatSimple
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
            btnIniciarServidor = new Button();
            rtbHistorial = new RichTextBox();
            label1 = new Label();
            txtPuerto = new TextBox();
            btnEnviar = new Button();
            txtMensaje = new TextBox();
            label2 = new Label();
            txtIP = new TextBox();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // btnIniciarServidor
            // 
            btnIniciarServidor.Location = new Point(258, 26);
            btnIniciarServidor.Name = "btnIniciarServidor";
            btnIniciarServidor.Size = new Size(141, 23);
            btnIniciarServidor.TabIndex = 0;
            btnIniciarServidor.Text = "Iniciar Servidor";
            btnIniciarServidor.UseVisualStyleBackColor = true;
            btnIniciarServidor.Click += btnIniciarServidor_Click;
            // 
            // rtbHistorial
            // 
            rtbHistorial.Location = new Point(12, 86);
            rtbHistorial.Name = "rtbHistorial";
            rtbHistorial.Size = new Size(387, 188);
            rtbHistorial.TabIndex = 1;
            rtbHistorial.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(17, 15);
            label1.TabIndex = 2;
            label1.Text = "IP";
            // 
            // txtPuerto
            // 
            txtPuerto.Location = new Point(118, 27);
            txtPuerto.Name = "txtPuerto";
            txtPuerto.Size = new Size(100, 23);
            txtPuerto.TabIndex = 3;
            // 
            // btnEnviar
            // 
            btnEnviar.Location = new Point(324, 305);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(75, 23);
            btnEnviar.TabIndex = 4;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = true;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // txtMensaje
            // 
            txtMensaje.Location = new Point(12, 306);
            txtMensaje.Name = "txtMensaje";
            txtMensaje.Size = new Size(306, 23);
            txtMensaje.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(118, 8);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 6;
            label2.Text = "Puerto";
            // 
            // txtIP
            // 
            txtIP.Location = new Point(12, 26);
            txtIP.Name = "txtIP";
            txtIP.Size = new Size(100, 23);
            txtIP.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 68);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 8;
            label3.Text = "Mensajes";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 288);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 9;
            label4.Text = "Mensaje";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(416, 346);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtIP);
            Controls.Add(label2);
            Controls.Add(txtMensaje);
            Controls.Add(btnEnviar);
            Controls.Add(txtPuerto);
            Controls.Add(label1);
            Controls.Add(rtbHistorial);
            Controls.Add(btnIniciarServidor);
            Name = "Form1";
            Text = "ChatSimple";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnIniciarServidor;
        private RichTextBox rtbHistorial;
        private Label label1;
        private TextBox txtPuerto;
        private Button btnEnviar;
        private TextBox txtMensaje;
        private Label label2;
        private TextBox txtIP;
        private Label label3;
        private Label label4;
    }
}
