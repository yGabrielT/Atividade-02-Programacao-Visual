namespace Atividade02
{
    partial class Exercicio6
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
			this.btnAutenticar = new System.Windows.Forms.Button();
			this.txtSenha = new System.Windows.Forms.TextBox();
			this.txtUsuario = new System.Windows.Forms.TextBox();
			this.lblSenha = new System.Windows.Forms.Label();
			this.lblUsuario = new System.Windows.Forms.Label();
			this.lblUsuarioSenha = new System.Windows.Forms.Label();
			this.txtIdade = new System.Windows.Forms.TextBox();
			this.lblIdade = new System.Windows.Forms.Label();
			this.chkAutorizacao = new System.Windows.Forms.CheckBox();
			this.SuspendLayout();
			// 
			// btnAutenticar
			// 
			this.btnAutenticar.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnAutenticar.Location = new System.Drawing.Point(318, 319);
			this.btnAutenticar.Name = "btnAutenticar";
			this.btnAutenticar.Size = new System.Drawing.Size(158, 36);
			this.btnAutenticar.TabIndex = 8;
			this.btnAutenticar.Text = "Autenticar";
			this.btnAutenticar.UseVisualStyleBackColor = true;
			this.btnAutenticar.Click += new System.EventHandler(this.btnAutenticar_Click);
			// 
			// txtSenha
			// 
			this.txtSenha.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtSenha.Location = new System.Drawing.Point(328, 136);
			this.txtSenha.Name = "txtSenha";
			this.txtSenha.PasswordChar = '*';
			this.txtSenha.Size = new System.Drawing.Size(266, 35);
			this.txtSenha.TabIndex = 6;
			// 
			// txtUsuario
			// 
			this.txtUsuario.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtUsuario.Location = new System.Drawing.Point(328, 67);
			this.txtUsuario.Name = "txtUsuario";
			this.txtUsuario.Size = new System.Drawing.Size(266, 35);
			this.txtUsuario.TabIndex = 7;
			// 
			// lblSenha
			// 
			this.lblSenha.AutoSize = true;
			this.lblSenha.Font = new System.Drawing.Font("Arial", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblSenha.Location = new System.Drawing.Point(192, 138);
			this.lblSenha.Name = "lblSenha";
			this.lblSenha.Size = new System.Drawing.Size(106, 33);
			this.lblSenha.TabIndex = 3;
			this.lblSenha.Text = "Senha:";
			// 
			// lblUsuario
			// 
			this.lblUsuario.AutoSize = true;
			this.lblUsuario.Font = new System.Drawing.Font("Arial", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblUsuario.Location = new System.Drawing.Point(192, 69);
			this.lblUsuario.Name = "lblUsuario";
			this.lblUsuario.Size = new System.Drawing.Size(124, 33);
			this.lblUsuario.TabIndex = 4;
			this.lblUsuario.Text = "Usuário:";
			// 
			// lblUsuarioSenha
			// 
			this.lblUsuarioSenha.AutoSize = true;
			this.lblUsuarioSenha.Font = new System.Drawing.Font("Arial", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblUsuarioSenha.Location = new System.Drawing.Point(239, 9);
			this.lblUsuarioSenha.Name = "lblUsuarioSenha";
			this.lblUsuarioSenha.Size = new System.Drawing.Size(310, 40);
			this.lblUsuarioSenha.TabIndex = 5;
			this.lblUsuarioSenha.Text = "Acesso a empresa:";
			// 
			// txtIdade
			// 
			this.txtIdade.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtIdade.Location = new System.Drawing.Point(328, 200);
			this.txtIdade.Name = "txtIdade";
			this.txtIdade.Size = new System.Drawing.Size(266, 35);
			this.txtIdade.TabIndex = 10;
			// 
			// lblIdade
			// 
			this.lblIdade.AutoSize = true;
			this.lblIdade.Font = new System.Drawing.Font("Arial", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblIdade.Location = new System.Drawing.Point(192, 202);
			this.lblIdade.Name = "lblIdade";
			this.lblIdade.Size = new System.Drawing.Size(94, 33);
			this.lblIdade.TabIndex = 9;
			this.lblIdade.Text = "Idade:";
			// 
			// chkAutorizacao
			// 
			this.chkAutorizacao.AutoSize = true;
			this.chkAutorizacao.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.chkAutorizacao.Location = new System.Drawing.Point(286, 261);
			this.chkAutorizacao.Name = "chkAutorizacao";
			this.chkAutorizacao.Size = new System.Drawing.Size(223, 28);
			this.chkAutorizacao.TabIndex = 12;
			this.chkAutorizacao.Text = "Autorização especial";
			this.chkAutorizacao.UseVisualStyleBackColor = true;
			// 
			// Exercicio6
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.chkAutorizacao);
			this.Controls.Add(this.txtIdade);
			this.Controls.Add(this.lblIdade);
			this.Controls.Add(this.btnAutenticar);
			this.Controls.Add(this.txtSenha);
			this.Controls.Add(this.txtUsuario);
			this.Controls.Add(this.lblSenha);
			this.Controls.Add(this.lblUsuario);
			this.Controls.Add(this.lblUsuarioSenha);
			this.Name = "Exercicio6";
			this.Text = "Exercicio6";
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAutenticar;
        private System.Windows.Forms.TextBox txtSenha;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblSenha;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label lblUsuarioSenha;
        private System.Windows.Forms.TextBox txtIdade;
        private System.Windows.Forms.Label lblIdade;
        private System.Windows.Forms.CheckBox chkAutorizacao;
    }
}